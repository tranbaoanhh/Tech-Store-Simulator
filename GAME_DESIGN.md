# Tech Store Simulator — implemented design and full-game target

The complete target specification is [Docs/FullGame-Request.md](Docs/FullGame-Request.md). Implementation coverage is authoritative in [DEVELOPMENT_STATUS.md](DEVELOPMENT_STATUS.md); planned mechanics below are not claims of completion.

## Playable core

The graduate explicitly accepts a startup loan and rents a 30m² shop. The player buys three basic product types on the management PC, waits for delivery outside, carries/open boxes and stocks matching shelves. Customers walk in from the street only while the store is open. They choose available goods and queue; income requires the player's scan/payment/change confirmation. The player closes the shop, serves remaining customers and ends the day.

The existing GameManager owns cash; ProductService owns shelf stock; SalesService and FinanceService commit completed sales. BusinessCampaign coordinates shipment stages, cashier tickets, costs, debt, clock and tutorial. Catalog wholesale/reference prices are configuration, not another inventory. A box's quantity is decremented exactly when a unit enters shelf stock. Queue reservations do not remove physical stock or record income.

## Controls

WASD move, mouse look, Shift run, Space jump, Ctrl/C crouch, E context interaction, F open held box, Q place box, I/Tab management, M map, Esc close management or pause. E on the management monitor opens supplier; E on checkout opens the cashier panel; E on the front sign toggles store opening. Carry empty boxes to the outdoor recycling bin and use E.

## Current persistence

Version 2 uses the same SaveGameService implementation and stores wallet/products plus a BusinessState. Held boxes reload at their last supported ground position, not as duplicate held/ground objects. Unpaid customer tickets are cancelled on restore; stock was never removed, so goods are not lost. The saved store opening flag and shipping deadlines are retained. End-day rollover converts pending delivery deadlines into remaining seconds for the next day.

The campaign filename is separate from the legacy showroom save to avoid falsely inventing debt, ownership or progression during migration. New Game's confirmation does not itself write a save. Manual/end-day saves replace the campaign save atomically with a `.bak` copy.

## Full target still to implement

Used-device seller NPCs, customer-device repair/diagnosis and resale, shared-stock PC assembly, optional working employees, five paid shop stages, property acquisition, debt schedule, full reputation/quests, all achievements, bankruptcy and ending cinematics remain future work. Purchased-furniture placement and capped decor reputation are implemented in the Furniture Shop increment below. The final target has no Level 6 or endless mode.

Victory must eventually require all ten conditions simultaneously: Level 5; debt zero; property owned; 1b VNĐ cumulative net profit; reputation 95; 500 customers; 50 repaired devices sold; 20 assembled PCs sold; full primary catalog unlocked; 30 consecutive profitable days. None of that completion flow is currently exposed or reported as working.
# Furniture Shop increment

The management computer now links to an online furniture catalog. Buy → delayed delivery → E carry package → F unpack indoors → B choose owned item → Build Mode → arrange/store/sell. R rotates, left click places, right click/Esc cancels. Placement requires a closed, empty store and clear entrance/shelf/cashier paths. Purchased objects use real colliders and NavMesh obstacles.

Computer and checkout devices connect to existing management/payment services; repair benches perform paid, timed maintenance of owned furniture, assisted by technical tools. Shelves extend existing stock capacity with a cap. Decor bonuses are derived from current placed ownership rather than cumulative placement events. This increment does not implement customer-device repair jobs or the remaining campaign progression. Detailed behavior: [Furniture Shop](Docs/FurnitureShop/README.md).
