# Premium Technology Store, khu phố và Mini Map

30/11/2026 — Unity 6000.3.29f1 / DirectX 11.

Project: `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`.
Scene được chỉnh và lưu trực tiếp: **`Assets/Scenes/TechStore.unity`**.
Nhánh: `feature/visual-upgrade-preview-20261130`.

## Thay đổi thực tế

Công cụ mới `TechStorePremiumDistrict.Run` mở scene chính hiện tại và nâng cấp tăng dần; không lấy lại scene preview hoặc dựng lại các dịch vụ/gameplay. Đã thực thi bằng Unity DX11, lưu scene, vật liệu, NavMesh và ảnh. Build Profile vẫn sử dụng scene chính này.

### Biển hiệu

- Kiểm kê TextMesh, TMP 3D và World Space Canvas; giữ UI Canvas của gameplay.
- Loại toàn bộ TextMesh trang trí cũ: khẩu hiệu trên sàn, chữ trên mỗi bàn/màn hình, nhãn carton và các dòng quảng cáo lặp.
- Cửa hàng chỉ còn hai biển TECH STORE cho mặt trong/mặt ngoài và năm chỉ dẫn: CHECKOUT, PC LAB, STOCKROOM, PERIPHERALS, COMPONENTS. Các biển đều có tấm nền gắn quầy hoặc tường; không còn biển treo giữa lối đi.
- Tổng cộng 16 biển TMP 3D trên toàn map, tính cả biển mặt tiền tám công trình lân cận và STOP.
- Dùng thống nhất Liberation Sans SDF có sẵn trong project, kích thước tự giới hạn trong tấm biển, không emissive; vật liệu chữ bật back-face culling để tránh đọc ngược từ mặt sau.
- Audit trước/sau nằm trong `PremiumDistrict/sign-audit-before.txt` và `sign-audit-after.txt`.

### Nội thất và ánh sáng premium

- Sàn đá/gạch xám sáng, tường và trần trắng xám, mặt bàn/quầy sáng; giữ navy trên các tấm tiêu âm, khung kim loại, PC và biển hiệu.
- LED trắng trung tính và cyan nhẹ thay cho các mảng tím/xanh phát sáng mạnh. Bỏ các đường ron cũ gây lặp trên sàn.
- Sáu spotlight chiếu riêng các bàn trưng bày; tăng sáng kho; chỉnh ánh sáng môi trường và nắng ban ngày từ mặt tiền.
- Volume riêng: ACES, Bloom 0.06 với threshold 1.4. Reflection Probe box projection 128 px làm mới một lần khi khởi động, không render lại mỗi frame.

### Khu phố và khám phá

- Map ngoài trời khoảng **120 × 100 m**, nền collider liên tục, hàng rào biên và công trình bao quanh.
- Đường nhựa hai chiều, vạch tim đường đứt, vạch mép đường, vạch sang đường; vỉa hè hai phía.
- Bãi đỗ xe cạnh cửa hàng, xe stylized có cabin kính, bánh/rim, gương, đèn và bumper; xe ven đường quay dọc theo đường.
- Cây xanh, bồn cây, ghế công cộng, thùng rác, cột đèn, biển giao thông và sân cỏ.
- Sáu mặt tiền thương mại đối diện: cafe, cửa hàng tiện lợi, workspace, home/living, studio, hiệu sách; thêm khu nhà ở và design house hai bên.
- Công trình 2–4 tầng có cửa vào, tay nắm, khung kính, cửa sổ, bệ cửa, cornice từng tầng, mái/parapet và cửa sổ bên hông; không xây nội thất không phục vụ gameplay.
- Cửa kính cửa hàng tự mở theo khoảng cách Player; bỏ hàng kính cũ chắn sân. Collider có ở nền, vỉa hè, xe, thân cây, ghế, công trình và ranh giới.
- Bake mới `Assets/Scenes/TechStoreDistrictNavigation.asset`, gồm lối ra cửa kính và các vùng ngoài phố. Lá cửa động được loại khỏi bake để cửa tự mở không cắt đường đi.

