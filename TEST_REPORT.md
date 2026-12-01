# Test report — startup business checkpoint

Unity 6000.3.29f1, URP, Direct3D11, Windows x64 development player.

## Automated verification

- Edit Mode: **35 passed**.
- Play Mode: **19 passed**.
- XML: `Docs/Campaign/Validation/campaign-EditMode.xml` and `campaign-PlayMode.xml`.
- Existing tests remain in the run; the added tests cover startup funding, supplier debit, delayed delivery, box identity/open/transfer/recycle, wrong SKU, repeated pickup/stock/payment, exact change, no idle income, physical NPC entry/wait/exit and campaign restore.
- Save tests reject missing financial fields, duplicate box IDs and Level 6. Capital receipts/rent debits do not create revenue or completed sales.
- A first NPC integration failure exposed an invalid checkout approach too close to the right shelf. The actual approach point was moved into the clear aisle and the NavMesh rebaked; the integration test subsequently passed.

## Windows proof run

`Docs/Campaign/Runtime-1080p/runtime-result.txt` records the actual run. It ordered real shipments, carried/opened a physical box, shelved two units, waited for a street NPC, confirmed one 200,000 VNĐ checkout and round-tripped an isolated schema-2 save. Money before checkout was 54,425,000 and after checkout 54,625,000; one mouse remained on the shelf. The harness does not save to the player's filename.

Images in that directory show the menu, loan/rent agreement, startup shop, supplier, receiving boxes, carrying/stocking and cashier stages. Further resolution runs, if completed, have their own `runtime-result.txt`; do not infer a PASS just because a directory exists.

Final proof runs completed at both 1920×1080 and 1280×720 with the same successful transaction/save invariants and zero managed errors collected by the harness. For this isolated developer run only, delivery is accelerated to 0.5s and customer interval to 5s in memory; the saved balance asset remains 20s/12s. It is not a normal-balance playthrough or player achievement history.

Images are offscreen camera/Canvas renders from the real player. They do not prove physical mouse/keyboard clicks or capture IMGUI. No FPS result is certified: hidden windows can skip rendering. The 185 warnings observed in a full shader build came from installed AI/Sentis package shaders; consult `Docs/Campaign/build-result.txt` for the latest build's actual count. Unity networking/telemetry TLS messages may appear separately from the harness's managed exception counter.

`git diff --check` reports whitespace in Unity-generated YAML empty fields and pre-existing extra EOF blank lines; this text-style check is not recorded as PASS. Generated serialized assets were not mass-reformatted just to suppress it.

## Not tested / not implemented

- Manual acceptance of all UI/control combinations, keyboard remapping, held-box edge cases, accessibility and prolonged sessions.
- Full load migration from legacy showroom progress into a campaign. Legacy save is preserved instead.
- Used-device/customer-device repair/employee/progression/ending flows: not implemented, no PASS claimed. Purchased-furniture Build Mode and maintenance have separate implementation and test evidence in [Furniture Shop verification](Docs/FurnitureShop/Verification.md).
- All ten victory conditions, bankruptcy, ending cinematics, final release build and real-window 60 FPS at 1080p: not implemented or not verified.

See [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md) for precise continuation work. This report does not certify the full-game request as complete.
# Furniture Shop verification — 2026-12-01

Latest complete suites: **40/40 Edit Mode** and **27/27 Play Mode** passed. Windows x64 Development build succeeded, DirectX 11 only, 0 build errors / 185 warnings. Automated exe runs completed with 0 harness errors at 1920×1080 and 1280×720, including physical delivery transport, placement, persistent ownership and one-time 60% resale. Actual screenshots, XML, limitations and full evidence: [Furniture Shop verification](Docs/FurnitureShop/Verification.md). Sustained FPS and hardware-input acceptance are unverified.
