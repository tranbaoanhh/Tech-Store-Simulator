using UnityEngine;

namespace TechStoreSimulator
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float moveSpeed = 4.5f;
        [SerializeField] float mouseSensitivity = 2f;
        [SerializeField] float gravity = -20f;
        [SerializeField, Min(0f)] float jumpHeight = 1.2f;

        [Header("Crouch")]
        [SerializeField, Min(0.1f)] float standingHeight = 1.8f;
        [SerializeField, Min(0.1f)] float crouchingHeight = 1f;
        [SerializeField, Min(0f)] float crouchSpeed = 2f;
        [SerializeField, Min(0.1f)] float stanceTransitionSpeed = 4f;
        [Header("Interaction")]
        [SerializeField] float interactionDistance = 3f;
        [SerializeField] Camera playerCamera;
        CharacterController controller;
        float yVelocity;
        float pitch;
        bool isCrouching;
        Vector3 standingCenter;
        Vector3 standingCameraLocalPosition;
        string hint = "";
        public float MouseSensitivity=>mouseSensitivity;
        public void SetMouseSensitivity(float value){mouseSensitivity=Mathf.Clamp(value,.1f,10);}

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            mouseSensitivity=PlayerPrefs.GetFloat("BusinessMouse",mouseSensitivity);AudioListener.volume=PlayerPrefs.GetFloat("BusinessVolume",1);
            if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>();
            // Preserve the existing capsule's foot position, including offset centers.
            standingHeight = Mathf.Max(standingHeight, controller.radius * 2f);
            crouchingHeight = Mathf.Clamp(crouchingHeight, controller.radius * 2f, standingHeight);
            standingCenter = controller.center + Vector3.up * (standingHeight - controller.height) * 0.5f;
            controller.height = standingHeight;
            controller.center = standingCenter;
            if (playerCamera != null)
                standingCameraLocalPosition = playerCamera.transform.localPosition;
        }

        void Start()
        {
            StoreUIInput.RefreshCursor();
        }

        void Update()
        {
            if (StoreUIInput.Blocked) { hint = ""; return; }
            var map=FindFirstObjectByType<global::TechStoreMiniMap>();if(map && map.Expanded)return;
            if(GameManager.Instance && GameManager.Instance.GetComponent<BusinessCampaign>() is BusinessCampaign campaign && campaign.UIOpen)return;
            if (Cursor.lockState != CursorLockMode.Locked) return;
            Look();
            UpdateCrouch();
            Move();
            Interact();
        }

        void LateUpdate() { StoreUIInput.RefreshCursor(); }

        void Look()
        {
            float yaw = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
            transform.Rotate(Vector3.up * yaw);
            pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f);
            if (playerCamera != null) playerCamera.transform.localEulerAngles = new Vector3(pitch, 0, 0);
        }

        void UpdateCrouch()
        {
            if (GameplayBindings.Down(KeyCode.C))
            {
                if (!isCrouching) isCrouching = true;
                else if (CanStand()) isCrouching = false;
            }

            // Recheck while rising in case the player moves under a ceiling.
            if (!isCrouching && controller.height < standingHeight && !CanStand())
                isCrouching = true;

            float targetHeight = isCrouching ? crouchingHeight : standingHeight;
            float height = Mathf.MoveTowards(controller.height, targetHeight,
                stanceTransitionSpeed * Time.deltaTime);
            controller.height = height;
            controller.center = standingCenter + Vector3.up * (height - standingHeight) * 0.5f;

            if (playerCamera != null)
            {
                Vector3 offset = transform.TransformVector(Vector3.up * (height - standingHeight));
                Transform cameraParent = playerCamera.transform.parent;
                playerCamera.transform.localPosition = standingCameraLocalPosition +
                    (cameraParent != null ? cameraParent.InverseTransformVector(offset) : offset);
            }
        }

        bool CanStand()
        {
            Vector3 scale = transform.lossyScale;
            float radius = controller.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
            float height = Mathf.Max(standingHeight * Mathf.Abs(scale.y), radius * 2f);
            Vector3 center = transform.TransformPoint(standingCenter);
            Vector3 endOffset = transform.up * (height * 0.5f - radius);
            // A small inset avoids treating contact with the floor as an obstruction.
            float inset = Mathf.Min(controller.skinWidth * Mathf.Abs(scale.y), radius * 0.1f);
            Collider[] overlaps = Physics.OverlapCapsule(center - endOffset, center + endOffset,
                Mathf.Max(0.001f, radius - inset), Physics.AllLayers, QueryTriggerInteraction.Ignore);
            foreach (Collider obstacle in overlaps)
            {
                if (obstacle == controller || obstacle.transform.IsChildOf(transform)) continue;
                if (Physics.GetIgnoreLayerCollision(gameObject.layer, obstacle.gameObject.layer) ||
                    Physics.GetIgnoreCollision(controller, obstacle)) continue;
                return false;
            }
            return true;
        }

        void Move()
        {
            float h = ((GameplayBindings.Held(KeyCode.D)?1f:0f)-(GameplayBindings.Held(KeyCode.A)?1f:0f));
            float v = ((GameplayBindings.Held(KeyCode.W)?1f:0f)-(GameplayBindings.Held(KeyCode.S)?1f:0f));
            Vector3 direction = (transform.right * h + transform.forward * v).normalized;
            if (controller.isGrounded && yVelocity < 0) yVelocity = -2f;
            if (GameplayBindings.Down(KeyCode.Space) && controller.isGrounded && !isCrouching &&
                controller.height >= standingHeight && gravity < 0f)
                yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            yVelocity += gravity * Time.deltaTime;
            float speed = isCrouching || controller.height < standingHeight ? crouchSpeed : moveSpeed;
            if(!isCrouching && controller.height>=standingHeight && GameplayBindings.Held(KeyCode.LeftShift))speed*=1.6f;
            CollisionFlags flags = controller.Move((direction * speed + Vector3.up * yVelocity) * Time.deltaTime);
            if ((flags & CollisionFlags.Above) != 0 && yVelocity > 0f) yVelocity = 0f;
        }

        void Interact()
        {
            hint = "";
            if(GameManager.Instance && GameManager.Instance.GetComponent<FurnitureShop>() is FurnitureShop furniture && furniture.Building)return;
            if (playerCamera == null) return;
            Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
            if (TryInteractionHit(ray, out RaycastHit hit))
            {
                var business = GameManager.Instance ? GameManager.Instance.GetComponent<BusinessCampaign>() : null;
                string shelfProduct = ShelfProduct(hit.collider, hit.point);
                if (business && business.Data.started && !string.IsNullOrEmpty(shelfProduct))
                {
                    var shelf=hit.collider.GetComponentInParent<ShelfController>();
                    string key=shelf?shelf.KeyFor(shelfProduct):business.DefaultShelfKey(shelfProduct);
                    int capacity=shelf&&shelf.ownedSize!=Vector3.zero?shelf.capacity:business.balance.shelfCapacity+business.GetComponent<FurnitureShop>().StorageBonus;
                    hint = business.ShelfPrompt(shelfProduct,key,capacity);
                    if(business.ShelfQuantity(key)>0)hint+=" | "+(business.CanReturnFromShelf(shelfProduct,key)?"Chuột phải: trả 1 món vào thùng":"Mở thùng cùng loại, chuột phải để lấy xuống");
                    var ownedShelf=hit.collider.GetComponentInParent<global::FurnitureWorldHandle>();
                    if(ownedShelf&&business.HeldBoxId==null){hint+=" | ["+GameplayBindings.Label(KeyCode.G)+"] Di chuyển kệ";if(GameplayBindings.Down(KeyCode.G))business.GetComponent<FurnitureShop>().BeginBuild(ownedShelf.id);}
                    else if(shelf&&shelf.IsMovableStarterShelf&&business.HeldBoxId==null){hint+=" | ["+GameplayBindings.Label(KeyCode.G)+"] Di chuyển kệ";if(GameplayBindings.Down(KeyCode.G))business.GetComponent<FurnitureShop>().BeginMoveStarterShelf(shelf);}
                    if (GameplayBindings.Down(KeyCode.E) || Input.GetMouseButtonDown(0)) business.StockAt(shelfProduct,key,capacity);
                    else if (Input.GetMouseButtonDown(1) && business.ShelfQuantity(key)>0) business.ReturnFromShelf(shelfProduct,key);
                    return;
                }
                var owned=hit.collider.GetComponentInParent<global::FurnitureWorldHandle>();
                if(owned){if(GameplayBindings.Down(KeyCode.G))GameManager.Instance.GetComponent<FurnitureShop>().BeginBuild(owned.id);hint=owned.GetInteractionPrompt();if(GameplayBindings.Down(KeyCode.E))owned.Interact();return;}
                var station=hit.collider.GetComponentInParent<global::BusinessStation>();
                if(station){if(station.kind==global::BusinessStation.Kind.Shelf){var campaign=GameManager.Instance.GetComponent<BusinessCampaign>();if(Input.GetMouseButtonDown(0))campaign.StockHeld(station.productId);if(Input.GetMouseButtonDown(1))campaign.UnstockHeld(station.productId);}if(station.kind==global::BusinessStation.Kind.Checkout&&GameplayBindings.Down(KeyCode.G)){GameManager.Instance.GetComponent<FurnitureShop>().BeginMoveStarterCheckout(station);return;}hint=station.GetInteractionPrompt();if(GameplayBindings.Down(KeyCode.E))station.Interact();return;}
                // Interactable on hit object or its parent
                var target = hit.collider.GetComponentInParent<ProductInteraction>();
                if (target != null)
                {
                    hint = GameplayBindings.Label(KeyCode.E)+" : Mua " + target.DisplayName;
                    if(business && business.Data.started){hint="Trưng bày hàng trên kệ / Phục vụ khách tại quầy thanh toán";return;}
                    if (GameplayBindings.Down(KeyCode.E)) target.TryBuy();
                }
            }
        }

        public static string ShelfProduct(Collider collider, Vector3 point)
        {
            var station = collider.GetComponentInParent<global::BusinessStation>();
            if (station && station.kind == global::BusinessStation.Kind.Shelf) return station.productId;
            var shelf = collider.GetComponentInParent<ShelfController>();
            if (shelf) return shelf.ProductAt(point);
            var product = collider.GetComponentInParent<ProductInteraction>();
            return product ? product.ProductId : null;
        }

        public bool TryInteractionHit(Ray ray, out RaycastHit result)
        {
            // A small aim tolerance helps narrow shelf boards. World obstacles still
            // occlude interaction; never search through a wall for a matching shelf.
            var hits = Physics.SphereCastAll(ray, .10f, interactionDistance, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a,b) => a.distance.CompareTo(b.distance));
            foreach (var hit in hits)
            {
                if (hit.collider.GetComponentInParent<PlayerController>()) continue;
                var campaign = GameManager.Instance ? GameManager.Instance.GetComponent<BusinessCampaign>() : null;
                if (campaign && campaign.IsHeldCollider(hit.collider)) continue;
                result = hit;
                return true;
            }
            result = default;
            return false;
        }

        void OnGUI()
        {
            if(StoreUIInput.Blocked)return;
            GUI.Label(new Rect(Screen.width/2f-6,Screen.height/2f-8,40,30),"+");
            var campaign = GameManager.Instance ? GameManager.Instance.GetComponent<BusinessCampaign>() : null;
            if (campaign && campaign.HeldBoxId != null)
                GUI.Box(new Rect(Screen.width/2f-220,Screen.height-165,440,65),campaign.HeldContents);
            var furniture=GameManager.Instance?GameManager.Instance.GetComponent<FurnitureShop>():null;
            if(furniture&&furniture.HeldId!=null)GUI.Box(new Rect(Screen.width/2f-240,Screen.height-165,480,65),furniture.HeldContents);
            if(furniture&&furniture.Building)GUI.Box(new Rect(Screen.width/2f-250,Screen.height-125,500,50),"XÂY DỰNG | [R] Xoay | Chuột trái: Đặt | [ESC] Hủy");
            if(!string.IsNullOrEmpty(hint))GUI.Box(new Rect(Screen.width/2f-200,Screen.height-95,400,40),hint);
            GUI.Label(new Rect(15,Screen.height-35,900,25),"ESC: Tạm dừng / Hướng dẫn | "+GameplayBindings.Label(KeyCode.M)+": Bản đồ toàn khu | "+GameplayBindings.Label(KeyCode.Tab)+": Quản lý cửa hàng");
        }
    }
}
