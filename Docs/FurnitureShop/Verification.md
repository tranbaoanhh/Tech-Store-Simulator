# Furniture Shop verification

Date: 2026-12-01 (UTC+7). Project `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`, branch `feature/full-game-development-20261130`, Unity **6000.3.29f1**, URP, **Direct3D11**.

## Executed, not just generated

`TechStoreFurnitureInstaller.Install` was run in Unity. It generated twelve detailed primitive-based floor-standing prefabs, their rendered Sprite catalog images and foliage material, updated the existing balance asset, attached FurnitureShop and saved **Assets/Scenes/TechStore.unity**. `TechStoreFurnitureInstaller.Build` finalized the main scene, added the opt-in development evidence harness, validated assets and built Windows x64. Existing scenes/gameplay/district were preserved. No Create Demo Store, push or merge was run.

Original snapshot: `Backups/FurnitureShop-20261130-233754/`; additional original-scene snapshot: `Backups/FurnitureSceneSnapshots/`. Backups were not deleted.

## Automated test evidence

- [Edit Mode XML](editmode-all.xml): **40/40 passed**, complete editor suite; prefab/metadata/icon/collider checks, malformed ownership, one-time sale tombstones, strict save parsing and old-save migration are included alongside existing service tests. A real schema-2 JSON with all furniture fields absent was loaded, resaved as schema 3 and loaded successfully.
- [Play Mode XML](playmode-all.xml): **27/27 passed**, complete regression suite, including original movement/navigation, lifecycle, menus, TV gameplay and campaign tests plus Furniture Shop integration.
- [Final furniture subset XML](playmode-furniture-final.xml): 8/8 passed after the package drop-ray correction. Includes insufficient funds/level lock, delivery, physical proximity, indoor unpacking, ownership restrictions, placement/door checks, free arrangement, storage, original-cost resale and double-refund rejection, save/restore with duplicate-ID rejection, device wear/maintenance, decor removal, actual customer navigation to a purchased checkout, tool maintenance discount and persistence of repair in progress.

The initial full run exposed test Scene cleanup leaking GameManager into the following singleton test; teardown now unloads the shop Scene. A subsequent preview optimization exposed Unity's restriction on constructing MaterialPropertyBlock in a MonoBehaviour field initializer; construction was moved to Awake and the suite rerun. Neither failed run is reported as passing. The Q-drop aiming guard was also corrected and directly covered by the added carried-package test.

## Main scene and assets

[Scene scan](scene-validation.txt): **0 Missing Scripts, 0 Missing Materials/Shaders**. [Asset scan](validation.txt): **0 duplicate GUID groups**, main scene enabled in build. Existing Windows DX11 Build Profile still points at `Assets/Scenes/TechStore.unity`.

## Windows x64

[Build result](build-result.txt): **Succeeded, 0 errors, 185 warnings**, 206,346,457 bytes, Development player, Direct3D11 only. The warning count is retained, not described as a warning-free build. Existing editor code also reports obsolete TMP API usage; this increment does not claim to fix all package/legacy warnings. Editor licensing entitlement messages occurred during checks; Unity ran and Test Runner exited successfully.

Build path: `Builds/Windows/TechStoreSimulator.exe`. Launch normally for the actual menu/campaign. Evidence automation runs only when explicitly passed `-furniture-evidence <folder>` in an Editor/Development build and does not touch the player's normal save file.

- [1920×1080 result](Runtime-1080p/result.txt): Unity 6000.3.29f1, Direct3D11, main gameplay Scene, **0 harness errors**.
- [1280×720 result](Runtime-720p/result.txt): same, **0 harness errors**.

Both exe runs purchased a table through the real wallet, rejected a locked premium item, waited for delivery, physically walked the CharacterController to receiving and back through the automatic entrance, unpacked indoors, previewed/placed owned furniture, saved/loaded it through SaveGameService, reclaimed it, sold at 270,000 VNĐ (60% of 450,000) and rejected a second refund. No real product sale was fabricated by the furniture purchase/refund. Saved proof files are local to each evidence folder.

## Screenshots inspected

The screenshots were rendered by the actual Windows player camera/UI, not mockups. Both catalog views fit their respective resolutions; an actual purchased table is present in the saved gameplay proof.

| Step | 1080p | 720p |
|---|---|---|
| Catalog, images, wallet and prices | [Image](Runtime-1080p/01-Furniture-Shop.png) | [Image](Runtime-720p/01-Furniture-Shop.png) |
| Receiving package | [Image](Runtime-1080p/02-Delivered-Package.png) | [Image](Runtime-720p/02-Delivered-Package.png) |
| Carrying indoors | [Image](Runtime-1080p/03-Carried-Package.png) | [Image](Runtime-720p/03-Carried-Package.png) |
| Build preview | [Image](Runtime-1080p/04-Build-Preview.png) | [Image](Runtime-720p/04-Build-Preview.png) |
| Installed table | [Image](Runtime-1080p/05-Placed-Furniture.png) | [Image](Runtime-720p/05-Placed-Furniture.png) |
| Owned furniture UI | [Image](Runtime-1080p/06-Owned-Furniture.png) | [Image](Runtime-720p/06-Owned-Furniture.png) |

## Practical limits

Public gameplay/UI callbacks were automated; physical mouse clicks and key presses in a visible foreground window were not manually tested. Screenshots used the existing camera-render capture helper; full foreground-window acceptance and sustained FPS on the user's target computer remain unverified. No FPS PASS is claimed. The 185 build warnings are not hidden.

Purchased furniture currently belongs in the owned startup shop, with a conservative clearance graph and dynamic NavMesh carving. Not every possible arrangement or every customer queue permutation was exhaustively tested. Existing product display shelves remain fixed; reserve furniture increases capacity without relocating or copying their products. Full expansion progression, staff, customer-device repair jobs and campaign ending remain unfinished.

See [usage, architecture and controls](README.md) and [changed file inventory](Changed-Files.txt).