### Mini Map

- Bản đồ vector 2D hướng Bắc cố định, ở góc trên phải trong panel vuông bo góc. Không dùng thêm camera mỗi frame và không bị mái che mất nội thất.
- Hiển thị footprint cửa hàng, kho, đường, vỉa hè, bãi xe và các tòa nhà. Các dữ liệu map được serialize từ vị trí/kích thước môi trường khi dựng khu phố.
- Player là mũi tên trắng cập nhật vị trí và hướng nhìn theo transform thật.
- Marker: T = Tech Store, E = cửa vào, W = kho, $ = quầy, P = PC Lab; màu và vị trí riêng. Bản đồ lớn có nhãn ký hiệu và chú giải.
- **M** mở/đóng bản đồ lớn. Map tự ẩn trong Main Menu hoặc khi lắp ráp đang pause; không đổi cơ chế di chuyển, time scale hoặc dịch vụ game.
- Tắt nhãn branding góc trên phải cũ để dành vị trí cho mini map. HUD tiền/tồn kho vẫn ở góc trên trái.

## Bảo vệ gameplay và backup

Backup đầy đủ trước phiên sửa: `Backups/PremiumDistrict-20261130-201007/`, gồm Assets, ProjectSettings và Git status. Các scene đang dirty của Editor được công cụ handoff sao chép trước khi Editor đóng. Mỗi lần chạy migration còn lưu scene trước sửa trong `Backups/PremiumSceneSnapshots/`.

Giữ nguyên GameManager, ProductInteraction, CustomerAI, inventory, sales, assembly, save/load và dữ liệu sản phẩm. Không tạo thêm bản sao dịch vụ. Chỉ cache tham chiếu Player/collider của cửa tự động để tránh tìm toàn scene mỗi frame; giữ hành vi mở/đóng cũ. Controller FPS hiện có không được thay luật di chuyển.

Không push, merge, xóa backup hoặc chạy Create Demo Store. Không chỉnh Assets của project cha.

## Kiểm thử và bằng chứng

- **32/32 Edit Mode** và **16/16 Play Mode** đạt trên DX11. Build Windows và kết quả cuối được lưu trong `PremiumDistrict/Validation/` và `PremiumDistrict/build-result.txt`.
- Build Windows x64 cuối: **Succeeded, 0 errors, 0 warnings**. Exe ở cả **1280×720** và **1920×1080** kết thúc mã 0, **0 lỗi/exception runtime**. Các ảnh map và đường phố cuối đã được mở kiểm tra trực tiếp.
- Audit cuối: **0 Missing Script, 0 Missing Material/Shader**, **0 nhóm GUID trùng** trong 204 metadata thuộc Assets.
- Hai test mới kiểm tra đường NavMesh từ trong cửa hàng tới vỉa hè/đường/bãi xe; tọa độ/hướng Player trên map và toggle map; CharacterController thực sự đi qua cửa kính ra đường, không rơi khỏi nền và không vượt ranh giới.
- Khi kiểm tra ảnh, đã chỉnh bản đồ lớn sang bên phải để tránh HUD và sửa trạng thái active của các nhãn marker. Test mở/đóng map kiểm tra cả nhãn W xuất hiện/ẩn đúng theo chế độ.
- Lượt đầu phát hiện cây nằm đúng trục cửa/vạch sang đường: đã dời cây ra khỏi trục và giữ XML lỗi ban đầu để đối chiếu. Lượt kiểm tra di chuyển tự động tiếp theo cần chuyển sang nhịp FixedUpdate để các displacement không nhỏ hơn minimum move distance trong cửa sổ Editor ẩn chạy rất nhanh; không nới giới hạn vị trí, thời gian hoặc ranh giới của test.
- Những bài regression NPC tránh vật cản/mua/thanh toán/thoát, sản phẩm trên kệ, service lifecycle và assembly vẫn được chạy cùng bộ test.
- Ảnh môi trường thực tế từ Unity: [nội thất](PremiumDistrict/Interior.png), [đường phố](PremiumDistrict/Street.png), [mặt tiền](PremiumDistrict/Storefront.png), [toàn khu](PremiumDistrict/District.png).
- Exe được kiểm chứng ở 720p/1080p bằng camera/Canvas runtime, gồm mini map, bản đồ lớn và đi ra đường; xem các thư mục `PremiumDistrict/Runtime-720p/`, `Runtime-1080p/` và `runtime-result.txt` thực sự sinh ra.
- Ảnh runtime là render offscreen từ game đang chạy. Camera render không thu được IMGUI inventory/reticle, nên các ảnh đó không được dùng để chứng nhận layout của các giao diện IMGUI.
- **Không tuyên bố FPS đạt**: cửa sổ ẩn có thể bỏ qua các frame render bình thường. Cần profile trong cửa sổ hiển thị trên phần cứng mục tiêu.

