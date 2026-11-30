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
        public bool started,open;public int level=1,debt,day=1,tutorial;
        public float clock;public long costOfGoods,expenses;public int orders,served,scans;
        public int dayRevenue;public long dayCost;public string lastSummary="";
        public List<Shipment> shipments=new List<Shipment>();public List<string> achievements=new List<string>();
    }
    public sealed class CheckoutTicket
    {
        public string id,productId,customer;public int budget,tender;public bool card,scanned,received,completed,cancelled;
        public CustomerAI owner;
    }

    // Owns campaign workflow, never a second wallet or product inventory.
    public sealed class BusinessCampaign : MonoBehaviour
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
        public SupplierProduct Offer(string id)=>balance.catalog.FirstOrDefault(p=>p.id==id);
        public string Objective=>Data.tutorial==0?"Dùng E tại máy tính để đặt lô hàng đầu tiên.":Data.tutorial==1?"Đến khu nhận hàng, E nhấc thùng, F mở thùng.":Data.tutorial==2?"Mang thùng tới đúng kệ, nhấn E để xếp từng sản phẩm.":Data.tutorial==3?"Dùng E ở biển cửa để mở cửa hàng.":Data.served==0?"Đợi khách đến quầy; E để quét và thanh toán.":"Tiếp tục kinh doanh; đóng cửa và tổng kết cuối ngày.";
        void Awake(){UI=gameObject.AddComponent<BusinessCampaignUI>();UI.campaign=this;}
        public void Begin()
        {
            ClearRuntime();Data=new BusinessState{started=true,debt=balance.loan};
            Manager.Products.Replace(balance.catalog.Select(p=>new Product{id=p.id,displayName=p.title,price=p.retail,stock=0}));
            Manager.TryRestoreState(balance.savings,0);Manager.Finance.Restore(0,0);
            if(!Manager.TryCredit(balance.loan,"Đã nhận vốn vay khởi nghiệp.") || !Manager.TryDebit(balance.monthlyRent,"Đã thanh toán tiền thuê tháng đầu."))throw new InvalidOperationException("Invalid startup balance");
            Data.expenses=balance.monthlyRent;Data.dayCost=0;
            var player=FindFirstObjectByType<PlayerController>();var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.SetPositionAndRotation(new Vector3(-19,1,-1.7f),Quaternion.identity);body.enabled=true;
            RefreshDisplays();Tell("Bạn đã vay vốn và thuê cửa hàng 30 m². Hãy đặt hàng trên máy tính.");
        }
        public void SetUI(bool value){UIOpen=value;Cursor.lockState=value?CursorLockMode.None:MainMenuUI.IsOpen?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=value||MainMenuUI.IsOpen;}
        public void Tell(string text){Notice=text;Manager.SetStatus(text);}
        void Update()
        {
            if(!Data.started || Time.timeScale==0)return;
            Data.clock+=Time.deltaTime;
            foreach(var shipment in Data.shipments)if(!shipment.arrived && Data.clock>=shipment.due){shipment.arrived=true;Tell("Hàng đã tới khu nhận hàng bên hông cửa hàng.");}
            SyncBoxes();
            if(!string.IsNullOrEmpty(HeldBoxId))
            {
                var held=Data.shipments.Find(s=>s.id==HeldBoxId);var camera=Camera.main;
                if(held!=null && boxes.TryGetValue(held.id,out var box))
                {
                    Vector3 origin=camera.transform.position+camera.transform.up*-.32f;float distance=1.15f;
                    foreach(var hit in Physics.SphereCastAll(origin,.29f,camera.transform.forward,1.15f,~0,QueryTriggerInteraction.Ignore))if(hit.collider.GetComponentInParent<PlayerController>()==null && hit.collider.gameObject!=box)distance=Mathf.Min(distance,Mathf.Max(.05f,hit.distance-.04f));
                    box.transform.position=origin+camera.transform.forward*distance;box.transform.rotation=Quaternion.Euler(0,camera.transform.eulerAngles.y,0);
                }
                if(!UIOpen && Input.GetKeyDown(KeyCode.F))OpenHeld();if(!UIOpen && Input.GetKeyDown(KeyCode.Q))DropHeld();
            }
            if(Data.open && Data.clock>=nextCustomer && FindObjectsByType<CustomerAI>(FindObjectsSortMode.None).Length<3)
            {
                nextCustomer=Data.clock+balance.customerInterval;
                var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Khách hàng "+UnityEngine.Random.Range(100,999);go.transform.position=exitPoint+Vector3.up;go.AddComponent<CustomerAI>();
            }
            if(Input.GetKeyDown(KeyCode.Tab) && !MainMenuUI.IsOpen){if(UIOpen)UI.Close();else UI.Show("overview");}
        }
        public bool Order(Dictionary<string,int> cart)
        {
            if(!Data.started || cart==null || cart.Count==0)return false;
            var slots=new List<Vector3>();for(int i=0;i<9;i++){var p=loadingPoint+new Vector3(i%3*.65f,.28f,i/3*.65f);if(Data.shipments.All(s=>Vector3.Distance(s.position,p)>.55f))slots.Add(p);}
            if(slots.Count<cart.Count){Tell("Khu nhận hàng đã đầy. Hãy dọn thùng trước khi đặt thêm.");return false;}
            long total=balance.shipping;foreach(var item in cart){var p=Offer(item.Key);if(p==null || p.unlockLevel>Data.level || item.Value<1 || item.Value>50)return false;total+=(long)p.cost*item.Value;}
            if(total>int.MaxValue || !Manager.TryDebit((int)total,"Đã đặt hàng nhà cung cấp."))return false;
            string order=Guid.NewGuid().ToString("N");int index=0;
            foreach(var item in cart)Data.shipments.Add(new Shipment{id=Guid.NewGuid().ToString("N"),orderId=order,productId=item.Key,quantity=item.Value,due=Data.clock+balance.deliverySeconds,position=slots[index++]});
            Data.orders++;Data.expenses+=balance.shipping;Data.tutorial=Math.Max(Data.tutorial,1);Unlock("first_order");Tell("Đơn hàng đang vận chuyển. Sản phẩm chưa được đưa lên kệ.");return true;
        }
        public bool PickBox(string id)
        {
            if(!Data.started || HeldBoxId!=null)return false;var record=Data.shipments.Find(s=>s.id==id && s.arrived);if(record==null)return false;
            HeldBoxId=id;if(boxes.TryGetValue(id,out var box)){box.GetComponent<Collider>().enabled=false;var obstacle=box.GetComponent<UnityEngine.AI.NavMeshObstacle>();if(obstacle)obstacle.enabled=false;}Tell("F: mở thùng • Q: đặt xuống • E tại kệ để xếp hàng.");return true;
        }
        public bool OpenHeld(){var box=Data.shipments.Find(s=>s.id==HeldBoxId);if(box==null)return false;box.opened=true;Data.tutorial=Math.Max(Data.tutorial,2);Tell("Đã mở thùng. Mang tới kệ đúng loại.");return true;}
        public bool StockHeld(string productId)
        {
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);
            if(box==null || !box.opened || box.productId!=productId || box.quantity<1 || Manager.Products.GetStock(productId)>=balance.shelfCapacity){Tell("Cần thùng đã mở, đúng sản phẩm và kệ còn chỗ.");return false;}
            if(!Manager.Products.AddStock(productId,1))return false;
            box.quantity--;Data.tutorial=Math.Max(Data.tutorial,3);RefreshDisplays();Tell("Đã xếp một sản phẩm lên kệ. Còn "+box.quantity+" trong thùng.");return true;
        }
        public bool DropHeld()
        {
            var box=Data.shipments.Find(s=>s.id==HeldBoxId);if(box==null)return false;
            var camera=Camera.main;Vector3 p=camera.transform.position+camera.transform.forward*1.3f;
            if(!Physics.Raycast(p+Vector3.up*3,Vector3.down,out var hit,8))return false;p=hit.point+Vector3.up*.255f;
            if(Mathf.Abs(p.x+19)<1.3f && Mathf.Abs(p.z+2.5f)<1.3f){Tell("Không đặt thùng chắn cửa ra vào.");return false;}
            foreach(var collider in Physics.OverlapBox(p,Vector3.one*.245f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore))if(collider.GetComponentInParent<PlayerController>()==null && collider.gameObject!=boxes[box.id]){Tell("Vị trí đặt thùng đang bị chắn.");return false;}
            box.position=p;var go=boxes[box.id];go.transform.SetPositionAndRotation(p,Quaternion.identity);go.GetComponent<Collider>().enabled=true;var nav=go.GetComponent<UnityEngine.AI.NavMeshObstacle>();if(nav)nav.enabled=true;HeldBoxId=null;return true;
        }
        public bool RecycleHeld(){var box=Data.shipments.Find(s=>s.id==HeldBoxId);if(box==null || box.quantity!=0){Tell("Chỉ thu gom được thùng rỗng.");return false;}Data.shipments.Remove(box);if(boxes.TryGetValue(box.id,out var go)){Destroy(go);boxes.Remove(box.id);}HeldBoxId=null;Tell("Đã thu gom thùng rỗng.");return true;}
        public void ToggleStore(){if(!Data.started)return;Data.open=!Data.open;Data.tutorial=Math.Max(Data.tutorial,4);Tell(Data.open?"Cửa hàng đã mở. Hãy phục vụ khách tại quầy.":"Đã đóng cửa. Phục vụ hết khách trước khi tổng kết ngày.");}
        public CheckoutTicket Enqueue(CustomerAI owner,string productId,int budget)
        {
            queue.RemoveAll(t=>(t.completed||t.cancelled)&&!t.owner);
            int reserved=queue.Count(t=>!t.completed&&!t.cancelled&&t.productId==productId);
            if(Manager.Products.GetStock(productId)<=reserved || !Manager.Products.TryGet(productId,out var product) || product.price>budget)return null;
            var ticket=new CheckoutTicket{id=Guid.NewGuid().ToString("N"),owner=owner,productId=productId,customer=owner.name,budget=budget,card=UnityEngine.Random.value>.5f};
            ticket.tender=(int)Math.Min(int.MaxValue,((long)product.price+99999)/100000*100000);queue.Add(ticket);return ticket;
        }
        public Vector3 QueuePoint(CheckoutTicket ticket){int n=queue.Where(t=>!t.completed&&!t.cancelled).ToList().IndexOf(ticket);return checkoutPoint+new Vector3(-Math.Max(0,n)*.85f,0,0);}
        public void Cancel(CheckoutTicket ticket){if(ticket==null || ticket.completed)return;ticket.cancelled=true;Tell("Khách đã rời hàng chờ; chưa có giao dịch nào được ghi nhận.");}
        public bool AtCounter(CheckoutTicket ticket)=>ticket!=null && ticket.owner && Vector2.Distance(new Vector2(ticket.owner.transform.position.x,ticket.owner.transform.position.z),new Vector2(checkoutPoint.x,checkoutPoint.z))<.55f;
        public bool Scan(){if(Front==null || !AtCounter(Front))return false;if(!Front.scanned)Data.scans++;Front.scanned=true;return true;}
        public bool Receive(){if(Front==null || !AtCounter(Front) || !Front.scanned)return false;Front.received=true;return true;}
        public bool Pay(int change)
        {
            var ticket=Front;if(ticket==null || !AtCounter(ticket) || !ticket.scanned || !ticket.received || !Manager.Products.TryGet(ticket.productId,out var product))return false;
            if(change!=(ticket.card?0:ticket.tender-product.price)){Tell("Tiền thừa chưa chính xác. Chưa ghi nhận giao dịch.");return false;}
            if(!Manager.TrySell(ticket.productId,1,ticket.budget,out _,out string error)){Tell(error);return false;}
            ticket.completed=true;Data.served++;Data.costOfGoods+=Offer(ticket.productId).cost;Unlock("first_sale");Tell("Thanh toán thành công: "+product.price.ToString("N0")+" VNĐ.");return true;
        }
        public bool EndDay()
        {
            if(!Data.started || Data.open || Front!=null || FindObjectsByType<CustomerAI>(FindObjectsSortMode.None).Length>0){Tell("Đóng cửa và chờ toàn bộ khách rời cửa hàng trước.");return false;}
            int bill=balance.operatingCost;if(!Manager.TryDebit(bill,"Đã thanh toán chi phí vận hành.")){Tell("Không đủ tiền vận hành. Hãy bổ sung tiền trước khi kết ngày.");return false;}
            Data.expenses+=bill;int revenue=Manager.Finance.Revenue-Data.dayRevenue;long costs=Data.costOfGoods+Data.expenses-Data.dayCost;
            Data.lastSummary=$"Ngày {Data.day}: doanh thu {revenue:N0} VNĐ; giá vốn + chi phí {costs:N0} VNĐ; lợi nhuận {revenue-costs:N0} VNĐ.";
            foreach(var shipment in Data.shipments.Where(s=>!s.arrived))shipment.due=Mathf.Max(0,shipment.due-Data.clock);
            Data.day++;Data.clock=0;nextCustomer=0;Data.dayRevenue=Manager.Finance.Revenue;Data.dayCost=Data.costOfGoods+Data.expenses;Tell(Data.lastSummary);
            var menu=GetComponent<MainMenuUI>();menu.SaveGame();return true;
        }
        void Unlock(string id){if(!Data.achievements.Contains(id))Data.achievements.Add(id);}
        void RefreshDisplays(){foreach(var p in FindObjectsByType<ProductInteraction>(FindObjectsInactive.Include,FindObjectsSortMode.None))p.RefreshVisibility();}
        void SyncBoxes()
        {
            foreach(var shipment in Data.shipments.Where(s=>s.arrived))if(!boxes.ContainsKey(shipment.id))
            {
                var go=Instantiate(boxPrefab,shipment.position,Quaternion.identity);go.name="Thùng hàng "+shipment.id;var action=go.AddComponent<BusinessStation>();action.kind=BusinessStation.Kind.Box;action.recordId=shipment.id;boxes.Add(shipment.id,go);
            }
        }
        public BusinessState Snapshot()
        {
            var copy=JsonUtility.FromJson<BusinessState>(JsonUtility.ToJson(Data));
            // Held boxes save their last supported ground position; loading never clones them.
            return copy;
        }
        public void Restore(BusinessState state)
        {
            ClearRuntime();Data=state==null?new BusinessState():JsonUtility.FromJson<BusinessState>(JsonUtility.ToJson(state));nextCustomer=Data.clock+balance.customerInterval;if(Data.started)SyncBoxes();
        }
        void ClearRuntime(){foreach(var go in boxes.Values)if(go)Destroy(go);boxes.Clear();HeldBoxId=null;foreach(var ticket in queue)ticket.cancelled=true;queue.Clear();foreach(var customer in FindObjectsByType<CustomerAI>(FindObjectsSortMode.None))Destroy(customer.gameObject);}
        public static void Validate(BusinessState state,IEnumerable<Product> products)
        {
            if(state==null)return;
            if(state.level<1 || state.level>5 || state.debt<0 || state.day<1 || state.clock<0 || float.IsNaN(state.clock) || float.IsInfinity(state.clock) || state.costOfGoods<0 || state.expenses<0 || state.dayCost<0 || state.dayRevenue<0 || state.tutorial<0 || state.scans<0 || state.orders<0 || state.served<0 || state.shipments==null || state.achievements==null || state.achievements.Distinct().Count()!=state.achievements.Count)throw new System.IO.InvalidDataException("Tiến trình kinh doanh không hợp lệ.");
            var ids=new HashSet<string>();var catalog=new HashSet<string>(products.Select(p=>p.id));foreach(var box in state.shipments)if(box==null || string.IsNullOrWhiteSpace(box.id) || !ids.Add(box.id) || string.IsNullOrWhiteSpace(box.orderId) || !catalog.Contains(box.productId) || box.quantity<0 || box.quantity>50 || float.IsNaN(box.due) || float.IsInfinity(box.due) || float.IsNaN(box.position.sqrMagnitude) || float.IsInfinity(box.position.sqrMagnitude))throw new System.IO.InvalidDataException("Thùng hàng không hợp lệ.");
        }
    }
}
