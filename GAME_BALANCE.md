# Balance configuration — Phase 1 checkpoint

Runtime source: `Assets/Settings/BusinessBalance.asset` (`BusinessBalance` ScriptableObject).

| Parameter | Default |
|---|---:|
| Savings | 10,000,000 VNĐ |
| Startup loan / initial debt | 50,000,000 VNĐ |
| First-month rent charged on acceptance | 5,000,000 VNĐ |
| Cash after acceptance | 55,000,000 VNĐ |
| Shipping per order | 50,000 VNĐ |
| Delivery time | 20 scaled game seconds |
| Operating charge at end of day | 100,000 VNĐ |
| Customer interval | 12 seconds; maximum three active customers |
| Cashier patience | 90 scaled seconds |
| Shelf capacity | 8 units per basic SKU |
| Receiving pad | Nine box slots, 0.65m spacing |
| Cart quantity | 1–50 per product per order |
| Clock | One game minute per scaled second, beginning 08:00 |

| Product | Wholesale | Default selling price |
|---|---:|---:|
| Mouse | 140,000 | 200,000 |
| Keyboard | 245,000 | 350,000 |
| SSD | 560,000 | 800,000 |

The configuration also lists future products/unlock levels; those entries do not mean their ordering, display areas or upgrades are implemented. Supplier UI deliberately exposes only the three Phase 1 SKUs.

Loan/capital credits do not count as sales. Supplier product costs are cash spent on assets and become COGS when those units sell; shipping and first-month rent are expenses. Debt principal is not a sale. Net profit is recorded revenue minus COGS minus expenses. Wholesale costs are fixed configuration in this checkpoint; varying lot prices/FIFO costing are not implemented.

A proof order of two mice and one keyboard costs 575,000 VNĐ including shipping: 55,000,000 → 54,425,000 cash. One mouse sale adds 200,000: 54,625,000 cash, 200,000 revenue and 140,000 COGS. One mouse remains on the shelf and the keyboard remains boxed.

Still unimplemented: recurring monthly rent, interest, amortization/debt payments, wages, upgrade/property prices, arrears/grace recovery and complete weekly/monthly reports. The full-game thresholds remain in the supplied specification and must be moved into tested configuration during later phases; the current class does not implement a final victory check.
# Furniture Shop balance

`BusinessBalance : GameBalanceConfig` preserves the single asset `Assets/Settings/BusinessBalance.asset`. Per-definition fields: ID, name, purpose, floor footprint/height, purchase price, unlock level, prefab, icon and comfort. Global defaults: resale 60% original purchase price; delivery 30,000 VNĐ and 20 game seconds; maintenance 20,000 VNĐ / 8 game seconds; placed tool cart halves maintenance costs/time; maximum comfort 5, maximum rewarded copies per definition 2; patience uplift capped at 8%. Shelves/cabinets add 2 capacity each, capped at +8.

Furniture purchase value is an asset cash outflow rather than product cost-of-goods. Delivery and maintenance are expenses. Resale adds wallet cash without recording product revenue; disposal loss is original cost minus resale. Existing records retain original price/resale across balance edits. No additional wallet exists.
