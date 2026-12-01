> Phiên nâng cấp mới đã bổ sung thiết kế premium, khu phố và mini map trực tiếp vào scene này. Xem [báo cáo hiện tại](Premium-District-Report.md); nội dung bên dưới là lịch sử của phiên mở rộng cửa hàng trước đó.

# Tech Store Simulator — nâng cấp scene gameplay chính

Ngày: 30/11/2026. Project: `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`. Nhánh: `feature/visual-upgrade-preview-20261130`.

## Nguyên nhân bản trước không xuất hiện trong game

Kiểm tra tiến trình Editor xác nhận Unity 6000.3.29f1 đang mở đúng project trên. Tuy nhiên, lần nâng cấp trước chỉ thay `TechStore_VisualPreview.unity`; `TechStore.unity` không đổi và vẫn là scene duy nhất trong Build Settings. `GameManager.showPrototypeHUD` của scene chính vẫn bật nên màn hình tiếp tục hiển thị PROTOTYPE. Git diff trước phiên sửa chỉ có những thay đổi nhỏ trong script UI/NPC, còn preview và các asset hình ảnh là untracked.

Lần này **đã thực thi Editor Script và lưu trực tiếp `Assets/Scenes/TechStore.unity`**, giữ `.meta` và GUID scene chính. Không còn yêu cầu người dùng tự chạy công cụ tạo map.

## Bảo vệ và DirectX 11

- Backup đầy đủ trước sửa: `Backups/MainUpgrade-20261130-174423/Assets` và `ProjectSettings`, kèm Git status.
- Editor ban đầu dùng Direct3D12. Công cụ handoff lưu bản sao scene đang dirty vào `Backups/OpenScenes-20261130-174515/` trước khi đóng Editor an toàn; không kill process, không mất bản sao scene chưa lưu.
- Các lượt dựng map, test và build dùng `-force-d3d11`. Graphics APIs của Windows x64 được cấu hình chỉ có Direct3D11.
- Không chạy Create Demo Store, không merge, không push, không xóa backup. Project cha không bị sửa Assets.

## Thay đổi map đã lưu

- Sàn trong nhà từ **12 × 12 m = 144 m²** thành **24 × 28 m = 672 m²**, bằng **4,67 lần** diện tích cũ; thêm sân nhỏ có sàn và kính an toàn phía ngoài cửa.
- Trần đủ diện tích, tường cao 5 m, hệ đèn trần, cove LED, sàn có đường ron, mặt tiền kính trong suốt và cửa kính trượt theo khoảng cách Player.
- Kho riêng sau vách ngăn, lối vào giữa rộng 3 m, sáu kệ kho có tầng, carton linh kiện và nhãn đóng gói.
- Sáu bàn trải nghiệm gaming/creator dọc hai bên: chân thép, viền LED, màn hình ultrawide có đồ họa, bàn phím riêng từng phím, chuột/con lăn, mousepad và PC RGB prefab.
- Hai kệ phụ kiện lớn ở phía sau showroom, nhiều tầng có LED và hộp sản phẩm; thêm các tấm tiêu âm sau dãy bàn.
- Quầy thanh toán, khu lắp ráp và ba sản phẩm gameplay gốc tiếp tục hoạt động; giữ vị trí collider/đích thanh toán cũ, thêm chi tiết trang trí.
- NPC stylized và hoạt ảnh procedural từ preview được đưa vào scene chính.
- Ambient trong nhà, Bloom/ACES, vật liệu kính/kim loại và đèn điểm được tích hợp; shader LED được biên dịch đồng bộ trước chụp ảnh để loại ảnh hồng do biến thể shader chưa sẵn sàng.

NavMesh mới được bake từ collider thực tế và lưu tại `Assets/Scenes/TechStoreExpandedNavigation.asset`. Bản bake cũ vẫn được giữ. Vật cản mới dùng vùng Not Walkable; vật trang trí không có collider. Các cửa trượt không bị static batching để hình ảnh tiếp tục di chuyển đúng lúc chơi.

## Giao diện và gameplay

- Main Menu chuyển sang Canvas/TextMeshPro với Canvas Scaler, bảng navy/cyan và các nút New/Continue/Resume/Save/Load/Inventory/Assembly/Exit.
- Canvas gọi trực tiếp các phương thức của `MainMenuUI` hiện có. Không tạo dịch vụ save, dữ liệu tồn kho hoặc GameManager thứ hai.
- HUD Canvas/TMP đọc tiền, số mua, doanh thu, giao dịch, tồn kho và trạng thái từ dịch vụ cũ. `showPrototypeHUD=false` đã được serialize trong scene chính.
- Inventory và thông báo E giữ UI cũ có theme. Giao diện lắp ráp giữ controller/callback và được đổi màu/scaler. Đây chưa phải chuyển toàn bộ UI sang TMP.
- Không sửa luật giá/tồn kho/giao dịch hoặc format save. Giữ ProductInteraction, các ID và dữ liệu sản phẩm gốc. Những PC/màn hình bổ sung là đồ trưng bày, không tự đăng ký ID bán hàng mới.
- WASD, chuột, Space, C, E, I và Esc vẫn đi qua các controller cũ.