## File mới/chỉnh trong phiên này

| File/nhóm | Nội dung |
|---|---|
| `Assets/Editor/TechStorePremiumDistrict.cs` + `.meta` | Migration tăng dần, audit biển, môi trường premium, khu phố, bake và ảnh |
| `Assets/Scripts/UI/TechStoreMiniMap.cs` + `.meta` | Map vector, vị trí/hướng Player, marker, toggle M và panel bo góc |
| `Assets/Scripts/Gameplay/TechStoreSlidingDoors.cs` | Cache Player và collider, giữ hành vi cửa |
| `Assets/Scripts/Core/TechStoreRuntimeEvidence.cs` | Ảnh bản đồ lớn và kiểm chứng di chuyển ra phố |
| `Assets/Tests/PlayMode/PremiumDistrictTests.cs` + `.meta` | Hai regression test map/khu phố/cửa/ranh giới |
| `Assets/Scenes/TechStore.unity` | Scene chính đã nâng cấp và lưu |
| `Assets/Scenes/TechStoreDistrictNavigation.asset` + `.meta` | Bake NavMesh toàn khu phố |
| `Assets/TechStoreVisuals/Premium/*` | 16 vật liệu URP Lit, vật liệu biển TMP một mặt, skybox ban ngày và Volume |
| `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset`, `LiberationSans SDF - Fallback.asset` | TMP tự serialize/cập nhật tài nguyên font khi tạo chữ; đã ghi trong audit so với backup |
| `Docs/Premium-District-Report.md`, `Docs/PremiumDistrict/*` | Báo cáo, ảnh, XML, audit và kết quả runtime/build |
| `Builds/Windows/*` | Build Windows x64 cập nhật |

Danh sách chính xác được ghi trong `PremiumDistrict/Validation/git-status.txt` và đối chiếu Assets với backup tại `changed-assets-since-backup.txt`; manifest Git bao gồm các thay đổi còn chưa commit từ các phiên trước.

## Mở bản mới

1. Chạy `Open-TechStore-DX11.cmd` trong thư mục project, hoặc mở đúng project bằng Unity 6000.3.29f1 và dùng DX11.
2. Mở **`Assets/Scenes/TechStore.unity`**, Play → New Game.
3. WASD/chuột/Space/C/E/I/Esc giữ như trước; đi qua cửa kính để ra phố. **M** mở/đóng bản đồ lớn.
4. Chạy build tại `Builds/Windows/TechStoreSimulator.exe` cùng toàn bộ file/thư mục đi kèm.
5. Nếu cần dựng lại phần nâng cấp này, dùng `Tools → Tech Store → Visual Upgrade → Premium Store and Walkable District`. Không dùng generator MAIN/preview cũ vì chúng mô tả bố cục của phiên trước.

Giới hạn: xe và công trình ngoại thất là stylized tự dựng; không có giao thông chuyển động hoặc nội thất cho các cửa hàng hàng xóm. Còn cần nghiệm thu thủ công toàn bộ tương tác bàn phím/chuột và hiệu năng dài hạn.

![Nội thất premium](PremiumDistrict/Interior.png)
![Khu phố](PremiumDistrict/Street.png)
