# Furniture Shop

Project: `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`.
Branch: `feature/full-game-development-20261130`.
Main scene: `Assets/Scenes/TechStore.unity`.

## Playing

Start or continue the startup campaign. At the management computer press E → Furniture Shop. Choose a catalog item and click Buy: the existing GameManager wallet pays the price plus delivery. Level-locked items and insufficient funds are rejected. The loading area has nine shared slots for supplier and furniture shipments.

After delivery (20 game seconds), walk to receiving, E to pick up the furniture package, carry it through the automatic shop entrance, F to unpack inside your shop. The unpacked item enters owned storage. Q drops a carried package on a clear ground surface. Supplier and furniture packages cannot be carried together.

Close the store and wait for customers to leave. B opens owned furniture. Install/Move enters Build Mode: look down at the floor, R rotates 90°, left click places, right click/Esc cancels. A green/red ghost shows placement validity. WASD/look remain available. Placing and moving cost nothing. The valid area is the currently owned 6×5m startup shop. Collision, entrance clearance and a conservative grid of paths to shelves and cashier are checked. Placed items carve the existing NavMesh; there is no replacement of the original navigation asset.

Owned items can be reclaimed into storage or sold with explicit confirmation. Sale defaults to 60% of the original item price, excluding delivery. Original paid price and resale amount are frozen per purchase; subsequent balance changes do not change existing refunds. Sold IDs remain as tombstones. Switch to the original counter before storing/selling the currently active purchased counter. Moving an item under maintenance is blocked.

## Functional furniture

- Computer: E opens the management interface and online shops; use causes wear.
- Checkout: while the shop is closed, E activates it as the customer destination; while open, E opens checkout for this active counter. Existing scan/payment/stock/revenue logic is retained. Original checkout remains available.
- Repair bench: stand nearby to perform paid, timed maintenance of purchased shop equipment. This is furniture maintenance, not the future customer-device repair campaign.
- Technical tool cart: halves maintenance price and duration while placed. Both remain configurable.
- Shelves/glass cabinets: each placed unit adds two units to existing shelf capacity, capped at eight extra units. Product IDs and ProductService inventory remain unchanged; supplier goods are stocked at the existing labelled product shelves.
- Floor lamp: actual neutral point light without realtime shadows.
- Plants/sculpture: placed-only capped comfort bonus; defaults limit to two copies per definition and five points overall. Reputation is derived from baseline 50 plus current comfort; customer waiting patience gains 1% per point, capped at 8%. Repeated placement does not accumulate bonuses.
- Tables/chairs: physical furniture with collision and free arrangement.

## Data and finance

`Assets/Settings/BusinessBalance.asset` remains the single canonical asset. Its BusinessBalance class inherits GameBalanceConfig: furniture definitions include prefab, rendered Sprite, size, purpose, price and unlock level; resale percentage, shipping, delivery, maintenance and decoration limits are editable there. Existing asset GUID and campaign references are retained.

There is one wallet (GameManager), one ProductService and the existing SaveGameService. Purchases are asset cash outflows, delivery/maintenance are expenses; sale recognizes original cost minus proceeds as disposal expense. Furniture receipts do not inflate product SalesService revenue, product purchase count or inventory. The furniture page displays asset value, total furniture purchase outflow and resale receipts alongside actual cash.

Schema 3 persists IDs, definition IDs, original cost/resale, delivery/owned/storage/placed/sold state, ground position, yaw, condition, maintenance due time and active checkout. Held packages restore at their last ground position, not as cloned objects. Loading rejects duplicate IDs, malformed poses/states and missing schema-3 ownership fields. Versions 1 and 2 remain accepted. Campaign save filename stays `tech-store-campaign-v2.json` for migration in place, using existing atomic temporary write and `.bak`; the schema number inside is 3.

## Scope limits

The prior comprehensive full-game development request is still incomplete. Furniture Shop does not implement levels 2–5 progression, staff, customer-device repairs, full debt/property progression or the campaign ending. Furniture unlock conditions work against saved store level; normal progression beyond level 1 still needs that separate feature. Build Mode currently supports purchased floor-standing furniture in the owned startup store; wall/ceiling attachment and expansion layouts are outside this increment. No external models or unlicensed assets were downloaded.

See `Verification.md` for actual test/build results and screenshots. Full request supplement is in `../FullGame-Request.md`.