## Scene chính và bản build

- Scene chính: **`Assets/Scenes/TechStore.unity`**.
- Build Profile: **`Assets/Settings/Build Profiles/TechStore-Windows-DX11.asset`**, Windows x64 Player, đã kích hoạt, override scene list chỉ chứa TechStore chính. Shared Build Settings cũng trỏ vào scene này.
- Build: **`Builds/Windows/TechStoreSimulator.exe`**. Phải giữ cả thư mục build, bao gồm `_Data`, `UnityPlayer.dll` và các thư viện đi kèm; không chỉ sao chép một file exe.
- Chi tiết kết quả build cuối: [build-result.txt](MainUpgrade/build-result.txt).

## Kiểm thử thực tế và bằng chứng

- **32/32 Edit Mode Tests đạt** trên Unity 6000.3.29f1 / DX11.
- **14/14 Play Mode Tests đạt**: regression cũ, preview cũ và kiểm tra map chính mới. Bài test mới xác nhận diện tích ít nhất 4 lần, tồn tại Canvas menu/HUD/cửa kính/kho, tắt prototype HUD, chỉ có một GameManager và đường NavMesh hoàn chỉnh tới các khu mới.
- Test navigation cũ được sửa chiều rộng barrier theo sàn thực tế; không bỏ hoặc nới điều kiện kiểm tra disconnected path.
- Test NPC kiểm tra penetration với vật cản, hành trình mua/checkout/exit và đúng một giao dịch. Test product kiểm tra bounds trên kệ.
- Kiểm tra scene đã nạp: **0 Missing Script, 0 Missing Material/Shader**.
- XML, audit GUID, danh sách file thay đổi, SHA và thông tin project/graphics được lưu trong `Docs/MainUpgrade/Validation/`.
- Ảnh môi trường thực tế từ Unity: [showroom](MainUpgrade/Showroom.png), [kho](MainUpgrade/Warehouse.png), [mặt tiền](MainUpgrade/Entrance.png).
- Đã chạy exe Windows thật, với tùy chọn riêng `-techstore-evidence`, ở 1280×720 và 1920×1080 trên NVIDIA RTX 3050 Laptop / Direct3D11. Chế độ này gọi các thao tác UI cũ và ghi lỗi runtime; nó không chạy trong lần mở game bình thường và không ghi đè save của người dùng.
- Chạy cửa sổ ẩn khiến ScreenCapture cho ảnh đen và vòng Update chạy không render bình thường. Kết quả ảnh/FPS đó **không hợp lệ**, được giữ riêng trong `Backups/HiddenWindowEvidence-*`. Đã sửa công cụ, build và chạy lại: ảnh cuối render rõ ràng từ camera game đang chạy, tạm chuyển Canvas sang Screen Space Camera rồi phục hồi để chụp menu/gameplay/assembly. Đây là render offscreen trong runtime, không phải ảnh desktop.
- Render camera không thu IMGUI: ảnh có tên Inventory chỉ chứng minh camera/HUD tại thời điểm đã gọi Toggle Inventory, **không chứng minh layout Inventory hoặc reticle/E**. Những mục này cần xem cửa sổ game thật.
- Kết quả runtime cuối và ảnh nằm trong `MainUpgrade/Runtime-720p/` và `MainUpgrade/Runtime-1080p/`, mỗi lượt có `runtime-result.txt`. **Chưa xác nhận FPS** vì cửa sổ ẩn có thể bỏ qua render; không dùng số vòng Update làm FPS để tuyên bố hiệu năng đạt.

## File thay đổi của lần sửa scene chính

