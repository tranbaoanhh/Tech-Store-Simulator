using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TechStoreSimulator
{
    [Serializable] public sealed class Shipment
    {
        public string id,orderId,productId;public int quantity;public float due;public bool arrived,opened;
        public Vector3 position;
    }
    [Serializable] public sealed class BusinessState
    {
        public bool started,open,bankFundingAccepted;public int level=1,debt,day=1,tutorial,salesTowardNextLevel;
        public float clock;public long costOfGoods,expenses;public int orders,served,scans;
        public int dayRevenue;public long dayCost;public string lastSummary="";
        public List<Shipment> shipments=new List<Shipment>();public List<string> achievements=new List<string>();
        public List<ShelfStockAllocation> shelves=new List<ShelfStockAllocation>();
        public List<FurnitureRecord> furniture=new List<FurnitureRecord>();
        public long furnitureSpent,furnitureResale;
        public string activeCheckout="";
    }
    public sealed class CheckoutTicket
    {
        public string id,productId,customer;public int budget,tender;public bool card,scanned,received,completed,cancelled;
        public CustomerAI owner;
    }

    // Owns campaign workflow, never a second wallet or product inventory.
    public sealed partial class BusinessCampaign : MonoBehaviour
    {
        public BusinessBalance balance;
        public BusinessState Data {get;private set;}=new BusinessState();
        public bool UIOpen {get;private set;}
        public string HeldBoxId {get;private set;}
        public string Notice {get;private set;}="";
        public Vector3 loadingPoint=new Vector3(-14,0,-4),checkoutPoint=new Vector3(-18.4f,0,.6f),exitPoint=new Vector3(-24,0,-14);
        public GameObject boxPrefab;
        public BusinessCampaignUI UI {get;private set;}
        readonly List<CheckoutTicket> queue=new List<CheckoutTicket>();
        readonly Dictionary<string,GameObject> boxes=new Dictionary<string,GameObject>();
        float nextCustomer;
        GameManager Manager=>GetComponent<GameManager>();
        public CheckoutTicket Front=>queue.FirstOrDefault(t=>!t.completed&&!t.cancelled);
        public long NetProfit=>(long)Manager.Finance.Revenue-Data.costOfGoods-Data.expenses;
        public int MaximumStoreLevel=>Mathf.Clamp(balance.maximumStoreLevel,1,5);
        public int SalesToNextLevel=>Data.level>=MaximumStoreLevel?0:Math.Max(0,Math.Max(1,balance.salesPerLevel)-Data.salesTowardNextLevel);
        public SupplierProduct Offer(string id)=>balance.catalog.FirstOrDefault(p=>p.id==id);
        public string Objective=>!Data.bankFundingAccepted && Data.debt==0?"Walk to the BANK desk outside the store. Press E to apply for startup funding.":Data.tutorial==0?"Order products at the store computer.":Data.tutorial==1?"Collect and open a delivery box.":Data.tutorial==2?"Stock the matching shelf with an opened box.":Data.tutorial==3?"Open your store at the store sign.":Data.served==0?"Serve your first customer at checkout.":"Continue trading, close the store and end the day.";
        void Awake(){UI=gameObject.AddComponent<BusinessCampaignUI>();UI.campaign=this;if(!GetComponent<FurnitureShop>())gameObject.AddComponent<FurnitureShop>();}
        public void Begin()
        {
            ClearRuntime();Data=new BusinessState{started=true};
            GetComponent<FurnitureShop>().RestoreCheckout();
            Manager.Products.Replace(balance.catalog.Select(p=>new Product{id=p.id,displayName=p.title,category=p.category,price=p.retail,stock=0}));
            Manager.TryRestoreState(balance.savings,0);Manager.Finance.Restore(0,0);
            Data.dayCost=0;
            var player=FindFirstObjectByType<PlayerController>();var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.SetPositionAndRotation(new Vector3(-19,1,-1.7f),Quaternion.identity);body.enabled=true;
            RefreshDisplays();Tell("Walk to the BANK desk outside the store to apply for startup funding.");
        }
        public void SetUI(bool value){UIOpen=value;StoreUIInput.RefreshCursor();}
        public bool AcceptBankFunding()
        {
            if(!Data.started || Data.bankFundingAccepted || Data.debt>0)return false;
            var player=FindFirstObjectByType<PlayerController>();
            bool near=false;
            foreach(var desk in FindObjectsByType<global::BusinessStation>(FindObjectsSortMode.None))
                if(desk.kind==global::BusinessStation.Kind.Bank && player && Vector3.Distance(player.transform.position,desk.transform.position)<3.5f)near=true;
            if(!near){Tell("Visit the BANK desk in person to accept funding.");return false;}
            if(balance.loan<=0 || balance.monthlyRent<0 || (long)Manager.Money+balance.loan>int.MaxValue || (long)Manager.Money+balance.loan<balance.monthlyRent)return false;
            if(!Manager.TryCredit(balance.loan,"Startup loan received."))return false;
            Manager.TryDebit(balance.monthlyRent,"First month rent paid.");
            Data.bankFundingAccepted=true;Data.debt=balance.loan;Data.expenses+=balance.monthlyRent;
            Tell("Bank funding accepted. Order products at the store computer.");return true;
        }
        void Start()
        {
            foreach(var desk in FindObjectsByType<global::BusinessStation>(FindObjectsSortMode.None))if(desk.kind==global::BusinessStation.Kind.Bank)return;
            var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="BANK - Startup Funding Desk";
            go.transform.position=exitPoint+new Vector3(2,0.65f,2);go.transform.localScale=new Vector3(1.8f,1.3f,.8f);
            go.AddComponent<global::BusinessStation>().kind=global::BusinessStation.Kind.Bank;
            var sign=new GameObject("BANK sign",typeof(TextMesh));sign.transform.SetParent(go.transform,false);sign.transform.localPosition=new Vector3(0,1,-.6f);
            var text=sign.GetComponent<TextMesh>();text.text="BANK\n[E] Startup Funding";text.anchor=TextAnchor.MiddleCenter;text.characterSize=.12f;text.fontSize=48;
        }
        public void Tell(string text){Notice=text;Manager.SetStatus(text);}
        void Update()
        {
            if(!Data.started || Time.timeScale==0)return;
            Data.clock+=Time.deltaTime;
            foreach(var shipment in Data.shipments)if(!shipment.arrived && Data.clock>=shipment.due){shipment.arrived=true;Tell("Your delivery has arrived beside the store.");}
            SyncBoxes();
            ReconcileShelves();
            if(!string.IsNullOrEmpty(HeldBoxId))
            {
                var held=Data.shipments.Find(s=>s.id==HeldBoxId);var camera=Camera.main;
                if(held!=null && boxes.TryGetValue(held.id,out var box))
                {
                    Vector3 origin=camera.transform.position+camera.transform.up*-.32f;float distance=1.15f;
                    foreach(var hit in Physics.SphereCastAll(origin,.29f,camera.transform.forward,1.15f,~0,QueryTriggerInteraction.Ignore))if(hit.collider.GetComponentInParent<PlayerController>()==null && hit.collider.gameObject!=box)distance=Mathf.Min(distance,Mathf.Max(.05f,hit.distance-.04f));
                    box.transform.position=origin+camera.transform.forward*distance;box.transform.rotation=Quaternion.Euler(0,camera.transform.eulerAngles.y,0);
                }
            }
            if (!StoreUIInput.Blocked && Application.isFocused)
            {
                var furniture=GetComponent<FurnitureShop>();
                if (GameplayBindings.Down(KeyCode.F) && furniture.HeldId == null && !furniture.Building && furniture.LastUnpackFrame!=Time.frameCount) OpenHeld();
                if (GameplayBindings.Down(KeyCode.G) && HeldBoxId != null) DropHeld();
            }
            if(Data.open && Data.clock>=nextCustomer)
            {
                int activeCustomers=FindObjectsByType<CustomerAI>(FindObjectsSortMode.None).Length;
                nextCustomer=Data.clock+NextCustomerDelay();
                if(activeCustomers<Mathf.Max(1,balance.maxConcurrentCustomers))
                {
                    var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Customer "+UnityEngine.Random.Range(100,999);go.transform.position=exitPoint+Vector3.up;go.AddComponent<CustomerAI>();
                }
            }
            if(GameplayBindings.Down(KeyCode.Tab) && !MainMenuUI.IsOpen && !(FindFirstObjectByType<global::TechStoreMiniMap>()?.Expanded??false)){if(UIOpen)UI.Close();else UI.Show("overview");}
        }
        public bool Order(Dictionary<string,int> cart)
        {
            if(!Data.started || cart==null || cart.Count==0 || balance.shipping<0 || !float.IsFinite(balance.deliverySeconds) || balance.deliverySeconds<0)return false;
            var slots=AvailableDeliverySlots();
            if(slots.Count<cart.Count){Tell("Delivery area is full. Clear existing packages before ordering.");return false;}
            long total=balance.shipping;foreach(var item in cart){var p=Offer(item.Key);if(p==null || p.cost<=0 || p.unlockLevel>Data.level || item.Value<1 || item.Value>50)return false;total+=(long)p.cost*item.Value;}
            if(total>int.MaxValue || !Manager.TryDebit((int)total,"Supplier order placed.")){Tell("Insufficient funds for this order.");return false;}
            string order=Guid.NewGuid().ToString("N");int index=0;
            foreach(var item in cart)Data.shipments.Add(new Shipment{id=Guid.NewGuid().ToString("N"),orderId=order,productId=item.Key,quantity=item.Value,due=Data.clock+balance.deliverySeconds,position=slots[index++]});
            Data.orders++;Data.expenses+=balance.shipping;Data.tutorial=Math.Max(Data.tutorial,1);Unlock("first_order");Tell("Order dispatched. Products must be delivered and stocked before sale.");return true;
        }
        public bool SetSellPrice(string productId,int price)
        {
            var offer=Offer(productId);
            if(!Data.started || offer==null || offer.unlockLevel>Data.level || price<=0 || !Manager.Products.TryGet(productId,out _))
            {Tell("Cannot set this product price.");return false;}
            if(queue.Any(ticket=>!ticket.completed&&!ticket.cancelled))
            {Tell("Finish the current checkout before changing sale prices.");return false;}
            if(!Manager.Products.UpdatePrice(productId,price))
            {Tell("Could not update the product price.");return false;}
            RefreshDisplays();Tell(offer.title+" sale price set to "+price.ToString("N0")+" VND.");return true;
        }
        public bool PickBox(string id)
        {
            if(!Data.started || HeldBoxId!=null || GetComponent<FurnitureShop>().HeldId!=null || GetComponent<FurnitureShop>().Building)return false;var record=Data.shipments.Find(s=>s.id==id && s.arrived);if(record==null)return false;
            HeldBoxId=id;if(boxes.TryGetValue(id,out var box)){foreach(var collider in box.GetComponentsInChildren<Collider>(true))collider.enabled=false;var obstacle=box.GetComponent<UnityEngine.AI.NavMeshObstacle>();if(obstacle)obstacle.enabled=false;}Tell("Box picked up. [F] Open Box | [G] Drop Box");return true;
        }
        public bool IsHeldCollider(Collider collider) => HeldBoxId != null && boxes.TryGetValue(HeldBoxId, out var go) && (collider.transform == go.transform || collider.transform.IsChildOf(go.transform));
        public string HeldContents
        {
            get
            {
                var box = Data.shipments.Find(s => s.id == HeldBoxId);
                if (box == null) return "Pick Up Box";
                string name = Offer(box.productId)?.title ?? box.productId;
                return (box.quantity == 0 ? "Box Empty" : name + " | In Box: " + box.quantity) + "\n" +
                    (box.opened ? "Open Box | ["+GameplayBindings.Label(KeyCode.E)+"] Stock Shelf" : "["+GameplayBindings.Label(KeyCode.F)+"] Open Box") + " | ["+GameplayBindings.Label(KeyCode.G)+"] Drop Box";
            }
        }
        public string StockError(string productId)=>ShelfError(productId,DefaultShelfKey(productId),balance.shelfCapacity+GetComponent<FurnitureShop>().StorageBonus);
        public string StockPrompt(string productId) => StockError(productId) ?? "["+GameplayBindings.Label(KeyCode.E)+"] Stock Shelf";
        public bool OpenHeld()
        {
            var box = Data.shipments.Find(s => s.id == HeldBoxId);
            if (box == null) { Tell("Pick Up Box First"); return false; }
            if (box.opened) { Tell("Box Already Open"); return false; }
            box.opened = true;
            if (boxes.TryGetValue(box.id, out var go)) go.GetComponent<DeliveryBoxVisual>()?.SetOpen(true);
            Data.tutorial = Math.Max(Data.tutorial, 2);
            Tell(HeldContents);
            return true;
        }
        public bool StockHeld(string productId)
        {
            return StockAt(productId,DefaultShelfKey(productId),balance.shelfCapacity+GetComponent<FurnitureShop>().StorageBonus);
        }
        public bool UnstockHeld(string productId)=>ReturnFromShelf(productId,DefaultShelfKey(productId));
        public bool DropHeld()
        {
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);if(box==null)return false;
            var camera=Camera.main;
            if(!camera)return false;
            Vector3 forward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;
            if(forward.sqrMagnitude<.1f)forward=camera.transform.parent?camera.transform.parent.forward:Vector3.forward;
            Vector3 p=camera.transform.position+forward*1.3f;
            // Cast from inside the room, rather than above its roof.
            if(!Physics.Raycast(p+Vector3.up*.15f,Vector3.down,out var hit,3,~0,QueryTriggerInteraction.Ignore) || hit.normal.y<.7f){Tell("No valid surface to drop the box.");return false;}
            p=hit.point+Vector3.up*.255f;
            if(Mathf.Abs(p.x+19)<1.3f && Mathf.Abs(p.z+2.5f)<1.3f){Tell("Keep the store entrance clear.");return false;}
            foreach(var collider in Physics.OverlapBox(p,Vector3.one*.245f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore))if(collider.GetComponentInParent<PlayerController>()==null && collider.gameObject!=boxes[box.id]){Tell("The placement location is blocked.");return false;}
            box.position=p;var go=boxes[box.id];go.transform.SetPositionAndRotation(p,Quaternion.identity);go.GetComponent<Collider>().enabled=true;var nav=go.GetComponent<UnityEngine.AI.NavMeshObstacle>();if(nav)nav.enabled=true;HeldBoxId=null;Tell("Box placed. [E] Pick Up Box");return true;
        }
        public bool RecycleHeld(){var box=Data.shipments.Find(s=>s.id==HeldBoxId);if(box==null || box.quantity!=0){Tell("Only empty boxes can be recycled.");return false;}Data.shipments.Remove(box);if(boxes.TryGetValue(box.id,out var go)){Destroy(go);boxes.Remove(box.id);}HeldBoxId=null;Tell("Empty box recycled.");return true;}
        float NextCustomerDelay()
        {
            float interval=Mathf.Max(1f,balance.customerInterval);
            float variation=Mathf.Clamp(balance.customerIntervalVariation,0f,interval-0.1f);
            return UnityEngine.Random.Range(interval-variation,interval+variation);
        }
        public void ToggleStore()
        {
            if(!Data.started)return;
            Data.open=!Data.open;
            if(Data.open)nextCustomer=Data.clock+NextCustomerDelay();
            Data.tutorial=Math.Max(Data.tutorial,4);
            Tell(Data.open?"Store opened. Customers will arrive gradually.":"Store closed. Serve remaining customers before ending the day.");
        }
        public CheckoutTicket Enqueue(CustomerAI owner,string productId,int budget)
        {
            queue.RemoveAll(t=>(t.completed||t.cancelled)&&!t.owner);
            int reserved=queue.Count(t=>!t.completed&&!t.cancelled&&t.productId==productId);
            if(Manager.Products.GetStock(productId)<=reserved || !Manager.Products.TryGet(productId,out var product) || product.price>budget)return null;
            var ticket=new CheckoutTicket{id=Guid.NewGuid().ToString("N"),owner=owner,productId=productId,customer=owner.name,budget=budget,card=UnityEngine.Random.value>.5f};
            ticket.tender=(int)Math.Min(int.MaxValue,((long)product.price+99999)/100000*100000);queue.Add(ticket);return ticket;
        }
        public Vector3 QueuePoint(CheckoutTicket ticket){int n=queue.Where(t=>!t.completed&&!t.cancelled).ToList().IndexOf(ticket);return checkoutPoint+new Vector3(-Math.Max(0,n)*.85f,0,0);}
        public void Cancel(CheckoutTicket ticket){if(ticket==null || ticket.completed)return;ticket.cancelled=true;Tell("Customer left the queue. No transaction recorded.");}
        public bool AtCounter(CheckoutTicket ticket)=>ticket!=null && ticket.owner && Vector2.Distance(new Vector2(ticket.owner.transform.position.x,ticket.owner.transform.position.z),new Vector2(checkoutPoint.x,checkoutPoint.z))<.55f;
        public bool Scan(){if(Front==null || !AtCounter(Front) || !GetComponent<FurnitureShop>().CheckoutReady())return false;if(!Front.scanned){Data.scans++;GetComponent<FurnitureShop>().WearCheckout();}Front.scanned=true;return true;}
        public bool Receive(){if(Front==null || !AtCounter(Front) || !Front.scanned)return false;Front.received=true;return true;}
        public bool Pay(int change)
        {
            var ticket=Front;if(ticket==null || !AtCounter(ticket) || !ticket.scanned || !ticket.received || !Manager.Products.TryGet(ticket.productId,out var product))return false;
            if(change!=(ticket.card?0:ticket.tender-product.price)){Tell("Incorrect change. Transaction not recorded.");return false;}
            if(!Manager.TrySell(ticket.productId,1,ticket.budget,out _,out string error)){Tell(error);return false;}
            ticket.completed=true;Data.served++;Data.costOfGoods+=Offer(ticket.productId).cost;Unlock("first_sale");
            string progress=RegisterSaleForProgression();
            Tell("Checkout completed: "+product.price.ToString("N0")+" VND."+progress);return true;
        }
        public bool EndDay()
        {
            if(!Data.started || Data.open || Front!=null || FindObjectsByType<CustomerAI>(FindObjectsSortMode.None).Length>0){Tell("Close the store and wait for all customers to leave.");return false;}
            int bill=balance.operatingCost;if(!Manager.TryDebit(bill,"Operating costs paid.")){Tell("Insufficient funds for operating costs. Earn more before ending the day.");return false;}
            Data.expenses+=bill;int revenue=Manager.Finance.Revenue-Data.dayRevenue;long costs=Data.costOfGoods+Data.expenses-Data.dayCost;
            Data.lastSummary=$"Day {Data.day}: revenue {revenue:N0} VND; costs + expenses {costs:N0} VND; profit {revenue-costs:N0} VND.";
            foreach(var shipment in Data.shipments.Where(s=>!s.arrived))shipment.due=Mathf.Max(0,shipment.due-Data.clock);
            foreach(var furniture in Data.furniture){if(furniture.status==FurnitureStatus.Shipping)furniture.due=Mathf.Max(0,furniture.due-Data.clock);if(furniture.repairDue>0)furniture.repairDue=Mathf.Max(.001f,furniture.repairDue-Data.clock);}
            Data.day++;Data.clock=0;nextCustomer=0;Data.dayRevenue=Manager.Finance.Revenue;Data.dayCost=Data.costOfGoods+Data.expenses;Tell(Data.lastSummary);
            var menu=GetComponent<MainMenuUI>();menu.SaveGame();return true;
        }
        void Unlock(string id){if(!Data.achievements.Contains(id))Data.achievements.Add(id);}
        string RegisterSaleForProgression()
        {
            int maximum=MaximumStoreLevel;
            if(Data.level>=maximum)return string.Empty;
            Data.salesTowardNextLevel++;
            int required=Math.Max(1,balance.salesPerLevel);
            if(Data.salesTowardNextLevel<required)return string.Empty;
            Data.salesTowardNextLevel-=required;
            Data.level++;
            Unlock("store_level_"+Data.level);
            string newlyUnlocked=string.Join(", ",balance.catalog.Where(item=>item.unlockLevel==Data.level).Select(item=>item.title));
            return " Store level "+Data.level+" reached!"+(string.IsNullOrEmpty(newlyUnlocked)?string.Empty:" Unlocked: "+newlyUnlocked+".");
        }
        void RefreshDisplays(){foreach(var p in FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include,FindObjectsSortMode.None))p.RefreshVisibility();}
        void SyncBoxes()
        {
            foreach(var shipment in Data.shipments.Where(s=>s.arrived))if(!boxes.ContainsKey(shipment.id))
            {
                var go=Instantiate(boxPrefab,shipment.position,Quaternion.identity);go.name="Delivery Box "+shipment.id;var action=go.GetComponent<BusinessStation>()??go.AddComponent<BusinessStation>();action.kind=BusinessStation.Kind.Box;action.recordId=shipment.id;var visual=go.GetComponent<DeliveryBoxVisual>()??go.AddComponent<DeliveryBoxVisual>();visual.SetOpen(shipment.opened);boxes.Add(shipment.id,go);
            }
        }
        public BusinessState Snapshot()
        {
            ReconcileShelves();
            var copy=JsonUtility.FromJson<BusinessState>(JsonUtility.ToJson(Data));
            // Held boxes save their last supported ground position; loading never clones them.
            return copy;
        }
        public void Restore(BusinessState state)
        {
            ClearRuntime();Data=state==null?new BusinessState():JsonUtility.FromJson<BusinessState>(JsonUtility.ToJson(state));FurnitureShop.Validate(Data,balance);GetComponent<FurnitureShop>().RestoreCheckout();nextCustomer=Data.clock+balance.customerInterval;if(Data.started)SyncBoxes();
            // Old saves may retain localized display names. IDs and counts are unchanged.
            if(balance)foreach(var product in Manager.Products.Products){var offer=Offer(product.id);if(offer!=null)product.displayName=offer.title;}
            if(balance)foreach(var offer in balance.catalog)if(!Manager.Products.TryGet(offer.id,out _))Manager.Products.Register(new Product{id=offer.id,displayName=offer.title,category=offer.category,price=offer.retail,stock=0});
            ReconcileShelves();
        }
        void ClearRuntime(){if(GetComponent<FurnitureShop>())GetComponent<FurnitureShop>().ResetRuntime();foreach(var go in boxes.Values)if(go){go.SetActive(false);Destroy(go);}boxes.Clear();HeldBoxId=null;foreach(var ticket in queue)ticket.cancelled=true;queue.Clear();foreach(var customer in FindObjectsByType<CustomerAI>(FindObjectsSortMode.None))Destroy(customer.gameObject);}
        public static void Validate(BusinessState state,IEnumerable<Product> products)
        {
            if(state==null)return;
            FurnitureShop.Validate(state);
            ValidateShelfAllocations(state,products);
            if(state.level<1 || state.level>5 || state.debt<0 || state.day<1 || state.clock<0 || float.IsNaN(state.clock) || float.IsInfinity(state.clock) || state.costOfGoods<0 || state.expenses<0 || state.dayCost<0 || state.dayRevenue<0 || state.tutorial<0 || state.scans<0 || state.orders<0 || state.served<0 || state.salesTowardNextLevel<0 || state.shipments==null || state.achievements==null || state.achievements.Distinct().Count()!=state.achievements.Count)throw new System.IO.InvalidDataException("Invalid business progress.");
            var ids=new HashSet<string>();var catalog=new HashSet<string>(products.Select(p=>p.id));foreach(var box in state.shipments)if(box==null || string.IsNullOrWhiteSpace(box.id) || !ids.Add(box.id) || string.IsNullOrWhiteSpace(box.orderId) || !catalog.Contains(box.productId) || box.quantity<0 || box.quantity>50 || float.IsNaN(box.due) || float.IsInfinity(box.due) || float.IsNaN(box.position.sqrMagnitude) || float.IsInfinity(box.position.sqrMagnitude))throw new System.IO.InvalidDataException("Invalid delivery box.");
        }
    }
}
