# Development status — Full Game request

Branch: `feature/full-game-development-20261130`.
Project: `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`.
Main scene: `Assets/Scenes/TechStore.unity`.
Unity 6000.3.29f1, URP retained, DirectX 11, Windows x64.

**The full-game request is NOT complete. This checkpoint includes Phase 1 and Furniture Shop, not the final campaign.** The original Vietnamese specification and the Furniture Shop supplement are in [Docs/FullGame-Request.md](Docs/FullGame-Request.md).

## Furniture Shop increment

Implemented in the current main scene: twelve configured prefab/Sprite catalog entries; real wallet purchases, level gates and insufficient-funds rejection; shared receiving slots; physical package carrying/unpacking; owned storage; Build Mode with rotation, collision/entrance/path checks and NavMesh carving; free arrangement; one-time resale at 60% original price; functional management PC, cashier, capacity shelves, lamp and paid/timed furniture maintenance with tool discounts; capped passive decor effects; schema-3 save/load with schema-1/2 compatibility. This does not complete campaign level progression or customer-device repairs. See [usage and scope](Docs/FurnitureShop/README.md) and [verification](Docs/FurnitureShop/Verification.md).

## Implemented and integrated

- New branch and full Assets/ProjectSettings backup under `Backups/FullGame-*`; additional scene snapshots in `Backups/CampaignSceneSnapshots/`.
- Installer executed and main scene saved, rather than leaving an unexecuted generator.
- Existing premium district and large showroom retained. A separate 6×5m startup shop has a checkout counter, two shelves, repair-table prop, management computer, receiving pad, recycling bin and automatic door.
- New Game opens a Vietnamese story/loan/rent confirmation. Acceptance creates a Level 1 campaign with 10m savings + 50m loan − 5m prepaid rent = 55m cash, 50m debt, no employees and zero shelf stock. Tutorial can be skipped explicitly.
- Large showroom entrance is gated at Level 5. Its product displays are unavailable to Level 1 customers. This does not implement the Level 2–5 upgrade sequence.
- Supplier UI: rendered product photos, cart quantities, wholesale/reference prices, shipping cost and explicit payment. Phase 1 orderable products are mouse, keyboard and SSD.
- Delayed shipments create physical, uniquely identified boxes in the receiving area. E picks up, F opens, Q places, E on the matching shelf transfers one unit, E at recycling removes an empty box. Held-box distance is shortened against colliders to avoid carrying through shelves/walls.
- Shelf quantities remain in the existing ProductService. Shipment quantities represent unshelved goods only. No second wallet or duplicated store inventory was introduced.
- Street customer follows NavMesh to stocked startup shelves, reserves a queue position, waits at the counter and exits through the street after payment or patience timeout. Closed stores do not spawn new customers.
- Player checkout: scan → receive payment → enter exact change (card: zero) → confirm. Existing SalesService commits stock/revenue only on valid completion. Repeated confirmation cannot pay the same ticket twice.
- Day/time, opening/closing, a basic end-day operating charge/summary and end-day save exist. Full recurring finance, interest, arrears and bankruptcy are not implemented.
- Schema 3 persists campaign data and furniture ownership/pose/status. Schemas 1 and 2 remain readable by SaveGameService. Campaign saves retain `tech-store-campaign-v2.json` for migration in place; the previous `tech-store.json` is preserved, not silently converted into campaign progression.
- Main/pause menu has Vietnamese controls and working settings for volume, sensitivity, resolution, fullscreen and quality. Shift runs; Ctrl or C crouches. UI locks look controls. Mini map marks the startup shop and receiving area.

## Phase coverage

