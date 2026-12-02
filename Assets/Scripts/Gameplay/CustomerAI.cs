using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace TechStoreSimulator
{
    /// <summary>Visits shelves and checkout using complete NavMesh paths only.</summary>
    public class CustomerAI : MonoBehaviour
    {
        [SerializeField] Vector3 checkoutPosition = new Vector3(0f, 1f, 2.2f);
        [SerializeField] Vector3 exitPosition = new Vector3(0f, 1f, -5f);
        [SerializeField, Min(0.1f)] float moveSpeed = 1.5f;
        [SerializeField, Min(0f)] float pauseAtShelf = 1.2f;
        [SerializeField, Min(0f)] float pauseAtCheckout = 0.8f;
        [SerializeField] int minBudget = 100000;
        [SerializeField] int maxBudget = 1000000;
        [SerializeField, Min(1f)] float journeyTimeout = 45f;
        [SerializeField, Min(1f)] float stalledTimeout = 8f;

        NavMeshAgent agent;
        Customer customer;
        PcBuildTicket pcBuildTicket;
        bool arrived;
        float floorY;
        BusinessCampaign campaign;
        TextMesh reactionBubble;
        public string JourneyState { get; private set; } = "Initializing";
        public bool HasNavigationFailure { get; private set; }
        public string DisplayName=>customer!=null?customer.displayName:gameObject.name;

        void Start()
        {
            if (GameManager.Instance == null) { enabled = false; return; }
            campaign=GameManager.Instance.GetComponent<BusinessCampaign>();
            if(campaign && campaign.Data.started){checkoutPosition=campaign.checkoutPoint+Vector3.up;exitPosition=campaign.exitPoint+Vector3.up;journeyTimeout=90;}
            int budgetMinimum = Mathf.Max(0, minBudget);
            int budgetMaximum = Mathf.Clamp(maxBudget, budgetMinimum, int.MaxValue - 1);
            if (campaign && campaign.Data.started && campaign.balance != null)
            {
                budgetMinimum = Mathf.Max(0, campaign.balance.customerMinimumBudget);
                budgetMaximum = Mathf.Clamp(campaign.balance.customerBaseMaximumBudget, budgetMinimum, int.MaxValue - 1);
                if (campaign.balance.catalog != null)
                {
                    foreach (var offer in campaign.balance.catalog)
                    {
                        if (offer == null || !campaign.CanAccessProduct(offer.id)) continue;
                        int currentPrice = GameManager.Instance.Products.GetProduct(offer.id)?.price ?? offer.retail;
                        budgetMaximum = Mathf.Max(budgetMaximum, Mathf.Clamp(currentPrice, budgetMinimum, int.MaxValue - 1));
                    }
                }
            }
            customer = new Customer {
                id = System.Guid.NewGuid().ToString("N"),
                displayName = "Khách hàng " + Random.Range(100, 999),
                budget = Random.Range(budgetMinimum, budgetMaximum + 1)
            };
            // Do not add an enabled agent off the mesh (Unity would log an error).
            if (!NavMesh.SamplePosition(transform.position - Vector3.up, out var spawn, 1.5f, NavMesh.AllAreas))
            {
                Fail("No NavMesh at the entrance.");
                Finish();
                return;
            }
            floorY = spawn.position.y;
            agent = GetComponent<NavMeshAgent>();
            if (agent == null) agent = gameObject.AddComponent<NavMeshAgent>();
            agent.enabled = false;
            agent.radius = 0.5f;
            agent.height = 2f;
            agent.baseOffset = 1f; // Demo capsule's pivot is at its centre.
            agent.speed = moveSpeed;
            agent.acceleration = 8f;
            agent.angularSpeed = 360f;
            agent.stoppingDistance = 0.12f;
            agent.autoRepath = true;
            transform.position = spawn.position + Vector3.up * agent.baseOffset;
            agent.enabled = true;
            if (!agent.isOnNavMesh || !agent.Warp(spawn.position + Vector3.up * agent.baseOffset))
            { Fail("Cannot place NPC on the NavMesh."); Finish(); return; }
            StartCoroutine(VisitStore());
        }

        public bool TryGetCompletePath(Vector3 destination, out NavMeshPath path)
        {
            path = new NavMeshPath();
            if (agent == null || !agent.enabled || !agent.isOnNavMesh) return false;
            destination.y = floorY;
            if (!NavMesh.SamplePosition(destination, out var target, 0.45f, agent.areaMask) || Mathf.Abs(target.position.y - floorY) > 0.25f) return false;
            return agent.CalculatePath(target.position, path) && path.status == NavMeshPathStatus.PathComplete;
        }

        public bool TryGetApproachPoint(ProductInteraction display, out Vector3 point)
        {
            point = default;
            if (display == null || agent == null) return false;
            var renderer = display.GetComponentInChildren<Renderer>();
            Bounds bounds = renderer != null ? renderer.bounds : new Bounds(display.transform.position, Vector3.one * 0.2f);
            return TryGetApproachPoint(bounds,out point);
        }

        bool TryGetApproachPoint(Transform target,out Vector3 point)
        {
            point=default;
            if(!target||agent==null)return false;
            var renderer=target.GetComponentInChildren<Renderer>();
            Bounds bounds=renderer!=null?renderer.bounds:new Bounds(target.position,Vector3.one*.2f);
            return TryGetApproachPoint(bounds,out point);
        }

        bool TryGetApproachPoint(Bounds bounds,out Vector3 point)
        {
            point=default;
            if(agent==null)return false;
            float clearance = agent.radius + 0.45f;
            var candidates = new [] {
                new Vector3(bounds.min.x - clearance, floorY, bounds.center.z),
                new Vector3(bounds.max.x + clearance, floorY, bounds.center.z),
                new Vector3(bounds.center.x, floorY, bounds.min.z - clearance),
                new Vector3(bounds.center.x, floorY, bounds.max.z + clearance)
            };
            float shortest = float.PositiveInfinity;
            bool found = false;
            foreach (var candidate in candidates)
            {
                if (!TryGetCompletePath(candidate, out var path)) continue;
                float length = 0f;
                for (int i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
                if (length >= shortest) continue;
                shortest = length;
                point = path.corners[path.corners.Length - 1];
                found = true;
            }
            return found;
        }

        IEnumerator Travel(Vector3 destination, string state)
        {
            arrived = false;
            JourneyState = state;
            if (!TryGetCompletePath(destination, out var path) || !agent.SetPath(path))
            { Fail("Cannot find a path to " + state + "."); yield break; }
            float elapsed = 0f, stalled = 0f;
            Vector3 lastProgress = transform.position;
            while (agent != null && agent.enabled && agent.isOnNavMesh && GameManager.Instance != null)
            {
                // Pausing the menu/assembly UI also pauses navigation and its timeouts.
                if (Time.timeScale == 0f) { yield return null; continue; }
                if (!agent.pathPending)
                {
                    if (agent.pathStatus != NavMeshPathStatus.PathComplete) break;
                    if (agent.remainingDistance <= agent.stoppingDistance + 0.05f) { arrived = true; yield break; }
                    if (!agent.hasPath) break;
                }
                elapsed += Time.deltaTime;
                if (Vector3.Distance(transform.position, lastProgress) > 0.05f) { lastProgress = transform.position; stalled = 0f; }
                else stalled += Time.deltaTime;
                if (elapsed >= journeyTimeout || stalled >= stalledTimeout) break;
                yield return null;
            }
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
            Fail("Path blocked or NPC cannot continue: " + state + ".");
        }

        IEnumerator VisitStore()
        {
            // Product Start callbacks must finish registering stock first.
            yield return null;
            if (GameManager.Instance == null) { Finish(); yield break; }
            Vector3 approach = default;
            if(campaign&&campaign.Data.started&&campaign.TryBeginPcBuildOrder(this,out pcBuildTicket))
            {
                var furniture=campaign.GetComponent<FurnitureShop>();
                if(!furniture||!TryGetApproachPoint(furniture.AssemblyTableAnchor,out approach))
                {
                    campaign.CancelPcBuildOrder(pcBuildTicket);
                    ShowReaction("Không tìm được đường đến bàn lắp PC!");
                    yield return LeaveStore();
                    yield break;
                }

                ShowReaction("Muốn lắp PC!");
                Report(customer.displayName+" đang đến bàn lắp PC.");
                yield return Travel(approach,"ToAssemblyBench");
                if(!arrived)
                {
                    campaign.CancelPcBuildOrder(pcBuildTicket);
                    yield return LeaveStore();
                    yield break;
                }

                JourneyState="WaitingForPCBuild";
                Report(customer.displayName+" đang chờ hoàn thành bộ PC.");
                float wait=0f;
                float patience=Mathf.Max(1f,campaign.balance.patienceSeconds*furniture.PatienceMultiplier);
                while(!pcBuildTicket.completed&&!pcBuildTicket.cancelled&&wait<patience)
                {
                    if(Time.timeScale>0f)wait+=Time.deltaTime;
                    yield return null;
                }
                if(!pcBuildTicket.completed)
                {
                    campaign.CancelPcBuildOrder(pcBuildTicket);
                    Report(customer.displayName+" rời cửa hàng vì đơn lắp PC đã hết hạn.");
                }
                yield return LeaveStore();
                yield break;
            }
            var displays = new List<ProductInteraction>(FindObjectsByType<ProductInteraction>(FindObjectsSortMode.None));
            ProductInteraction chosen = null;
            bool stockedProduct = false, reachableProduct = false, priceTooHigh = false;
            while (displays.Count > 0)
            {
                int index = Random.Range(0, displays.Count);
                var display = displays[index]; displays.RemoveAt(index);
                if (!GameManager.Instance.Products.TryGet(display.ProductId, out Product product) || product.stock <= 0) continue;
                stockedProduct = true;
                if (!TryGetApproachPoint(display, out approach)) continue;
                reachableProduct = true;
                bool aboveMarket = campaign && campaign.Data.started && product.price > campaign.MarketReferencePrice(product.id) * 1.4f;
                if(campaign && campaign.Data.started && (customer.budget<product.price || aboveMarket)){priceTooHigh=true;continue;}
                chosen = display;
                break;
            }
            if (chosen == null)
            {
                string reason = !stockedProduct ? "Hết hàng!" : !reachableProduct ? "Không tìm được lối đến kệ." : priceTooHigh ? "Giá cao quá!" : "Không tìm thấy món phù hợp.";
                ShowReaction(reason);
                Report(customer.displayName + " rời cửa hàng: " + reason);
                yield return new WaitForSeconds(2f);
                yield return LeaveStore();
                yield break;
            }
            Report(customer.displayName + " is browsing " + chosen.name + ".");
            yield return Travel(approach, "ToProduct");
            if (!arrived) { yield return LeaveStore(); yield break; }
            yield return new WaitForSeconds(pauseAtShelf);
            Report(customer.displayName + " is taking a product to checkout.");
            CheckoutTicket ticket=null;
            if(campaign && campaign.Data.started)
            {
                ticket=campaign.Enqueue(this,chosen.ProductId,customer.budget);if(ticket==null){yield return LeaveStore();yield break;}
                checkoutPosition=campaign.QueuePoint(ticket)+Vector3.up;
            }
            yield return Travel(checkoutPosition, "ToCheckout");
            if (!arrived) { if(ticket!=null)campaign.Cancel(ticket);yield return LeaveStore(); yield break; }
            if(ticket!=null)
            {
                JourneyState="WaitingForCashier";float wait=0;Vector3 last=campaigNPoint();
                while(!ticket.completed && !ticket.cancelled && wait<campaign.balance.patienceSeconds*(campaign.GetComponent<FurnitureShop>()?campaign.GetComponent<FurnitureShop>().PatienceMultiplier:1))
                {
                    if(Time.timeScale>0){wait+=Time.deltaTime;Vector3 point=campaigNPoint();if(Vector3.Distance(last,point)>.1f && TryGetCompletePath(point,out var path)){agent.SetPath(path);last=point;}}
                    yield return null;
                }
                if(!ticket.completed)campaign.Cancel(ticket);yield return LeaveStore();yield break;
                Vector3 campaigNPoint()=>campaign.QueuePoint(ticket)+Vector3.up*floorY;
            }
            yield return new WaitForSeconds(pauseAtCheckout);
            if (GameManager.Instance == null || chosen == null) { Finish(); yield break; }
            bool success = GameManager.Instance.TrySell(chosen.ProductId, 1, customer.budget, out Order order, out string error);
            Report(success ? customer.displayName + " bought " + chosen.name + " successfully: " + order.total.ToString("N0") + " VND." : customer.displayName + " could not buy: " + error);
            yield return LeaveStore();
        }

        IEnumerator LeaveStore()
        {
            yield return Travel(exitPosition, "ToExit");
            Finish(); // No teleport fallback: safely retire an unreachable/stuck customer.
        }

        void Fail(string reason) { HasNavigationFailure = true; Report(reason); }
        void Report(string message) { if (GameManager.Instance != null) GameManager.Instance.SetStatus(message); }
        void ShowReaction(string message)
        {
            if (reactionBubble) Destroy(reactionBubble.gameObject);
            var bubble = new GameObject("Customer reaction", typeof(TextMesh));
            bubble.transform.SetParent(transform, false);
            bubble.transform.localPosition = Vector3.up * 1.65f;
            reactionBubble = bubble.GetComponent<TextMesh>();
            reactionBubble.text = message;
            reactionBubble.anchor = TextAnchor.MiddleCenter;
            reactionBubble.alignment = TextAlignment.Center;
            reactionBubble.characterSize = .09f;
            reactionBubble.fontSize = 48;
            reactionBubble.color = message.StartsWith("Hết") ? new Color(1f,.42f,.35f) : new Color(1f,.78f,.3f);
        }

        void LateUpdate()
        {
            if (!reactionBubble || !Camera.main) return;
            reactionBubble.transform.rotation = Quaternion.LookRotation(reactionBubble.transform.position - Camera.main.transform.position);
        }
        void Finish()
        {
            JourneyState = HasNavigationFailure ? "Retired" : "Completed";
            if(campaign&&pcBuildTicket!=null&&!pcBuildTicket.completed)campaign.CancelPcBuildOrder(pcBuildTicket);
            if (agent != null && agent.enabled && agent.isOnNavMesh) agent.ResetPath();
            gameObject.SetActive(false);
            if(campaign && campaign.Data.started)Destroy(gameObject);
        }
    }
}
