using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TechStoreSimulator
{
    [Serializable] public sealed class Shipment
    {
        public string id,orderId,productId;public int quantity;public float due,remainingDeliverySeconds;public bool arrived,opened,deliveryTimerStarted;
        public Vector3 position;
    }
    [Serializable] public sealed class StarterShelfPlacement
    {public string shelfName;public Vector3 position;public float yaw;}
    [Serializable] public sealed class BusinessState
    {
        public bool started,open,bankFundingAccepted,expansionPurchased,cashierHired,nextCustomerUsesCard;public int level=1,debt,day=1,tutorial,salesTowardNextLevel,expansionLevel;
        public float clock;public long costOfGoods,expenses;public int orders,served,scans;
        public int dayRevenue;public long dayCost,dayCostOfGoods,dayRentCost,dayElectricityCost,dayWagesCost;public int rentDaysRemaining;public bool rentScheduleInitialized;public string lastSummary="";
        public string marketProductId="gpu",marketHeadline="Thị trường ổn định";public float marketCostMultiplier=1f;
        public int licenseSchemaVersion;public List<string> licenses;
        public List<Shipment> shipments=new List<Shipment>();public List<string> achievements=new List<string>();
        public List<ShelfStockAllocation> shelves=new List<ShelfStockAllocation>();
        public List<FurnitureRecord> furniture=new List<FurnitureRecord>();
        public List<StarterShelfPlacement> starterShelfPlacements=new List<StarterShelfPlacement>();
        public bool starterCheckoutMoved;public Vector3 starterCheckoutPosition;public float starterCheckoutYaw;
        public long furnitureSpent,furnitureResale,expansionSpent;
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
        public const int RentCycleDays=30;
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
        GameObject expansionShell;
        float nextCustomer;
        int pendingCustomerArrivals;
        float cashierServiceTimer;
        GameManager Manager=>GetComponent<GameManager>();
        public CheckoutTicket Front=>queue.FirstOrDefault(t=>!t.completed&&!t.cancelled);
        public long NetProfit=>(long)Manager.Finance.Revenue-Data.costOfGoods-Data.expenses;
        public int MaximumStoreLevel=>Mathf.Clamp(balance.maximumStoreLevel,1,5);
        public int MaximumExpansionLevel=>Mathf.Clamp(balance.maximumStoreExpansionLevel,1,8);
        public int NextExpansionCost=>(int)Math.Min(int.MaxValue,(long)Mathf.Max(1,balance.storeExpansionCost)*(Data.expansionLevel+1));
        public float StoreWidth=>7f+2f*Mathf.Clamp(Data.expansionLevel,0,MaximumExpansionLevel);
        public float StoreDepth=>6f+2f*Mathf.Clamp(Data.expansionLevel,0,MaximumExpansionLevel);
        public int SalesToNextLevel=>Data.level>=MaximumStoreLevel?0:Math.Max(0,Math.Max(1,balance.salesPerLevel)-Data.salesTowardNextLevel);
        public string CurrentTime
        {
            get
            {
                int openHour=Mathf.Clamp(balance.openingHour,0,22);
                int closeHour=Mathf.Clamp(balance.closingHour,openHour+1,23);
                float secondsPerMinute=Mathf.Max(.01f,balance.secondsPerGameMinute);
                int elapsedMinutes=Mathf.FloorToInt(Data.clock/secondsPerMinute);
                int totalMinutes=Mathf.Min(closeHour*60,openHour*60+elapsedMinutes);
                return (totalMinutes/60).ToString("00")+":"+(totalMinutes%60).ToString("00");
            }
        }
        float ClosingTimeSeconds
        {
            get
            {
                int openHour=Mathf.Clamp(balance.openingHour,0,22);
                int closeHour=Mathf.Clamp(balance.closingHour,openHour+1,23);
                return (closeHour-openHour)*60f*Mathf.Max(.01f,balance.secondsPerGameMinute);
            }
        }
        public SupplierProduct Offer(string id)=>balance.catalog.FirstOrDefault(p=>p.id==id);
        public SupplierLicense License(string id)=>balance.licenses?.FirstOrDefault(license=>license.id==id);
        public bool HasLicense(string id)=>string.IsNullOrEmpty(id)||Data.licenses!=null&&Data.licenses.Contains(id);
        public bool CanAccessProduct(string productId)
        {
            var offer=Offer(productId);
            return offer!=null&&offer.unlockLevel<=Data.level&&HasLicense(offer.licenseId);
        }
        public string Objective=>!Data.bankFundingAccepted && Data.debt==0?"Đến quầy ngân hàng bên ngoài cửa hàng. Nhấn E để nhận khoản vay khởi nghiệp.":Data.tutorial==0?"Đặt sản phẩm bằng máy tính trong cửa hàng.":Data.tutorial==1?"Nhận và mở một thùng hàng.":Data.tutorial==2?"Mua kệ rồi xếp sản phẩm từ thùng đã mở.":Data.tutorial==3?"Đến bảng cửa hàng và mở cửa.":Data.served==0?"Phục vụ vị khách đầu tiên tại quầy thanh toán.":"Tiếp tục kinh doanh, đóng cửa và kết thúc ngày.";
        void Awake(){UI=gameObject.AddComponent<BusinessCampaignUI>();UI.campaign=this;if(!GetComponent<FurnitureShop>())gameObject.AddComponent<FurnitureShop>();}
        public void Begin()
        {
            ClearRuntime();Data=new BusinessState{started=true,marketProductId="gpu",marketHeadline="Thị trường ổn định",marketCostMultiplier=1f,licenseSchemaVersion=1,licenses=new List<string>()};
            HideLegacyDisplayFixtures();
            GetComponent<FurnitureShop>().RestoreStarterShelfPlacements(Data.starterShelfPlacements);
            GetComponent<FurnitureShop>().RestoreStarterCheckoutPlacement();
            ApplyStoreExpansionArea();
            GetComponent<FurnitureShop>().RestoreCheckout();
            Manager.Products.Replace(balance.catalog.Select(p=>new Product{id=p.id,displayName=p.title,category=p.category,price=p.retail,stock=0}));
            Manager.TryRestoreState(balance.savings,0);Manager.Finance.Restore(0,0);
            Data.dayCost=0;
            var player=FindFirstObjectByType<PlayerController>();var body=player.GetComponent<CharacterController>();body.enabled=false;player.transform.SetPositionAndRotation(new Vector3(-19,1,-1.7f),Quaternion.identity);body.enabled=true;
            RefreshDisplays();Tell("Walk to the BANK desk outside the store to apply for startup funding.");
        }
        public void SetUI(bool value){UIOpen=value;StoreUIInput.RefreshCursor();}
        public bool PurchaseLicense(string licenseId)
        {
            var license=License(licenseId);
            if(!Data.started||license==null||string.IsNullOrWhiteSpace(license.id)||license.price<0||license.requiredLevel<1)
            {Tell("Không tìm thấy giấy phép hợp lệ.");return false;}
            if(Data.licenses==null){Tell("Dữ liệu giấy phép bị thiếu. Hãy tải lại trò chơi.");return false;}
            if(Data.licenses.Contains(license.id)){Tell("Bạn đã sở hữu giấy phép này.");return false;}
            if(Data.level<license.requiredLevel){Tell("Cần cửa hàng cấp "+license.requiredLevel+" để mua giấy phép này.");return false;}
            if(Data.expenses>long.MaxValue-license.price){Tell("Không thể ghi nhận chi phí giấy phép.");return false;}
            if(license.price>0&&!Manager.TryDebit(license.price,"Mua giấy phép bán hàng: "+license.title))
            {Tell("Không đủ tiền mua giấy phép này.");return false;}
            Data.licenses.Add(license.id);Data.expenses+=license.price;
            Tell("Đã mua "+license.title+". Các sản phẩm được cấp phép đã mở khóa.");
            return true;
        }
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
            Data.bankFundingAccepted=true;Data.debt=balance.loan;Data.expenses+=balance.monthlyRent;Data.dayRentCost+=balance.monthlyRent;Data.rentDaysRemaining=RentCycleDays;Data.rentScheduleInitialized=true;
            Tell("Bank funding accepted. Order products at the store computer.");return true;
        }
        void Start()
        {
            var bankStations=FindObjectsByType<global::BusinessStation>(FindObjectsSortMode.None)
                .Where(station=>station.kind==global::BusinessStation.Kind.Bank).ToArray();
            Transform desk=bankStations.Length>0?bankStations[0].transform:null;
            if(desk==null)
            {
                var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="BANK - Startup Funding Desk";
                go.transform.position=exitPoint+new Vector3(2,0.65f,2);go.transform.localScale=new Vector3(1.8f,1.3f,.8f);
                go.AddComponent<global::BusinessStation>().kind=global::BusinessStation.Kind.Bank;
                desk=go.transform;
                var sign=new GameObject("BANK sign",typeof(TextMesh));sign.transform.SetParent(go.transform,false);sign.transform.localPosition=new Vector3(0,1,-.6f);
                var text=sign.GetComponent<TextMesh>();text.text="NGÂN HÀNG\n[E] VAY KHỞI NGHIỆP";text.anchor=TextAnchor.MiddleCenter;text.characterSize=.06f;text.fontSize=48;
            }

            // A visible teller gives the loan interaction a clear target instead of leaving the desk empty.
            if(desk.Find("Bank Teller - Startup Funding")==null)
                CreateBankTeller(desk.position+new Vector3(0,-.65f,-1.05f));
        }
        static void CreateBankTeller(Vector3 position)
        {
            var teller=new GameObject("Bank Teller - Startup Funding");
            teller.transform.position=position;
            teller.transform.rotation=Quaternion.identity;
            teller.AddComponent<global::BusinessStation>().kind=global::BusinessStation.Kind.Bank;
            var bodyCollider=teller.AddComponent<BoxCollider>();bodyCollider.center=new Vector3(0,.92f,0);bodyCollider.size=new Vector3(.72f,1.84f,.55f);

            CreateTellerPart(teller.transform,PrimitiveType.Capsule,"Navy jacket",new Vector3(0,1.08f,0),new Vector3(.48f,.53f,.34f),new Color(.08f,.16f,.28f));
            CreateTellerPart(teller.transform,PrimitiveType.Sphere,"Head",new Vector3(0,1.72f,0),new Vector3(.3f,.32f,.3f),new Color(.78f,.56f,.4f));
            CreateTellerPart(teller.transform,PrimitiveType.Cube,"Hair",new Vector3(0,1.88f,-.015f),new Vector3(.3f,.12f,.3f),new Color(.12f,.09f,.08f));
            CreateTellerPart(teller.transform,PrimitiveType.Cube,"Tie",new Vector3(0,1.18f,.18f),new Vector3(.09f,.32f,.035f),new Color(.16f,.62f,.76f));
            CreateTellerPart(teller.transform,PrimitiveType.Capsule,"Left arm",new Vector3(-.32f,1.02f,0),new Vector3(.2f,.45f,.22f),new Color(.08f,.16f,.28f));
            CreateTellerPart(teller.transform,PrimitiveType.Capsule,"Right arm",new Vector3(.32f,1.02f,0),new Vector3(.2f,.45f,.22f),new Color(.08f,.16f,.28f));
            CreateTellerPart(teller.transform,PrimitiveType.Capsule,"Left trouser leg",new Vector3(-.13f,.37f,0),new Vector3(.22f,.37f,.25f),new Color(.12f,.14f,.18f));
            CreateTellerPart(teller.transform,PrimitiveType.Capsule,"Right trouser leg",new Vector3(.13f,.37f,0),new Vector3(.22f,.37f,.25f),new Color(.12f,.14f,.18f));
            var label=new GameObject("Teller name",typeof(TextMesh));label.transform.SetParent(teller.transform,false);label.transform.localPosition=new Vector3(0,2.16f,0);
            var name=label.GetComponent<TextMesh>();name.text="NHÂN VIÊN NGÂN HÀNG";name.anchor=TextAnchor.MiddleCenter;name.alignment=TextAlignment.Center;name.characterSize=.03f;name.fontSize=32;name.color=new Color(.9f,.96f,1f);
        }
        static void CreateTellerPart(Transform parent,PrimitiveType shape,string name,Vector3 localPosition,Vector3 localScale,Color color)
        {
            var part=GameObject.CreatePrimitive(shape);part.name=name;part.transform.SetParent(parent,false);part.transform.localPosition=localPosition;part.transform.localScale=localScale;
            var collider=part.GetComponent<Collider>();if(collider)Destroy(collider);
            var renderer=part.GetComponent<Renderer>();if(renderer)
            {
                var properties=new MaterialPropertyBlock();renderer.GetPropertyBlock(properties);properties.SetColor("_BaseColor",color);properties.SetColor("_Color",color);renderer.SetPropertyBlock(properties);
            }
        }
        public void Tell(string text){text=GameLanguage.Translate(text);Notice=text;Manager.SetStatus(text);}
        public static void HideLegacyDisplayFixtures()
        {
            foreach(var item in FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                string n=item.name;
                if(n=="Starter repair workbench"||n=="Starter left shelf"||n=="Starter right shelf"||n.StartsWith("Starter left shelf ",StringComparison.Ordinal)||n.StartsWith("Starter right shelf ",StringComparison.Ordinal)||n.StartsWith("Starter Keyboard",StringComparison.Ordinal)||n.StartsWith("Starter Mouse",StringComparison.Ordinal)||n.StartsWith("Starter SSD",StringComparison.Ordinal)||n.StartsWith("Shelf label ",StringComparison.Ordinal)||n.StartsWith("Shelf stocking ",StringComparison.Ordinal)||n=="Shelf Left"||n.StartsWith("Shelf Left ",StringComparison.Ordinal)||n.StartsWith("Shelf left",StringComparison.Ordinal)||n=="Shelf Right"||n.StartsWith("Shelf Right ",StringComparison.Ordinal)||n.StartsWith("Shelf right",StringComparison.Ordinal)||n.StartsWith("Component Display",StringComparison.Ordinal)||n.StartsWith("Display board ",StringComparison.Ordinal)||n.StartsWith("Retail accessory carton",StringComparison.Ordinal)||n.StartsWith("Carton graphic",StringComparison.Ordinal)||n.StartsWith("Accessory gallery",StringComparison.Ordinal)||n=="Gallery title"||n.StartsWith("Gallery shelf LED",StringComparison.Ordinal))item.gameObject.SetActive(false);
            }
        }
        void Update()
        {
            if(!Data.started || Time.timeScale==0)return;
            if(Data.open)
            {
                Data.clock=Mathf.Min(ClosingTimeSeconds,Data.clock+Time.deltaTime);
                if(Data.clock>=ClosingTimeSeconds)
                {
                    Data.open=false;
                    pendingCustomerArrivals=0;
                    Tell("It is "+CurrentTime+". The store is closed for today; serve the remaining customers, then end the day.");
                }
            }
            foreach(var shipment in Data.shipments)if(!shipment.arrived){if(!shipment.deliveryTimerStarted){shipment.remainingDeliverySeconds=Mathf.Max(0,shipment.due-Data.clock);shipment.deliveryTimerStarted=true;}shipment.remainingDeliverySeconds=Mathf.Max(0,shipment.remainingDeliverySeconds-Time.deltaTime);if(shipment.remainingDeliverySeconds<=0){shipment.arrived=true;Tell("Your delivery has arrived beside the store.");}}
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
                int concurrentLimit=Mathf.Clamp(balance.maxConcurrentCustomers,1,2);
                if(pendingCustomerArrivals==0)
                    pendingCustomerArrivals=Mathf.Min(UnityEngine.Random.Range(1,3),Mathf.Max(0,concurrentLimit-activeCustomers));
                if(pendingCustomerArrivals>0 && activeCustomers<concurrentLimit)
                {
                    SpawnCustomer();
                    pendingCustomerArrivals--;
                    nextCustomer=Data.clock+(pendingCustomerArrivals>0?2.5f:NextCustomerDelay());
                }
                else
                {
                    pendingCustomerArrivals=0;
                    nextCustomer=Data.clock+NextCustomerDelay();
                }
            }
            ProcessCashier(Time.deltaTime);
            if(GameplayBindings.Down(KeyCode.Tab) && !MainMenuUI.IsOpen && !(FindFirstObjectByType<global::TechStoreMiniMap>()?.Expanded??false)){if(UIOpen)UI.Close();else UI.Show("overview");}
        }
        public bool Order(Dictionary<string,int> cart)
        {
            if(!Data.started || cart==null || cart.Count==0 || balance.shipping<0 || !float.IsFinite(balance.deliverySeconds) || balance.deliverySeconds<0)return false;
            var slots=AvailableDeliverySlots();
            if(slots.Count<cart.Count){Tell("Delivery area is full. Clear existing packages before ordering.");return false;}
            long total=balance.shipping;
            foreach(var item in cart)
            {
                var p=Offer(item.Key);if(p==null||item.Value<1||item.Value>50)return false;
                if(p.unlockLevel>Data.level){Tell("Cần cửa hàng cấp "+p.unlockLevel+" để nhập "+p.title+".");return false;}
                if(!HasLicense(p.licenseId)){Tell("Cần mua giấy phép bán hàng trước khi nhập "+p.title+".");return false;}
                int cost=MarketCost(item.Key);if(cost<=0)return false;total+=(long)cost*item.Value;
            }
            if(total>int.MaxValue || !Manager.TryDebit((int)total,"Supplier order placed.")){Tell("Insufficient funds for this order.");return false;}
            string order=Guid.NewGuid().ToString("N");int index=0;
            foreach(var item in cart)Data.shipments.Add(new Shipment{id=Guid.NewGuid().ToString("N"),orderId=order,productId=item.Key,quantity=item.Value,due=Data.clock+balance.deliverySeconds,remainingDeliverySeconds=Mathf.Max(0,balance.deliverySeconds),deliveryTimerStarted=true,position=slots[index++]});
            Data.orders++;Data.expenses+=balance.shipping;Data.tutorial=Math.Max(Data.tutorial,1);Unlock("first_order");Tell("Order dispatched. Products must be delivered and stocked before sale.");return true;
        }
        public bool SetSellPrice(string productId,int price)
        {
            var offer=Offer(productId);
            if(!Data.started||offer==null||!CanAccessProduct(productId)||price<=0||!Manager.Products.TryGet(productId,out _))
            {Tell("Chưa có quyền kinh doanh sản phẩm này hoặc giá bán không hợp lệ.");return false;}
            if(queue.Any(ticket=>!ticket.completed&&!ticket.cancelled))
            {Tell("Finish the current checkout before changing sale prices.");return false;}
            if(!Manager.Products.UpdatePrice(productId,price))
            {Tell("Could not update the product price.");return false;}
            RefreshDisplays();Tell(offer.title+" sale price set to "+price.ToString("N0")+" VND.");return true;
        }
        public bool PurchaseExpansion()
        {
            if(!Data.started || Data.expansionLevel>=MaximumExpansionLevel)
            {Tell(!Data.started?"Start a campaign before expanding the store.":"Your shop is already at its maximum size.");return false;}
            int cost=NextExpansionCost;
            if(!Manager.TryDebit(cost,"Store expansion purchased."))
            {Tell("Not enough money for the store expansion ("+cost.ToString("N0")+" VND).");return false;}
            Data.expansionLevel++;Data.expansionPurchased=true;
            Data.expansionSpent+=cost;
            ApplyStoreExpansionArea();
            Tell("Shop expanded to "+StoreWidth.ToString("0")+" x "+StoreDepth.ToString("0")+" m. Next upgrade costs "+(Data.expansionLevel<MaximumExpansionLevel?NextExpansionCost.ToString("N0")+" VND":"maximum level reached")+".");
            return true;
        }
        void ApplyStoreExpansionArea()
        {
            int tier=Mathf.Clamp(Data.expansionLevel,0,MaximumExpansionLevel);const float roomHeight=3.8f;float width=7f+2f*tier,depth=6f+2f*tier;
            var floor=FindScenePart("Startup floor 42m2")??FindScenePart("Startup floor 30m2");var left=FindScenePart("Startup left wall");var right=FindScenePart("Startup right wall");var back=FindScenePart("Startup back wall");var ceiling=FindScenePart("Startup ceiling");
            Material floorMaterial=PartMaterial(floor),wallMaterial=PartMaterial(left),backMaterial=PartMaterial(back),ceilingMaterial=PartMaterial(ceiling);
            foreach(var original in new[]{floor,left,right,back,ceiling})if(original){var renderer=original.GetComponent<Renderer>();if(renderer)renderer.enabled=false;var collider=original.GetComponent<Collider>();if(collider)collider.enabled=false;}
            if(expansionShell)Destroy(expansionShell);
            expansionShell=new GameObject("Built Shop Expansion - Level "+tier);
            BuiltBlock(expansionShell.transform,"Expanded shop floor",new Vector3(-19.5f-tier,-.15f,.5f+tier),new Vector3(width,.3f,depth),floorMaterial);
            BuiltBlock(expansionShell.transform,"Expanded shop left wall",new Vector3(-23f-2f*tier,roomHeight/2,.5f+tier),new Vector3(.12f,roomHeight,depth),wallMaterial);
            BuiltBlock(expansionShell.transform,"Expanded shop right wall",new Vector3(-16f,roomHeight/2,.5f+tier),new Vector3(.12f,roomHeight,depth),wallMaterial);
            BuiltBlock(expansionShell.transform,"Expanded shop back wall",new Vector3(-19.5f-tier,roomHeight/2,3.5f+2f*tier),new Vector3(width,roomHeight,.12f),backMaterial);
            BuiltBlock(expansionShell.transform,"Expanded shop ceiling",new Vector3(-19.5f-tier,roomHeight+.05f,.5f+tier),new Vector3(width,.12f,depth),ceilingMaterial);
            foreach(var panel in FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name=="Startup facade glass" && t.position.x<-19f))
                MoveScale(panel,new Vector3(-21.6f-tier,1.8f,-2.5f),new Vector3(2.8f+2f*tier,3.6f,.045f));
            MoveScale("Startup fascia",new Vector3(-19.5f-tier,3.45f,-2.53f),new Vector3(width,.7f,.1f));
            MoveScale("Startup interior brand panel",new Vector3(-19.5f-tier,3f,3.42f),new Vector3(width*.45f,.5f,.04f));
            MoveScale("Startup store",new Vector3(-19.5f-tier,3.45f,-2.6f),new Vector3(1,1,1),new Vector2(width*.58f,.5f));
            MoveScale("Startup store brand",new Vector3(-19.5f-tier,3f,3.39f),Vector3.one,new Vector2(width*.45f,.5f));
            var mini=FindFirstObjectByType<global::TechStoreMiniMap>();
            if(mini)
            {
                var regions=mini.regions??Array.Empty<global::StoreMapRegion>();
                for(int i=0;i<regions.Length;i++)if((Mathf.Abs(regions[i].center.x+19f)<.1f&&Mathf.Abs(regions[i].center.y)<.1f)||(Mathf.Abs(regions[i].center.x+19.5f)<.1f&&Mathf.Abs(regions[i].center.y-.5f)<.1f)){regions[i].center=new Vector2(-19.5f-tier,.5f+tier);regions[i].size=new Vector2(width,depth);}
                mini.regions=regions;mini.storePoint=new Vector3(-19.5f-tier,0,.5f+tier);mini.entryPoint=new Vector3(-19,0,-2.5f);
            }
            Physics.SyncTransforms();
            if(Application.isPlaying&&TryGetComponent(out Unity.AI.Navigation.NavMeshSurface surface))surface.BuildNavMesh();
        }
        static GameObject FindScenePart(string name)=>GameObject.Find(name);
        static Material PartMaterial(GameObject part)=>part&&part.TryGetComponent<Renderer>(out var renderer)?renderer.sharedMaterial:null;
        static void BuiltBlock(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {var block=GameObject.CreatePrimitive(PrimitiveType.Cube);block.name=name;block.transform.SetParent(parent,false);block.transform.position=position;block.transform.localScale=size;if(material&&block.TryGetComponent<Renderer>(out var renderer))renderer.sharedMaterial=material;}
        static void MoveScale(string name,Vector3 position,Vector3 scale,Vector2? textSize=null)
        {var t=GameObject.Find(name)?.transform;if(t)MoveScale(t,position,scale,textSize);}
        static void MoveScale(Transform t,Vector3 position,Vector3 scale,Vector2? textSize=null)
        {t.position=position;t.localScale=scale;if(t.TryGetComponent<Collider>(out var collider))collider.enabled=true;if(textSize.HasValue&&t.TryGetComponent<TMPro.TextMeshPro>(out var label))label.rectTransform.sizeDelta=textSize.Value;Physics.SyncTransforms();}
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
            if (boxes.TryGetValue(box.id, out var go))
                go.GetComponent<DeliveryBoxVisual>()?.SetContents(Offer(box.productId)?.displayPrefab, box.quantity, true);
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
        void SpawnCustomer()
        {
            var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name="Customer "+UnityEngine.Random.Range(100,999);
            go.transform.position=exitPoint+Vector3.up;
            go.AddComponent<CustomerAI>();
        }
        public void ToggleStore()
        {
            if(!Data.started)return;
            if(!Data.open && Data.clock>=ClosingTimeSeconds)
            {Tell("The store has reached closing time ("+CurrentTime+"). End the day to open again tomorrow.");return;}
            Data.open=!Data.open;
            pendingCustomerArrivals=0;
            if(Data.open)nextCustomer=Data.clock+NextCustomerDelay();
            Data.tutorial=Math.Max(Data.tutorial,4);
            Tell(Data.open?"Store opened. Customers will arrive gradually.":"Store closed. Serve remaining customers before ending the day.");
        }
        public CheckoutTicket Enqueue(CustomerAI owner,string productId,int budget)
        {
            queue.RemoveAll(t=>(t.completed||t.cancelled)&&!t.owner);
            int reserved=queue.Count(t=>!t.completed&&!t.cancelled&&t.productId==productId);
            if(Manager.Products.GetStock(productId)<=reserved || !Manager.Products.TryGet(productId,out var product) || product.price>budget)return null;
            var ticket=new CheckoutTicket{id=Guid.NewGuid().ToString("N"),owner=owner,productId=productId,customer=owner.name,budget=budget,card=Data.nextCustomerUsesCard};
            ticket.tender=(int)Math.Min(int.MaxValue,((long)product.price+99999)/100000*100000);queue.Add(ticket);Data.nextCustomerUsesCard=!Data.nextCustomerUsesCard;return ticket;
        }
        public Vector3 QueuePoint(CheckoutTicket ticket){int n=queue.Where(t=>!t.completed&&!t.cancelled).ToList().IndexOf(ticket);return checkoutPoint+new Vector3(-Math.Max(0,n)*.85f,0,0);}
        public void Cancel(CheckoutTicket ticket){if(ticket==null || ticket.completed)return;ticket.cancelled=true;Tell("Customer left the queue. No transaction recorded.");}
        public bool AtCounter(CheckoutTicket ticket)=>ticket!=null && ticket.owner && Vector2.Distance(new Vector2(ticket.owner.transform.position.x,ticket.owner.transform.position.z),new Vector2(checkoutPoint.x,checkoutPoint.z))<.55f;
        public bool Scan()
        {
            var ticket=Front;
            if(ticket==null){Tell("Chưa có khách ở quầy thanh toán.");return false;}
            if(!AtCounter(ticket)){Tell("Khách chưa đến đúng vị trí quầy thanh toán.");return false;}
            if(!Manager.Products.TryGet(ticket.productId,out var product)){Tell("Không tìm thấy sản phẩm trong hệ thống.");return false;}
            if(!GetComponent<FurnitureShop>().CheckoutReady()){Tell("Quầy thanh toán đang hỏng hoặc cần bảo trì.");return false;}
            if(!ticket.scanned){Data.scans++;GetComponent<FurnitureShop>().WearCheckout();}
            ticket.scanned=true;
            Tell("Đã quét: "+GameLanguage.ProductName(product.id,product.displayName)+" - "+product.price.ToString("N0")+" VND. Tiếp theo xác nhận khách đã trả tiền.");
            return true;
        }
        public bool Receive()
        {
            var ticket=Front;
            if(ticket==null){Tell("Chưa có khách ở quầy thanh toán.");return false;}
            if(!AtCounter(ticket)){Tell("Khách chưa đến đúng vị trí quầy thanh toán.");return false;}
            if(!ticket.scanned){Tell("Hãy quét sản phẩm trước khi xác nhận thanh toán.");return false;}
            ticket.received=true;Tell("Đã xác nhận khách thanh toán. Nhập tiền thừa hoặc số tiền POS rồi hoàn tất.");return true;
        }
        public bool Pay(int change)
        {
            if(!ReadyToCompleteCheckout(out var ticket,out var product))return false;
            if(ticket.card){Tell("Đơn này thanh toán bằng thẻ. Hãy nhập số tiền trên POS.");return false;}
            if(change!=ticket.tender-product.price){Tell("Tiền thừa chưa chính xác. Giao dịch chưa được ghi nhận.");return false;}
            return CompleteCheckout(ticket,product);
        }
        public bool PayCard(int amount)
        {
            if(!ReadyToCompleteCheckout(out var ticket,out var product))return false;
            if(!ticket.card){Tell("Đơn này thanh toán bằng tiền mặt.");return false;}
            if(amount!=product.price){Tell("Số tiền trên POS phải khớp chính xác với hóa đơn. Giao dịch chưa được ghi nhận.");return false;}
            return CompleteCheckout(ticket,product);
        }
        bool ReadyToCompleteCheckout(out CheckoutTicket ticket,out Product product)
        {
            ticket=Front;product=null;
            if(ticket==null){Tell("Chưa có khách ở quầy thanh toán.");return false;}
            if(!AtCounter(ticket)){Tell("Khách chưa đến đúng vị trí quầy thanh toán.");return false;}
            if(!ticket.scanned){Tell("Hãy quét sản phẩm trước khi hoàn tất thanh toán.");return false;}
            if(!ticket.received){Tell("Hãy xác nhận khách đã trả tiền trước khi hoàn tất thanh toán.");return false;}
            if(!Manager.Products.TryGet(ticket.productId,out product)){Tell("Không tìm thấy sản phẩm trong hệ thống.");return false;}
            return true;
        }
        bool CompleteCheckout(CheckoutTicket ticket,Product product)
        {
            long cogs=MarketCost(ticket.productId);
            if(Data.costOfGoods>long.MaxValue-cogs||Data.dayCostOfGoods>long.MaxValue-cogs){Tell("Could not record this sale's cost of goods.");return false;}
            if(!Manager.TrySell(ticket.productId,1,ticket.budget,out _,out string error)){Tell(error);return false;}
            ticket.completed=true;Data.served++;Data.costOfGoods+=cogs;Data.dayCostOfGoods+=cogs;Unlock("first_sale");
            string progress=RegisterSaleForProgression();
            Tell("Checkout completed: "+product.price.ToString("N0")+" VND."+progress);return true;
        }
        public bool EndDay()
        {
            if(!Data.started || Data.open || Front!=null || FindObjectsByType<CustomerAI>(FindObjectsSortMode.None).Length>0){Tell("Close the store and wait for all customers to leave.");return false;}
            long rent=0;
            int nextRentDays=Data.rentDaysRemaining;
            bool rentScheduleInitialized=Data.rentScheduleInitialized;
            if(Data.bankFundingAccepted&&balance.monthlyRent>0)
            {
                if(!rentScheduleInitialized){nextRentDays=RentCycleDays-1;rentScheduleInitialized=true;}
                else if(nextRentDays<=1){rent=balance.monthlyRent;nextRentDays=RentCycleDays;}
                else nextRentDays--;
            }
            long electricity=Mathf.Max(0,balance.operatingCost);
            long wages=Data.cashierHired?Mathf.Max(0,balance.cashierDailyWage):0L;
            long billLong=rent+electricity+wages;
            if(billLong>int.MaxValue||Data.expenses>long.MaxValue-billLong||(billLong>0&&!Manager.TryDebit((int)billLong,"Daily rent, electricity and staff wages paid.")))
            {Tell("Không đủ tiền trả tiền thuê, điện và lương trong ngày. Bán thêm hàng rồi thử lại.");return false;}

            Data.rentDaysRemaining=nextRentDays;Data.rentScheduleInitialized=rentScheduleInitialized;
            Data.expenses+=billLong;Data.dayRentCost+=rent;Data.dayElectricityCost+=electricity;Data.dayWagesCost+=wages;
            int revenue=Manager.Finance.Revenue-Data.dayRevenue;
            long costs=Data.costOfGoods+Data.expenses-Data.dayCost;
            long rentCosts=Math.Min(costs,Data.dayRentCost);
            long remaining=Math.Max(0,costs-rentCosts);
            long electricityCosts=Math.Min(remaining,Data.dayElectricityCost);remaining-=electricityCosts;
            long wagesCosts=Math.Min(remaining,Data.dayWagesCost);remaining-=wagesCosts;
            long goodsCosts=Math.Min(remaining,Data.dayCostOfGoods);remaining-=goodsCosts;
            Data.lastSummary=$"BÁO CÁO NGÀY {Data.day}\nDoanh thu: {revenue:N0} VND\nGiá vốn hàng đã bán: {goodsCosts:N0} VND\nThuê mặt bằng: {rentCosts:N0} VND\nĐiện / vận hành: {electricityCosts:N0} VND\nLương thu ngân: {wagesCosts:N0} VND\nNhập hàng và chi phí khác: {remaining:N0} VND\nTổng chi phí: {costs:N0} VND\nLãi / lỗ: {revenue-costs:N0} VND.";
            foreach(var furniture in Data.furniture)if(furniture.repairDue>0)furniture.repairDue=Mathf.Max(.001f,furniture.repairDue-Data.clock);
            Data.day++;Data.clock=0;nextCustomer=0;pendingCustomerArrivals=0;Data.dayRevenue=Manager.Finance.Revenue;Data.dayCost=Data.costOfGoods+Data.expenses;Data.dayCostOfGoods=0;Data.dayRentCost=0;Data.dayElectricityCost=0;Data.dayWagesCost=0;RollMarketEvent();Data.lastSummary+="\n"+Data.marketHeadline+".";Tell(Data.lastSummary);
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
            foreach(var shipment in Data.shipments.Where(s=>s.arrived))
            {
                if(!boxes.TryGetValue(shipment.id,out var go))
                {
                    go=Instantiate(boxPrefab,shipment.position,Quaternion.identity);go.name="Delivery Box "+shipment.id;
                    var action=go.GetComponent<BusinessStation>()??go.AddComponent<BusinessStation>();action.kind=BusinessStation.Kind.Box;action.recordId=shipment.id;
                    if(!go.GetComponent<DeliveryBoxVisual>())go.AddComponent<DeliveryBoxVisual>();
                    boxes.Add(shipment.id,go);
                }
                go.GetComponent<DeliveryBoxVisual>()?.SetContents(Offer(shipment.productId)?.displayPrefab,shipment.quantity,shipment.opened);
            }
        }
        void RefreshBoxContents(Shipment shipment)
        {
            if(shipment!=null&&boxes.TryGetValue(shipment.id,out var go))
                go.GetComponent<DeliveryBoxVisual>()?.SetContents(Offer(shipment.productId)?.displayPrefab,shipment.quantity,shipment.opened);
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
            ClearRuntime();Data=state==null?new BusinessState():JsonUtility.FromJson<BusinessState>(JsonUtility.ToJson(state));
            if(Data.licenseSchemaVersion==0)
            {
                Data.licenses=(balance.licenses??Array.Empty<SupplierLicense>()).Where(license=>license!=null&&!string.IsNullOrWhiteSpace(license.id)).Select(license=>license.id).Distinct().ToList();
                Data.licenseSchemaVersion=1;
            }
            if(Data.licenseSchemaVersion!=1||Data.licenses==null)throw new System.IO.InvalidDataException("Invalid license progress.");
            if(Data.expansionLevel==0&&Data.expansionPurchased)Data.expansionLevel=1;Data.expansionPurchased=Data.expansionLevel>0;if(Data.starterShelfPlacements==null)Data.starterShelfPlacements=new List<StarterShelfPlacement>();foreach(var shipment in Data.shipments)if(!shipment.arrived&&!shipment.deliveryTimerStarted){shipment.remainingDeliverySeconds=Mathf.Max(0,shipment.due-Data.clock);shipment.deliveryTimerStarted=true;}foreach(var furniture in Data.furniture)if(furniture.status==FurnitureStatus.Shipping&&!furniture.deliveryTimerStarted){furniture.deliveryRemainingSeconds=Mathf.Max(0,furniture.due-Data.clock);furniture.deliveryTimerStarted=true;}FurnitureShop.Validate(Data,balance);GetComponent<FurnitureShop>().RestoreCheckout();nextCustomer=Data.clock+balance.customerInterval;if(Data.started){HideLegacyDisplayFixtures();ApplyStoreExpansionArea();GetComponent<FurnitureShop>().RestoreStarterShelfPlacements(Data.starterShelfPlacements);GetComponent<FurnitureShop>().RestoreStarterCheckoutPlacement();SyncBoxes();}
            // Old saves may retain localized display names. IDs and counts are unchanged.
            if(balance)foreach(var product in Manager.Products.Products){var offer=Offer(product.id);if(offer!=null)product.displayName=offer.title;}
            if(balance)foreach(var offer in balance.catalog)if(!Manager.Products.TryGet(offer.id,out _))Manager.Products.Register(new Product{id=offer.id,displayName=offer.title,category=offer.category,price=offer.retail,stock=0});
            ReconcileShelves();
        }
        void ClearRuntime(){pendingCustomerArrivals=0;if(activePcBuildTicket!=null){activePcBuildTicket.cancelled=true;activePcBuildTicket=null;}if(GetComponent<FurnitureShop>())GetComponent<FurnitureShop>().ResetRuntime();foreach(var go in boxes.Values)if(go){go.SetActive(false);Destroy(go);}boxes.Clear();HeldBoxId=null;foreach(var ticket in queue)ticket.cancelled=true;queue.Clear();foreach(var customer in FindObjectsByType<CustomerAI>(FindObjectsSortMode.None))Destroy(customer.gameObject);}
        public static void Validate(BusinessState state,IEnumerable<Product> products)
        {
            if(state==null)return;
            FurnitureShop.Validate(state);
            ValidateShelfAllocations(state,products);
            if(state.level<1 || state.level>5 || state.expansionLevel<0 || state.expansionLevel>8 || state.debt<0 || state.day<1 || state.clock<0 || float.IsNaN(state.clock) || float.IsInfinity(state.clock) || state.costOfGoods<0 || state.expenses<0 || state.dayCost<0 || state.dayCostOfGoods<0 || state.dayRentCost<0 || state.dayElectricityCost<0 || state.dayWagesCost<0 || state.rentDaysRemaining<0 || state.rentDaysRemaining>RentCycleDays || state.dayRevenue<0 || state.expansionSpent<0 || state.tutorial<0 || state.scans<0 || state.orders<0 || state.served<0 || state.salesTowardNextLevel<0 || state.shipments==null || state.achievements==null || state.achievements.Distinct().Count()!=state.achievements.Count || state.licenseSchemaVersion<0 || state.licenseSchemaVersion>1 || (state.licenseSchemaVersion==1&&state.licenses==null) || (state.licenses!=null&&(state.licenses.Any(string.IsNullOrWhiteSpace)||state.licenses.Distinct().Count()!=state.licenses.Count)) || !float.IsFinite(state.marketCostMultiplier) || state.marketCostMultiplier<0 || state.marketCostMultiplier>2f || (state.starterCheckoutMoved&&(!FurnitureShop.Finite(state.starterCheckoutPosition)||!float.IsFinite(state.starterCheckoutYaw))))throw new System.IO.InvalidDataException("Invalid business progress.");
            var ids=new HashSet<string>();var catalog=new HashSet<string>(products.Select(p=>p.id));foreach(var box in state.shipments)if(box==null || string.IsNullOrWhiteSpace(box.id) || !ids.Add(box.id) || string.IsNullOrWhiteSpace(box.orderId) || !catalog.Contains(box.productId) || box.quantity<0 || box.quantity>50 || float.IsNaN(box.due) || float.IsInfinity(box.due) || box.remainingDeliverySeconds<0 || float.IsNaN(box.remainingDeliverySeconds) || float.IsInfinity(box.remainingDeliverySeconds) || float.IsNaN(box.position.sqrMagnitude) || float.IsInfinity(box.position.sqrMagnitude))throw new System.IO.InvalidDataException("Invalid delivery box.");
        }
    }
}