| Phase | Actual status |
|---|---|
| 1 — core business loop | Integrated and automatically tested; physical NPC/cashier loop also executed in Windows development build. Manual acceptance of every control/UI combination remains. |
| 2 — used devices, diagnosis/repair, resale, campaign PC assembly, Build Mode | **Partial:** purchased-furniture Build Mode and furniture maintenance implemented. Used devices/customer repairs remain absent. Existing TV4 assembly remains in source/legacy scenes; campaign access is gated and its stock/cost integration is not complete. |
| 3 — employees, complete finance/debt schedule, reputation, quests, Level 1→5, property purchase | **Not implemented.** Initial loan/day/cost fields are foundations only. No paid upgrades, staff AI or property ownership UI exists. |
| 4 — full achievements, all ten end conditions, completion/bankruptcy, cinematics, victory/game-over | **Not implemented.** Only first-order and first-sale achievements exist. No TECH EMPIRE achievement, GameCompleted or final ending is claimed. |
| 5 — product polish/performance/release | Existing district, signage and map retained; campaign UI/boxes improved. Audio, final cinematic, full localization of remaining legacy screens, performance profiling and release acceptance remain. Build supplied is a **development** build. |

## Verified evidence

- Edit Mode: **35/35 passed**; Play Mode: **19/19 passed**. XML is copied into `Docs/Campaign/Validation/`.
- Tests cover debit/credit without sale income, corrupt/duplicate-box saves, goods conservation, manual checkout/no idle income, physical street NPC arrival/exit, snapshot restore, plus previous navigation/scene/assembly/service regressions.
- Windows run result: `Docs/Campaign/Runtime-1080p/runtime-result.txt`; further runtime outputs, if present, are stored beside it. Test harness uses a separate save in the evidence folder and never writes the player's campaign save.
- The proof run ordered two mice and one keyboard, carried/opened a box, shelved two mice, processed one real queued NPC for 200,000 VNĐ, retained one mouse on the shelf and restored the campaign save.
- Runtime images are explicit camera/Canvas renders from the running development player. They do not capture IMGUI reticles or prove real mouse/keyboard clicks. FPS is **not validated**, because the hidden window may skip normal rendering.

## Exact continuation points

1. Inspect `BusinessCampaign`, `BusinessCampaignUI`, `BusinessBalance`, `BusinessStation`, `TechStoreCampaignInstaller`, schema-2 SaveGameService and the new tests. Do not re-run the older demo/main-map/preview generators; they predate campaign integration.
2. Finish manual Phase 1 acceptance and expand tests for cash change, full receiving pad, cancelled queue, save while holding, simultaneous queue shifts and day rollover with pending delivery.
3. Phase 2: add persistent used-device IDs and physical transfer states; negotiate through an actual seller NPC; consume existing ProductService parts for repairs; use one-way repair/retest/list/sell transitions. Integrate actual existing AssemblyService compatibility rules, shared stock and cost before exposing campaign assembly.
4. Extend purchased-furniture Build Mode to future expansion footprints and wall/ceiling attachments. Existing product display shelves remain fixed; purchased reserve shelves change capacity without duplicating ProductService stock.
5. Before Phase 3 economy, widen FinanceService's lifetime revenue and the corresponding save fields beyond Int32: the current revenue cap can prevent a 1b cumulative-profit end condition at normal wholesale margins. Keep GameManager as the single wallet and provide a tested schema migration.
6. Configure five paid upgrades/areas, employees that perform actual work, recurring rent/debt/interest, ledger/reports, reputation, quests and property purchase. Preserve existing showroom as the final shop; do not expose Level 6.
7. Only then implement and test all ten conjunctive victory conditions from the supplied specification, reject developer/test statistics, persist completion, stop all business simulation and add actual ending/game-over flows.
8. Add audio, final UI/localization polish, real-window 1080p profiling, prolonged gameplay/save regression and release build. Remove/guard the pre-existing legacy `TechStoreRuntimeEvidence` release hook; the new `CampaignRuntimeEvidence` body is already development/editor-only. Update this status rather than treating earlier partial progress as completion.

No merge or push performed. Existing uncommitted visual/environment work is retained as a dependency of this checkpoint. Backups and the original save remain available.
