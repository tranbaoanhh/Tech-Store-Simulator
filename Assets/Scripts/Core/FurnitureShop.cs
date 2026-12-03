using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

namespace TechStoreSimulator
{
    public enum FurnitureKind { Table, Chair, Shelf, Cabinet, Checkout, Computer, RepairBench, Tools, Light, Plant, Decoration, AssemblyTable, LedSign, DemoTable }
    public enum FurnitureStatus { Shipping, Delivered, Stored, Placed, Sold }
    [Serializable] public sealed class FurnitureDefinition
    {
        public string id,title,purpose; public int price,unlockLevel=1,comfort;
        public Vector3 size; public FurnitureKind kind; public GameObject prefab; public Sprite icon;
    }
    [Serializable] public sealed class FurnitureRecord
    {
        public string id,definitionId; public int paid,resale,condition=100;
        public FurnitureStatus status; public Vector3 position; public float yaw,due,repairDue,deliveryRemainingSeconds;public bool deliveryTimerStarted;
    }
    // Ownership is authoritative. World objects and preview ghosts are projections of these records.
    public sealed class FurnitureShop : MonoBehaviour
    {
        public string HeldId {get;private set;}
        public string BuildingId {get;private set;}
        public bool Building=>BuildingId!=null;
        public string HeldContents=>HeldId==null?"":Definition(Record(HeldId).definitionId).title+"\n["+GameplayBindings.Label(KeyCode.F)+"] Unpack Furniture | ["+GameplayBindings.Label(KeyCode.G)+"] Drop Furniture Box";
        public int LastCancelFrame {get;private set;}=-1;
        public int LastUnpackFrame {get;private set;}=-1;
        public BusinessCampaign Campaign=>GetComponent<BusinessCampaign>();
        GameManager Manager=>GetComponent<GameManager>();
        public BusinessBalance Config=>Campaign.balance;
        public Transform AssemblyTableAnchor
        {
            get
            {
                var record=Records.FirstOrDefault(r=>r.status==FurnitureStatus.Placed&&Definition(r.definitionId)?.kind==FurnitureKind.AssemblyTable);
                return record!=null&&objects.TryGetValue(record.id,out var table)&&table?table.transform:null;
            }
        }
        public Transform CashierAnchor
        {
            get
            {
                var active=Record(Campaign.Data.activeCheckout);
                if(active!=null&&objects.TryGetValue(active.id,out var owned)&&owned)return owned.transform;
                var station=StarterCheckout();
                return station?station.transform:null;
            }
        }
        public List<FurnitureRecord> Records=>Campaign.Data.furniture;
        readonly Dictionary<string,GameObject> objects=new Dictionary<string,GameObject>();
        GameObject ghost; float yaw; int startFrame; bool busy;
        ShelfController movingStarterShelf;Vector3 starterShelfOriginalPosition;Quaternion starterShelfOriginalRotation;
        BusinessStation movingStarterCheckout;Vector3 starterCheckoutOriginalPosition;Quaternion starterCheckoutOriginalRotation;
        GameObject cashierVisual;
        MaterialPropertyBlock previewColor;
        void Awake(){previewColor=new MaterialPropertyBlock();}
        public FurnitureDefinition Definition(string id)=>Config.furniture.FirstOrDefault(d=>d.id==id);
        public FurnitureRecord Record(string id)=>Records.Find(r=>r.id==id);
        public int Comfort=>Mathf.Min(Config.maximumComfort,Records.Where(r=>r.status==FurnitureStatus.Placed).GroupBy(r=>r.definitionId).Sum(g=>Mathf.Min(g.Count(),Config.maximumDecorCopies)*Definition(g.Key).comfort));
        public int Reputation=>Mathf.Clamp(50+Comfort,0,100);
        public float PatienceMultiplier=>1+Mathf.Min(.08f,Comfort*.01f);
        public long AssetValue=>Records.Where(r=>r.status!=FurnitureStatus.Sold).Sum(r=>(long)r.paid);
        public bool AtStore(Vector3 p){int tier=Mathf.Clamp(Campaign.Data.expansionLevel,0,Campaign.MaximumExpansionLevel);return p.x>-22.8f-2*tier&&p.x<-16.2f&&p.z>-2.25f&&p.z<3.25f+2*tier;}
        bool Quiet()=>Campaign.Data.started&&!Campaign.Data.open&&Campaign.Front==null&&FindObjectsByType<CustomerAI>(FindObjectsSortMode.None).Length==0;
        bool Near(Vector3 p,float distance=3.2f){var player=FindFirstObjectByType<PlayerController>();return player&&Vector3.Distance(player.transform.position,p+Vector3.up)<distance;}
        public bool Buy(string definitionId)
        {
            var d=Definition(definitionId);if(busy||!Campaign.Data.started||d==null||!d.prefab||!d.icon||d.price<=0||d.unlockLevel>Campaign.Data.level||Config.furnitureShipping<0||Config.furnitureResalePercent<0||Config.furnitureResalePercent>100)return false;
            var slots=Campaign.AvailableDeliverySlots();bool found=slots.Count>0;Vector3 slot=found?slots[0]:default;
            long total=(long)d.price+Config.furnitureShipping;if(!found||total>int.MaxValue)return false;
            busy=true;try{
                if(!Manager.TryDebit((int)total,"Furniture purchased; package is shipping."))return false;
                Records.Add(new FurnitureRecord{id=Guid.NewGuid().ToString("N"),definitionId=d.id,paid=d.price,resale=(int)((long)d.price*Config.furnitureResalePercent/100),position=slot,due=Campaign.Data.clock+Mathf.Max(0,Config.furnitureDeliverySeconds),deliveryRemainingSeconds=Mathf.Max(0,Config.furnitureDeliverySeconds),deliveryTimerStarted=true});
                Campaign.Data.furnitureSpent+=d.price;Campaign.Data.expenses+=Config.furnitureShipping;return true;
            }finally{busy=false;}
        }
        void Update()
        {
            if(!Campaign.Data.started||Time.timeScale==0)return;
            foreach(var r in Records){if(r.status==FurnitureStatus.Shipping){if(!r.deliveryTimerStarted){r.deliveryRemainingSeconds=Mathf.Max(0,r.due-Campaign.Data.clock);r.deliveryTimerStarted=true;}r.deliveryRemainingSeconds=Mathf.Max(0,r.deliveryRemainingSeconds-Time.deltaTime);if(r.deliveryRemainingSeconds<=0){r.status=FurnitureStatus.Delivered;Campaign.Tell("Your furniture delivery has arrived beside the store.");}}if(r.repairDue>0&&Campaign.Data.clock>=r.repairDue){r.repairDue=0;r.condition=100;Campaign.Tell("Furniture maintenance completed.");}}
            Sync();
            SyncCashierVisual();
            if(StoreUIInput.Blocked)return;
            if(Building && GameplayBindings.Down(KeyCode.B)){CancelBuild();return;}
            if(HeldId!=null&&objects.TryGetValue(HeldId,out var held)){
                var camera=Camera.main;var origin=camera.transform.position-camera.transform.up*.3f;float distance=1.1f;
                foreach(var hit in Physics.SphereCastAll(origin,.29f,camera.transform.forward,distance,~0,QueryTriggerInteraction.Ignore))if(!hit.collider.GetComponentInParent<PlayerController>()&&!hit.collider.GetComponentInParent<FurnitureWorldHandle>())distance=Mathf.Min(distance,Mathf.Max(.05f,hit.distance-.04f));
                held.transform.position=origin+camera.transform.forward*distance;
                if(GameplayBindings.Down(KeyCode.F))UnpackHeld();else if(GameplayBindings.Down(KeyCode.G))DropHeld();
            }
            if(Building){
                if(movingStarterShelf){UpdateStarterShelfMove();return;}
                if(movingStarterCheckout){UpdateStarterCheckoutMove();return;}
                if(GameplayBindings.Down(KeyCode.R))yaw=(yaw+90)%360;
                bool aimed=TryAim(out var p);if(aimed)ghost.transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));bool valid=aimed&&CanPlace(BuildingId,p,yaw,out _);var color=valid?new Color(.1f,.85f,.4f,1):new Color(1,.12f,.15f,1);previewColor.SetColor("_BaseColor",color);previewColor.SetColor("_Color",color);foreach(var renderer in ghost.GetComponentsInChildren<Renderer>())renderer.SetPropertyBlock(previewColor);if(Time.frameCount>startFrame+1&&Input.GetMouseButtonDown(0)){if(aimed)Place(BuildingId,p,yaw);else ReturnStoredToDelivery(BuildingId,"No valid floor under the cursor.");}
                if(Input.GetMouseButtonDown(1)||GameplayBindings.Down(KeyCode.Escape))CancelBuild();
            }
            else if(!Campaign.UIOpen&&!MainMenuUI.IsOpen&&GameplayBindings.Down(KeyCode.B))Campaign.UI.Show("owned");
        }
        public bool BuyCart(Dictionary<string,int> cart)
        {
            if(busy||!Campaign.Data.started||cart==null||cart.Count==0||Config.furnitureShipping<0||Config.furnitureResalePercent<0||Config.furnitureResalePercent>100||!float.IsFinite(Config.furnitureDeliverySeconds)||Config.furnitureDeliverySeconds<0)return false;
            long total=Config.furnitureShipping;int count=0;
            foreach(var item in cart){var d=Definition(item.Key);if(d==null||d.price<=0||!d.prefab||!d.icon||d.unlockLevel>Campaign.Data.level||item.Value<1||item.Value>10){Campaign.Tell("Invalid furniture cart.");return false;}count+=item.Value;total+=(long)d.price*item.Value;}
            var slots=Campaign.AvailableDeliverySlots();
            if(count>slots.Count){Campaign.Tell("Delivery area is full. Clear packages before ordering.");return false;}
            if(total>int.MaxValue||total>Manager.Money){Campaign.Tell("Insufficient funds for furniture and shipping.");return false;}
            busy=true;
            try
            {
                if(!Manager.TryDebit((int)total,"Furniture order confirmed."))return false;
                int index=0;
                foreach(var item in cart){var d=Definition(item.Key);for(int n=0;n<item.Value;n++){Records.Add(new FurnitureRecord{id=Guid.NewGuid().ToString("N"),definitionId=d.id,paid=d.price,resale=(int)((long)d.price*Config.furnitureResalePercent/100),position=slots[index++],due=Campaign.Data.clock+Config.furnitureDeliverySeconds,deliveryRemainingSeconds=Config.furnitureDeliverySeconds,deliveryTimerStarted=true});Campaign.Data.furnitureSpent+=d.price;}}
                Campaign.Data.expenses+=Config.furnitureShipping;Campaign.Tell("Furniture order confirmed. Collect your boxes at Receiving.");return true;
            }
            finally{busy=false;}
        }
        void Sync(){foreach(var r in Records){bool visible=r.status==FurnitureStatus.Placed||r.status==FurnitureStatus.Delivered;if(!visible){RemoveObject(r.id);continue;}if(objects.ContainsKey(r.id))continue;
                var definition=Definition(r.definitionId);var go=Instantiate(r.status==FurnitureStatus.Placed?definition.prefab:Campaign.boxPrefab,r.position,Quaternion.identity);if(r.status==FurnitureStatus.Placed&&(definition.kind==FurnitureKind.Shelf||definition.kind==FurnitureKind.Cabinet))ResizeShelfModel(go,definition.size,definition.id=="small_shelf");go.transform.rotation=Quaternion.Euler(0,r.yaw,0);go.name="Owned furniture "+r.id;var handle=go.AddComponent<FurnitureWorldHandle>();handle.id=r.id;objects.Add(r.id,go);
                if(r.status==FurnitureStatus.Placed){var nav=go.AddComponent<NavMeshObstacle>();nav.shape=NavMeshObstacleShape.Box;nav.size=Definition(r.definitionId).size;nav.center=Vector3.up*nav.size.y/2;nav.carving=true;nav.carveOnlyStationary=false;}
                if(r.status==FurnitureStatus.Placed&&(definition.kind==FurnitureKind.Shelf||definition.kind==FurnitureKind.Cabinet||definition.kind==FurnitureKind.DemoTable)){var shelf=go.AddComponent<ShelfController>();shelf.shelfKey="furniture:"+r.id;shelf.demoTable=definition.kind==FurnitureKind.DemoTable;shelf.capacity=shelf.demoTable?4:definition.id=="small_shelf"?12:24;shelf.ownedSize=definition.size;}
            }}
        void SyncCashierVisual()
        {
            if(!Campaign.Data.cashierHired){RemoveCashierVisual();return;}
            var anchor=CashierAnchor;
            if(!anchor)return;
            if(!cashierVisual)CreateCashierVisual();

            var active=Record(Campaign.Data.activeCheckout);
            var definition=active!=null?Definition(active.definitionId):null;
            float depth=definition!=null?definition.size.z:anchor.localScale.z;
            Vector3 position=anchor.position;
            position.y=0;
            position+=anchor.forward*(Mathf.Max(.1f,depth)*.5f+.35f);
            cashierVisual.transform.SetPositionAndRotation(position,Quaternion.LookRotation(-anchor.forward,Vector3.up));
        }
        void CreateCashierVisual()
        {
            cashierVisual=new GameObject("NPC Thu ngân");
            cashierVisual.transform.SetParent(transform,false);
            var palette=FindFirstObjectByType<TechStoreNpcVisuals>();
            var jacket=palette!=null?palette.shirtMaterial:null;
            var skin=palette!=null?palette.skinMaterial:null;
            var dark=palette!=null?palette.pantsMaterial:null;
            var accent=palette!=null?palette.highlightMaterial:null;
            CashierPart(cashierVisual.transform,PrimitiveType.Capsule,"Áo nhân viên",new Vector3(0,1.05f,0),new Vector3(.48f,.55f,.34f),new Color(.08f,.18f,.3f),jacket);
            CashierPart(cashierVisual.transform,PrimitiveType.Sphere,"Đầu",new Vector3(0,1.72f,0),new Vector3(.3f,.33f,.3f),new Color(.78f,.56f,.4f),skin);
            CashierPart(cashierVisual.transform,PrimitiveType.Cube,"Tóc",new Vector3(0,1.88f,-.015f),new Vector3(.3f,.12f,.3f),new Color(.12f,.09f,.08f),dark);
            CashierPart(cashierVisual.transform,PrimitiveType.Cube,"Cà vạt",new Vector3(0,1.15f,.18f),new Vector3(.08f,.28f,.04f),new Color(.15f,.7f,.8f),accent);
            var leftArm=CashierPart(cashierVisual.transform,PrimitiveType.Capsule,"Tay trái",new Vector3(-.32f,1.08f,0),new Vector3(.17f,.34f,.17f),new Color(.08f,.18f,.3f),jacket);
            leftArm.transform.localRotation=Quaternion.Euler(0,0,90);
            var rightArm=CashierPart(cashierVisual.transform,PrimitiveType.Capsule,"Tay phải",new Vector3(.32f,1.08f,0),new Vector3(.17f,.34f,.17f),new Color(.08f,.18f,.3f),jacket);
            rightArm.transform.localRotation=Quaternion.Euler(0,0,-90);
            CashierPart(cashierVisual.transform,PrimitiveType.Capsule,"Chân trái",new Vector3(-.13f,.35f,0),new Vector3(.2f,.35f,.23f),new Color(.12f,.14f,.18f),dark);
            CashierPart(cashierVisual.transform,PrimitiveType.Capsule,"Chân phải",new Vector3(.13f,.35f,0),new Vector3(.2f,.35f,.23f),new Color(.12f,.14f,.18f),dark);
            var labelObject=new GameObject("Bảng tên",typeof(TextMesh));
            labelObject.transform.SetParent(cashierVisual.transform,false);
            labelObject.transform.localPosition=new Vector3(0,2.13f,0);
            labelObject.transform.localRotation=Quaternion.Euler(0,180,0);
            var label=labelObject.GetComponent<TextMesh>();
            label.text="THU NGÂN";label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;label.characterSize=.09f;label.fontSize=32;label.color=new Color(.9f,.96f,1f);
        }
        static GameObject CashierPart(Transform parent,PrimitiveType shape,string name,Vector3 position,Vector3 scale,Color color,Material material)
        {
            var part=GameObject.CreatePrimitive(shape);
            part.name=name;part.transform.SetParent(parent,false);part.transform.localPosition=position;part.transform.localScale=scale;
            var collider=part.GetComponent<Collider>();
            if(collider){collider.enabled=false;UnityEngine.Object.Destroy(collider);}
            var renderer=part.GetComponent<Renderer>();
            if(renderer)
            {
                if(material!=null&&material.shader!=null&&material.shader.isSupported)renderer.sharedMaterial=material;
                var properties=new MaterialPropertyBlock();renderer.GetPropertyBlock(properties);
                properties.SetColor("_BaseColor",color);properties.SetColor("_Color",color);renderer.SetPropertyBlock(properties);
            }
            return part;
        }
        void RemoveCashierVisual(){if(!cashierVisual)return;cashierVisual.SetActive(false);Destroy(cashierVisual);cashierVisual=null;}
        static void ResizeShelfModel(GameObject go,Vector3 size,bool compact=false)
        {
            if(compact){int tier=0;foreach(Transform part in go.transform)if(part.name=="Shelf tier"){part.gameObject.SetActive(tier<3);tier++;}}
            var renderers=go.GetComponentsInChildren<Renderer>(true);if(renderers.Length==0)return;Bounds bounds=renderers[0].bounds;foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
            if(bounds.size.x<.001f||bounds.size.y<.001f||bounds.size.z<.001f)return;var scale=new Vector3(size.x/bounds.size.x,size.y/bounds.size.y,size.z/bounds.size.z);
            foreach(Transform part in go.transform) {part.localPosition=Vector3.Scale(part.localPosition,scale);part.localScale=Vector3.Scale(part.localScale,scale);}
            if(go.TryGetComponent<BoxCollider>(out var collider)){collider.size=size;collider.center=Vector3.up*(size.y*.5f);}Physics.SyncTransforms();
        }
        void RemoveObject(string id){if(objects.TryGetValue(id,out var go)){if(go){go.SetActive(false);Destroy(go);}objects.Remove(id);}}
        public void ResetRuntime(){CancelBuild();foreach(var id in objects.Keys.ToArray())RemoveObject(id);RemoveCashierVisual();HeldId=null;}
        public bool Pick(string id){var r=Record(id);if(r==null||r.status!=FurnitureStatus.Delivered||HeldId!=null||Campaign.HeldBoxId!=null||Building||!Near(r.position))return false;Sync();HeldId=id;foreach(var c in objects[id].GetComponentsInChildren<Collider>())c.enabled=false;foreach(var n in objects[id].GetComponentsInChildren<NavMeshObstacle>())n.enabled=false;Campaign.Tell("Furniture package picked up. See Controls for unpack and place keys.");return true;}
        public bool UnpackHeld(){var r=Record(HeldId);if(r==null||r.status!=FurnitureStatus.Delivered){Campaign.Tell("Pick Up Furniture Box First");return false;}string id=r.id;LastUnpackFrame=Time.frameCount;r.status=FurnitureStatus.Stored;RemoveObject(id);HeldId=null;if(!BeginBuild(id))Campaign.Tell("Furniture unpacked. Close the store and use Owned Furniture to place it.");return true;}
        public bool DropHeld(){var r=Record(HeldId);var camera=Camera.main;if(r==null||!camera)return false;var forward=Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)forward=Vector3.forward;
            var origin=camera.transform.position+forward*1.15f+Vector3.up*.1f;
            if(!Physics.Raycast(origin,Vector3.down,out var hit,3,~0,QueryTriggerInteraction.Ignore)||hit.normal.y<.8f||Mathf.Abs(hit.point.y)>.15f){Campaign.Tell("No valid floor for this furniture box.");return false;}
            Vector3 p=hit.point+Vector3.up*.255f;if(Vector2.Distance(new Vector2(p.x,p.z),new Vector2(-19,-2.5f))<1.3f){Campaign.Tell("Keep the entrance clear.");return false;}
            if(Physics.OverlapBox(p,Vector3.one*.245f,Quaternion.identity,~0,QueryTriggerInteraction.Ignore).Any(c=>!c.GetComponentInParent<PlayerController>()&&c.GetComponentInParent<FurnitureWorldHandle>()?.id!=r.id)){Campaign.Tell("Furniture box placement is blocked.");return false;}
            r.position=p;HeldId=null;RemoveObject(r.id);Sync();Campaign.Tell("Furniture box dropped. [E] Pick Up Furniture Box");return true;}
        bool TryAim(out Vector3 p){p=default;var c=Camera.main;if(!c)return false;foreach(var hit in Physics.RaycastAll(c.transform.position,c.transform.forward,4).OrderBy(h=>h.distance)){if(hit.collider.GetComponentInParent<PlayerController>()||(BuildingId!=null&&hit.collider.GetComponentInParent<FurnitureWorldHandle>()?.id==BuildingId)||(movingStarterShelf&&(hit.collider.transform==movingStarterShelf.transform||hit.collider.transform.IsChildOf(movingStarterShelf.transform)))||(movingStarterCheckout&&(hit.collider.transform==movingStarterCheckout.transform||hit.collider.transform.IsChildOf(movingStarterCheckout.transform))))continue;p=hit.point;p.y=0;return hit.normal.y>.8f&&Mathf.Abs(hit.point.y)<.12f;}return false;}
        public bool BeginMoveStarterShelf(ShelfController shelf)
        {
            if(!shelf||!shelf.IsMovableStarterShelf||!Campaign.Data.started||HeldId!=null||Campaign.HeldBoxId!=null)return false;
            CancelBuild();shelf.CaptureInitialPlacement();movingStarterShelf=shelf;starterShelfOriginalPosition=shelf.transform.position;starterShelfOriginalRotation=shelf.transform.rotation;yaw=shelf.transform.eulerAngles.y;BuildingId="starter:"+shelf.gameObject.name;startFrame=Time.frameCount;Campaign.UI.Close();Campaign.Tell("Move shelf: aim at an open floor spot, R to rotate, left click to place, right click to cancel.");return true;
        }
        void UpdateStarterShelfMove()
        {
            if(GameplayBindings.Down(KeyCode.R))yaw=(yaw+90)%360;
            bool aimed=TryAim(out var point);if(aimed)movingStarterShelf.ApplyPlacement(point+Vector3.up*movingStarterShelf.InitialPosition.y,yaw);
            bool valid=aimed&&CanPlaceStarterShelf(point,yaw);
            if(valid&&Time.frameCount>startFrame+1&&Input.GetMouseButtonDown(0))
            {
                var shelf=movingStarterShelf;var item=Campaign.Data.starterShelfPlacements.FirstOrDefault(p=>p.shelfName==shelf.gameObject.name);
                if(item==null){item=new StarterShelfPlacement{shelfName=shelf.gameObject.name};Campaign.Data.starterShelfPlacements.Add(item);}item.position=shelf.transform.position;item.yaw=yaw;
                movingStarterShelf=null;BuildingId=null;Physics.SyncTransforms();Campaign.Tell("Shelf placed.");
            }
            if(Input.GetMouseButtonDown(1)||GameplayBindings.Down(KeyCode.Escape))CancelBuild();
        }
        bool CanPlaceStarterShelf(Vector3 point,float angle)
        {
            var shelf=movingStarterShelf;if(!shelf)return false;var half=new Vector3(.31f,.58f,.91f);var rotation=Quaternion.Euler(0,angle,0);
            foreach(float x in new[]{-half.x,half.x})foreach(float z in new[]{-half.z,half.z})if(!AtStore(point+rotation*new Vector3(x,0,z)))return false;
            if(Vector2.Distance(new Vector2(point.x,point.z),new Vector2(-19,-2.5f))<1.5f)return false;
            foreach(var c in Physics.OverlapBox(point+Vector3.up*.6f,half-new Vector3(.025f,.025f,.025f),rotation,~0,QueryTriggerInteraction.Ignore))if(c.transform!=shelf.transform&&!c.transform.IsChildOf(shelf.transform)&&!c.GetComponentInParent<PlayerController>())return false;
            return true;
        }
        public void RestoreStarterShelfPlacements(List<StarterShelfPlacement> placements)
        {
            var byName=placements??new List<StarterShelfPlacement>();
            foreach(var shelf in FindObjectsByType<ShelfController>(FindObjectsInactive.Include,FindObjectsSortMode.None).Where(s=>s.IsMovableStarterShelf))
            {
                shelf.CaptureInitialPlacement();var saved=byName.FirstOrDefault(p=>p.shelfName==shelf.gameObject.name);
                if(saved==null)shelf.ResetPlacement();else shelf.ApplyPlacement(saved.position,saved.yaw);
            }
            Physics.SyncTransforms();
        }
        static BusinessStation StarterCheckout()=>FindObjectsByType<BusinessStation>(FindObjectsInactive.Include,FindObjectsSortMode.None).FirstOrDefault(s=>s&&s.kind==BusinessStation.Kind.Checkout&&s.gameObject.name=="Startup checkout");
        static void GroupStarterCheckoutDetails(Transform counter)
        {
            foreach(string name in new[]{"Management computer","Computer screen","Checkout sign"})
            {
                var detail=GameObject.Find(name);
                if(detail&&detail.transform!=counter&&!detail.transform.IsChildOf(counter))detail.transform.SetParent(counter,true);
            }
        }
        public void RestoreStarterCheckoutPlacement()
        {
            var station=StarterCheckout();if(!station)return;GroupStarterCheckoutDetails(station.transform);
            if(Campaign.Data.starterCheckoutMoved)station.transform.SetPositionAndRotation(Campaign.Data.starterCheckoutPosition,Quaternion.Euler(0,Campaign.Data.starterCheckoutYaw,0));
            var obstacle=station.GetComponent<NavMeshObstacle>()??station.gameObject.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.size=Vector3.one;obstacle.center=Vector3.zero;obstacle.carving=true;obstacle.carveOnlyStationary=false;
            RestoreCheckout();Physics.SyncTransforms();
        }
        public bool BeginMoveStarterCheckout(BusinessStation station)
        {
            if(!station||station!=StarterCheckout()||!Campaign.Data.started||HeldId!=null||Campaign.HeldBoxId!=null)return false;
            CancelBuild();GroupStarterCheckoutDetails(station.transform);var obstacle=station.GetComponent<NavMeshObstacle>()??station.gameObject.AddComponent<NavMeshObstacle>();obstacle.shape=NavMeshObstacleShape.Box;obstacle.size=Vector3.one;obstacle.center=Vector3.zero;obstacle.carving=true;obstacle.carveOnlyStationary=false;
            movingStarterCheckout=station;starterCheckoutOriginalPosition=station.transform.position;starterCheckoutOriginalRotation=station.transform.rotation;
            yaw=station.transform.eulerAngles.y;BuildingId="starter-checkout";startFrame=Time.frameCount;Campaign.UI.Close();
            Campaign.Tell("Move checkout: aim at an open floor spot, R to rotate, left click to place, right click to cancel.");return true;
        }
        void UpdateStarterCheckoutMove()
        {
            if(GameplayBindings.Down(KeyCode.R))yaw=(yaw+90)%360;
            bool aimed=TryAim(out var point);if(aimed)movingStarterCheckout.transform.SetPositionAndRotation(point+Vector3.up*starterCheckoutOriginalPosition.y,Quaternion.Euler(0,yaw,0));
            bool valid=aimed&&CanPlaceStarterCheckout(point,yaw);
            if(valid&&Time.frameCount>startFrame+1&&Input.GetMouseButtonDown(0))
            {
                var station=movingStarterCheckout;Campaign.Data.starterCheckoutPosition=station.transform.position;Campaign.Data.starterCheckoutYaw=yaw;Campaign.Data.starterCheckoutMoved=true;
                movingStarterCheckout=null;BuildingId=null;RestoreCheckout();Physics.SyncTransforms();Campaign.Tell("Checkout counter moved.");
            }
            if(Input.GetMouseButtonDown(1)||GameplayBindings.Down(KeyCode.Escape))CancelBuild();
        }
        bool CanPlaceStarterCheckout(Vector3 point,float angle)
        {
            var station=movingStarterCheckout;if(!station||!AtStore(point))return false;
            var size=station.transform.localScale;var half=new Vector3(size.x*.5f,.5f,size.z*.5f);var rotation=Quaternion.Euler(0,angle,0);
            foreach(float x in new[]{-half.x,half.x})foreach(float z in new[]{-half.z,half.z})if(!AtStore(point+rotation*new Vector3(x,0,z)))return false;
            if(Vector2.Distance(new Vector2(point.x,point.z),new Vector2(-19,-2.5f))<1.45f)return false;
            foreach(var c in Physics.OverlapBox(point+Vector3.up*.5f,half-new Vector3(.025f,.025f,.025f),rotation,~0,QueryTriggerInteraction.Ignore))
                if(!c.transform.IsChildOf(station.transform)&&c.transform!=station.transform&&!c.GetComponentInParent<PlayerController>())return false;
            Vector3 cashier=point+Vector3.up*.5f+rotation*new Vector3(-1.4f,-.5f,-.6f);
            return AtStore(cashier)&&NavMesh.SamplePosition(cashier,out _,.45f,NavMesh.AllAreas);
        }
        public bool BeginBuild(string id){var r=Record(id);if(r==null||(r.status!=FurnitureStatus.Stored&&r.status!=FurnitureStatus.Placed)||r.repairDue>0||!Campaign.Data.started||HeldId!=null||Campaign.HeldBoxId!=null)return false;var definition=Definition(r.definitionId);
            CancelBuild();BuildingId=id;yaw=r.yaw;startFrame=Time.frameCount;Campaign.UI.Close();ghost=Instantiate(definition.prefab);if(definition.kind==FurnitureKind.Shelf||definition.kind==FurnitureKind.Cabinet)ResizeShelfModel(ghost,definition.size,definition.id=="small_shelf");ghost.name="Furniture preview (not owned instance)";var camera=Camera.main;if(camera){var point=camera.transform.position+Vector3.ProjectOnPlane(camera.transform.forward,Vector3.up).normalized*1.6f;point.y=0;ghost.transform.SetPositionAndRotation(point,Quaternion.Euler(0,yaw,0));}foreach(var c in ghost.GetComponentsInChildren<Collider>())c.enabled=false;foreach(var l in ghost.GetComponentsInChildren<Light>())l.enabled=false;Campaign.Tell("BUILD / Aim at the floor. Use the rotate key, Left Mouse Button to place, Right Mouse Button to cancel.");return true;}
        public void CancelBuild(){if(Building)LastCancelFrame=Time.frameCount;if(movingStarterShelf){movingStarterShelf.ApplyPlacement(starterShelfOriginalPosition,starterShelfOriginalRotation.eulerAngles.y);movingStarterShelf=null;Physics.SyncTransforms();}if(movingStarterCheckout){movingStarterCheckout.transform.SetPositionAndRotation(starterCheckoutOriginalPosition,starterCheckoutOriginalRotation);movingStarterCheckout=null;RestoreCheckout();Physics.SyncTransforms();}string cancelledId=BuildingId;BuildingId=null;if(ghost){ghost.SetActive(false);Destroy(ghost);}ghost=null;if(!string.IsNullOrEmpty(cancelledId))ReturnStoredToDelivery(cancelledId,"Furniture placement cancelled.");}
        bool ReturnStoredToDelivery(string id,string reason){var record=Record(id);if(record==null||record.status!=FurnitureStatus.Stored)return false;var slots=Campaign.AvailableDeliverySlots();if(slots.Count==0){Campaign.Tell("No free delivery space. Your furniture is still saved in Owned Furniture; clear the receiving area to return it as a box.");return false;}if(BuildingId==id){BuildingId=null;if(ghost){ghost.SetActive(false);Destroy(ghost);}ghost=null;}record.status=FurnitureStatus.Delivered;record.position=slots[0];Sync();Campaign.Tell(reason+" Furniture returned to a delivery box beside the store.");return true;}
        public bool CanPlace(string id,Vector3 position,float angle,out string reason)
        {
            reason="Invalid placement or blocked walkway.";var r=Record(id);if(r==null||!Campaign.Data.started||r.repairDue>0||(r.status!=FurnitureStatus.Stored&&r.status!=FurnitureStatus.Placed)||!Finite(position)||!float.IsFinite(angle)||Mathf.Abs(position.y)>.02f)return false;
            var d=Definition(r.definitionId);var q=Quaternion.Euler(0,angle,0);var half=d.size/2;
            if(d.kind==FurnitureKind.Checkout)
            {
                var approach=position+q*new Vector3(0,0,-1);
                if(!AtStore(approach)||!NavMesh.SamplePosition(approach,out _, .3f,NavMesh.AllAreas))return false;
                if(Physics.OverlapCapsule(approach+Vector3.up*.55f,approach+Vector3.up*1.45f,.35f,~0,QueryTriggerInteraction.Ignore).Any(c=>!c.GetComponentInParent<PlayerController>()&&c.GetComponentInParent<FurnitureWorldHandle>()?.id!=id))return false;
            }
            if(!Physics.Raycast(position+Vector3.up*.15f,Vector3.down,out var floor,.3f,~0,QueryTriggerInteraction.Ignore)||floor.normal.y<.9f)return false;
            foreach(float x in new[]{-half.x,half.x})foreach(float z in new[]{-half.z,half.z})if(!AtStore(position+q*new Vector3(x,0,z)))return false;
            if(Vector2.Distance(new Vector2(position.x,position.z),new Vector2(-19,-2.25f))<1.2f+Mathf.Max(half.x,half.z))return false;
            foreach(var c in Physics.OverlapBox(position+Vector3.up*half.y,half-new Vector3(.015f,.02f,.015f),q,~0,QueryTriggerInteraction.Ignore))if(c.GetComponentInParent<FurnitureWorldHandle>()?.id!=id)return false;
            // A conservative graph checks all shelf approaches and the cashier against expanded furniture footprints.
            if(!RoutesClear(id,position,angle,d.size))return false;reason="";return true;
        }
        bool RoutesClear(string id,Vector3 p,float angle,Vector3 size)
        {
            const float step=.32f;int tier=Mathf.Clamp(Campaign.Data.expansionLevel,0,Campaign.MaximumExpansionLevel);int nx=Mathf.CeilToInt((Campaign.StoreWidth-.88f)/step)+1,nz=Mathf.CeilToInt((Campaign.StoreDepth-.88f)/step)+1;float minX=-23f-2*tier+.44f,minZ=-2.5f+.44f;var free=new bool[nx,nz];
            for(int x=0;x<nx;x++)for(int z=0;z<nz;z++){
                Vector3 v=new Vector3(minX+x*step,0,minZ+z*step);var local=Quaternion.Euler(0,-angle,0)*(v-p);if(Mathf.Abs(local.x)<size.x/2+.5f&&Mathf.Abs(local.z)<size.z/2+.5f)continue;
                free[x,z]=!Physics.OverlapCapsule(v+Vector3.up*.55f,v+Vector3.up*1.45f,.47f,~0,QueryTriggerInteraction.Ignore).Any(c=>!c.GetComponentInParent<PlayerController>()&&c.GetComponentInParent<FurnitureWorldHandle>()?.id!=id);
            }
            Vector2Int Cell(Vector3 v)=>new Vector2Int(Mathf.Clamp(Mathf.RoundToInt((v.x-minX)/step),0,nx-1),Mathf.Clamp(Mathf.RoundToInt((v.z-minZ)/step),0,nz-1));
            var start=Cell(new Vector3(-19,0,-1.7f));var seen=new HashSet<Vector2Int>();var todo=new Queue<Vector2Int>();if(!free[start.x,start.y])return false;todo.Enqueue(start);seen.Add(start);
            while(todo.Count>0){var a=todo.Dequeue();foreach(var delta in new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right}){var b=a+delta;if(b.x>=0&&b.x<nx&&b.y>=0&&b.y<nz&&free[b.x,b.y]&&seen.Add(b))todo.Enqueue(b);}}
            return new[]{new Vector3(-20.2f,0,1.2f),new Vector3(-20.2f,0,.4f),new Vector3(-17.7f,0,-.8f),Campaign.checkoutPoint}.All(v=>seen.Contains(Cell(v)));
        }
        public bool Place(string id,Vector3 p,float angle){if(!CanPlace(id,p,angle,out var error)){if(!ReturnStoredToDelivery(id,error))Campaign.Tell(error);return false;}var r=Record(id);r.position=p;r.yaw=Mathf.Repeat(angle,360);r.status=FurnitureStatus.Placed;RemoveObject(id);CancelBuild();Sync();if(Campaign.Data.activeCheckout==id)RestoreCheckout();Physics.SyncTransforms();return true;}
        public bool Store(string id){var r=Record(id);if(!Quiet()||r==null||r.status!=FurnitureStatus.Placed||Definition(r.definitionId).kind==FurnitureKind.Checkout||r.repairDue>0||Campaign.Data.activeCheckout==id||Campaign.ShelfQuantity("furniture:"+id)>0)return false;r.status=FurnitureStatus.Stored;RemoveObject(id);if(BuildingId==id)CancelBuild();return true;}
        public bool Sell(string id){var r=Record(id);if(busy||!Quiet()||r==null||(r.status!=FurnitureStatus.Stored&&r.status!=FurnitureStatus.Placed)||Definition(r.definitionId).kind==FurnitureKind.Checkout||r.repairDue>0||Campaign.Data.activeCheckout==id||Campaign.ShelfQuantity("furniture:"+id)>0||(long)Manager.Money+r.resale>int.MaxValue)return false;
            busy=true;try{r.status=FurnitureStatus.Sold;RemoveObject(id);if(BuildingId==id)CancelBuild();if(r.resale>0&&!Manager.TryCredit(r.resale,"Furniture resold."))throw new InvalidOperationException("Validated furniture credit failed");Campaign.Data.furnitureResale+=r.resale;Campaign.Data.expenses+=r.paid-r.resale;return true;}finally{busy=false;}}
        public bool Use(string id){var r=Record(id);if(r==null||r.status!=FurnitureStatus.Placed||!Near(r.position)||r.repairDue>0||r.condition<=0)return false;
            var definition=Definition(r.definitionId);if(definition==null)return false;var kind=definition.kind;if(kind==FurnitureKind.Computer){r.condition--;Campaign.UI.Show("overview");return true;}
            if(kind==FurnitureKind.Checkout){if(!Quiet()){if(Campaign.Data.activeCheckout!=id)return false;Campaign.UI.Show("checkout");return true;}var approach=r.position+Quaternion.Euler(0,r.yaw,0)*new Vector3(0,0,-1);if(!NavMesh.SamplePosition(approach,out var hit,.35f,NavMesh.AllAreas))return false;Campaign.Data.activeCheckout=id;Campaign.checkoutPoint=hit.position;Campaign.UI.Show("checkout");return true;}
            if(kind==FurnitureKind.RepairBench||kind==FurnitureKind.Tools){Campaign.UI.Show("maintenance");return true;}
            if(kind==FurnitureKind.AssemblyTable){Manager.GetComponent<MainMenuUI>().OpenAssembly();return true;}
            if(kind==FurnitureKind.Shelf||kind==FurnitureKind.Cabinet||kind==FurnitureKind.DemoTable){Campaign.UI.Show("supplier");int capacity=kind==FurnitureKind.DemoTable?4:definition.id=="small_shelf"?12:24;Campaign.Tell((kind==FurnitureKind.DemoTable?"Bàn trải nghiệm":"Kệ trưng bày")+" chứa tối đa "+capacity+" sản phẩm. Hãy mở thùng giao hàng để xếp hàng lên.");return true;}return false;}
        public int StorageBonus=>0;
        public bool Maintain(string id){var r=Record(id);if(busy||r==null||r.status!=FurnitureStatus.Placed||r.condition>=100||r.repairDue>0)return false;
            bool bench=Records.Any(a=>a.status==FurnitureStatus.Placed&&Definition(a.definitionId).kind==FurnitureKind.RepairBench&&Near(a.position));if(!bench)return false;
            bool tools=Records.Any(a=>a.status==FurnitureStatus.Placed&&Definition(a.definitionId).kind==FurnitureKind.Tools);
            int cost=Mathf.Max(1,Config.maintenanceCost/(tools?2:1));busy=true;try{if(!Manager.TryDebit(cost,"Maintenance paid."))return false;r.repairDue=Campaign.Data.clock+Mathf.Max(.1f,Config.maintenanceSeconds/(tools?2:1));Campaign.Data.expenses+=cost;return true;}finally{busy=false;}}
        public bool CheckoutReady(){var r=Record(Campaign.Data.activeCheckout);return r==null||(r.status==FurnitureStatus.Placed&&r.condition>0&&r.repairDue==0);}
        public void WearCheckout(){var r=Record(Campaign.Data.activeCheckout);if(r!=null)r.condition=Mathf.Max(0,r.condition-1);}
        public void RestoreCheckout(){var r=Record(Campaign.Data.activeCheckout);if(r!=null){Campaign.checkoutPoint=r.position+Quaternion.Euler(0,r.yaw,0)*new Vector3(0,0,-1);return;}var station=StarterCheckout();Campaign.checkoutPoint=station?station.transform.position+station.transform.rotation*new Vector3(-1.4f,-.5f,-.6f):new Vector3(-18.4f,0,.6f);}
        public void UseOriginalCheckout(){if(Quiet()){Campaign.Data.activeCheckout="";RestoreCheckout();}}
        public static bool Finite(Vector3 p)=>float.IsFinite(p.x)&&float.IsFinite(p.y)&&float.IsFinite(p.z);
        public static void Validate(BusinessState state,BusinessBalance config=null){if(state.furniture==null)state.furniture=new List<FurnitureRecord>();var ids=new HashSet<string>();foreach(var r in state.furniture){if(r==null||string.IsNullOrWhiteSpace(r.id)||!ids.Add(r.id)||string.IsNullOrWhiteSpace(r.definitionId)||!Enum.IsDefined(typeof(FurnitureStatus),r.status)||r.paid<=0||r.resale<0||r.resale>r.paid||r.condition<0||r.condition>100||!Finite(r.position)||!float.IsFinite(r.yaw)||!float.IsFinite(r.due)||!float.IsFinite(r.deliveryRemainingSeconds)||r.deliveryRemainingSeconds<0||!float.IsFinite(r.repairDue)||r.repairDue<0)throw new System.IO.InvalidDataException("Invalid furniture ownership.");if(config!=null&&!config.furniture.Any(d=>d.id==r.definitionId&&d.prefab&&d.icon))throw new System.IO.InvalidDataException("Furniture prefab not found.");}if(state.furnitureSpent<0||state.furnitureResale<0||(!string.IsNullOrEmpty(state.activeCheckout)&&!state.furniture.Any(r=>r.id==state.activeCheckout&&r.status==FurnitureStatus.Placed&&(config==null||config.furniture.Any(d=>d.id==r.definitionId&&d.kind==FurnitureKind.Checkout)))))throw new System.IO.InvalidDataException("Invalid furniture ledger.");}
    }
}