| File/nhóm | Nội dung |
|---|---|
| `Assets/Scenes/TechStore.unity` | Map gameplay mở rộng và toàn bộ hình ảnh/UI tích hợp |
| `Assets/Scenes/TechStoreExpandedNavigation.asset` + `.meta` | Bake NavMesh mới |
| `Assets/Editor/TechStoreMainUpgrade.cs` + `.meta` | Dựng main map, bake, profile, validation, ảnh, build Windows và mở scene chính |
| `Assets/Editor/TechStoreUpgradeHandoff.cs` + `.meta` | Lưu bản sao scene dirty và restart một lần theo request file ngoài Assets |
| `Assets/Scripts/Gameplay/TechStoreSlidingDoors.cs` + `.meta` | Cửa kính tự động |
| `Assets/Scripts/UI/TechStoreMainMenuCanvas.cs` + `.meta` | Menu Canvas/TMP dùng MainMenuUI cũ |
| `Assets/Scripts/UI/MainMenuUI.cs` | Public entry points cho menu Canvas; giữ các dịch vụ và logic cũ |
| `Assets/Scripts/Core/TechStoreRuntimeEvidence.cs` + `.meta` | Chế độ kiểm chứng build có cờ opt-in riêng |
| `Assets/Tests/PlayMode/MainStoreUpgradeTests.cs` + `.meta` | Regression diện tích/UI/NavMesh vùng mới |
| `Assets/Tests/PlayMode/StoreNavigationTests.cs` | Barrier test theo chiều rộng sàn |
| `Assets/TechStoreVisuals/Materials/ArchitecturalGlass.mat`, `Desk_WarmGraphite.mat`, `Warehouse_Packaging.mat` và `.meta` | Ba vật liệu mới |
| `Assets/Settings/Build Profiles/TechStore-Windows-DX11.asset` và metadata | Profile Windows x64 đang dùng |
| `ProjectSettings/ProjectSettings.asset` | Windows DX11 API selection; các mục Unity tự serialize |
| `Assets/Settings/DefaultVolumeProfile.asset`, `PC_RPAsset.asset`, `UniversalRenderPipelineGlobalSettings.asset` | Unity/URP tự cập nhật serialized asset khi import/build; được liệt kê trong diff |
| `ProjectSettings/UnityConnectSettings.asset` và các setting hiện có khác | Unity có thể tự cập nhật khi import/build; xem manifest cuối |
| `Docs/Main-Upgrade-Report.md`, `Docs/MainUpgrade/*` | Báo cáo, ảnh, XML và audit |
| `Open-TechStore-DX11.cmd` | Mở đúng project và scene chính bằng Editor DX11 |
| `Builds/Windows/*` | Artifact Windows x64 thực tế |

Các file theme/NPC/preview và 11 vật liệu từ phiên trước được tái sử dụng. Danh sách chính xác cả untracked và modified nằm trong `MainUpgrade/Validation/git-status.txt`; đối chiếu Assets trước/sau trong `changed-assets-since-backup.txt`. Không coi những thay đổi đã có sẵn của phiên trước là toàn bộ công việc mới.

## Mở game đúng bản mới

1. Chạy `Open-TechStore-DX11.cmd` ở thư mục project để mở đúng project/scene bằng DX11; hoặc Unity Hub chọn project đúng thư mục ở đầu báo cáo, Editor **6000.3.29f1**.
2. Mở `Assets/Scenes/TechStore.unity`. Hierarchy phải có `__TS_MainStore_24x28__`, `Automatic glass entrance`, `Stockroom partition left` và các dãy bàn gaming.
3. Play → New Game. Menu phải là Canvas navy/cyan; không còn bảng PROTOTYPE. Player xuất phát gần mặt tiền, nhìn vào showroom rộng.
4. File → Build Profiles: chọn **Tech Store Windows x64 DX11**; scene list phải là TechStore chính.
5. Có thể chạy build Windows trực tiếp. Nếu mở Editor bằng shortcut/command, giữ cờ `-force-d3d11` để Editor cũng dùng DX11; cấu hình graphics API của Player không tự thay API Editor đã chạy.

## Giới hạn nghiệm thu

- Đây vẫn là nghệ thuật stylized tự dựng từ mesh/primitive, không phải asset nội thất thương mại; không tải asset thiếu giấy phép.
- Các bộ PC/màn hình thêm vào là đồ trưng bày; danh mục mua bán gốc được giữ nguyên để tương thích gameplay/save.
- FPS chưa được đo trong cửa sổ hiển thị bình thường, chưa kiểm thử tải dài. Shader package AI/Sentis hiện có sinh 185 cảnh báo ở lượt build đầy đủ đầu tiên; lượt build cuối dùng cache có 0 cảnh báo, 0 lỗi. Xem kết quả build cuối trong build-result.
- Các thao tác bằng callback tự động và regression tests không thay thế nghiệm thu thủ công tất cả tổ hợp WASD/chuột/jump/crouch, mua hàng, save/load và lắp ráp.
- Không merge/push. Backup còn nguyên; không phục hồi backup cũ đè lên main map mới khi mở project.

![Map chính mới](MainUpgrade/Showroom.png)
