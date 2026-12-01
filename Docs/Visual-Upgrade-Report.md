> Cập nhật 30/11/2026: báo cáo dưới đây mô tả phiên preview trước. Theo yêu cầu mới, scene chính đã được nâng cấp trực tiếp; xem [báo cáo main map hiện tại](Main-Upgrade-Report.md). Các ghi chú “scene gốc không đổi” bên dưới chỉ còn là lịch sử của phiên preview.

# Tech Store Simulator — Visual Preview

Ngày thực hiện: 30/11/2026. Unity thực thi: **6000.3.29f1**, URP 17.3.0.

## Project và phạm vi

- Project thực tế: `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`.
- Nhánh: `feature/visual-upgrade-preview-20261130`.
- Đường dẫn `D:\Github\Tech-Store-Visual-Test` được yêu cầu không tồn tại trong môi trường này; không di chuyển project hay sửa project cha để tránh ảnh hưởng công việc đang có.
- Project cha ở nhánh `fix/pr15-tv1-tv5-conflicts`; không chỉnh sửa các Assets của project cha.
- Preview đã tồn tại dưới dạng untracked khi bắt đầu. Các vật liệu ban đầu, `TechStoreVisualUpgrade.cs` và `TechStoreNpcVisuals.cs` đã có sẵn; phần thực hiện này nâng cấp tiếp chúng.
- Không chạy Create Demo Store, không merge, không push, không xóa backup. Không đưa preview vào Build Settings phát hành.

## Bản sao an toàn

`Backups/VisualUpgrade-20261130-170654/` chứa toàn bộ Assets, ProjectSettings, trạng thái Git và danh mục Assets trước sửa đổi. Bao gồm scene gốc, preview cũ, prefab, NavMesh và scripts. Các lần dựng lại preview còn tạo bản sao trong `Backups/SceneSnapshots/`.

`TechStore.unity` và `CustomerAI.cs` đã được đối chiếu SHA-256 với backup và không thay đổi. Cấu hình ProjectSettings được trả về đúng nội dung backup sau khi Unity Test Runner kết thúc để giữ trạng thái có sẵn của người dùng.

## Hình ảnh đã thực hiện

- Giữ hệ vật liệu URP Lit navy/graphite, sàn có đường ron, trần và dải LED cyan/tím/trắng của preview có sẵn.
- Đổi hình ảnh hai kệ khối đặc thành khung có chân đỡ, mặt trưng bày và hai tầng dưới; thêm viền sáng và nhãn khu vực. Collider gốc giữ nguyên kích thước/vị trí.
- Quầy thu ngân có màn hình, chân đế, bàn phím và máy thanh toán có màn hình cyan.
- Khu CUSTOM PC LAB có màn hình và PC stylized với mặt tối mô phỏng kính, ba quạt RGB. PC lưu thành prefab có thể tái sử dụng.
- Thêm tên TECH STORE SIMULATOR và hai bảng gaming PLAY BEYOND / BUILD YOUR NEXT.
- Duy trì mesh bàn phím có phím, chuột có con lăn và SSD từ preview có sẵn. Không thay ProductInteraction, ID, giá, tồn kho hoặc collider tương tác.
- NPC có đầu, tóc, mắt, áo, tay, chân và giày; hai tông áo, áo tím dùng vật liệu không phát sáng. Hoạt ảnh tay/chân procedural theo vận tốc NavMeshAgent, dừng khi đứng yên hoặc pause.
- Ambient Trilight, Volume riêng với Bloom nhẹ 0.18 và ACES, bật post-processing trên camera của preview. Các đèn điểm bổ sung không tạo bóng thời gian thực.
- HUD mới bằng Canvas/TextMeshPro, Canvas Scaler tham chiếu 1920×1080: tiền, số đã mua, doanh thu, đơn hoàn tất, tồn kho và trạng thái. Đọc trực tiếp GameManager/Finance/ProductService hiện có.
- Theme navy/cyan áp dụng menu, inventory, thông báo E và giao diện IMGUI hiện có; Canvas lắp ráp được đổi màu và cấu hình Canvas Scaler khi xuất hiện. Không sao chép dịch vụ hoặc đổi callback Save/Load/Continue.

Không sử dụng hoặc tải asset ngoài. Mô hình và poster được tạo bằng primitive/text của Unity.

## File tạo hoặc sửa

| File | Thay đổi |
|---|---|
| `Assets/Editor/TechStoreVisualPolish.cs` và `.meta` | Công cụ nâng cấp preview, sao lưu trước ghi, tạo prefab/material/Volume, xác thực và render ảnh |
| `Assets/Scripts/UI/TechStorePreviewTheme.cs` và `.meta` | Theme preview, HUD TMP và trang trí Canvas lắp ráp |
| `Assets/Scripts/Gameplay/TechStoreNpcVisuals.cs` | Mắt, giày, gait theo vận tốc agent |
| `Assets/Scripts/Core/PlayerController.cs` | Một lời gọi áp dụng theme trong OnGUI; không sửa input/di chuyển/tương tác |
| `Assets/Scripts/UI/MainMenuUI.cs` | Một lời gọi áp dụng theme trong OnGUI |
| `Assets/Scripts/UI/InventoryUI.cs` | Một lời gọi áp dụng theme trong OnGUI |
| `Assets/Scripts/UI/SalesUI.cs` | Một lời gọi áp dụng theme trong OnGUI |
| `Assets/Scenes/TechStore_VisualPreview.unity` | Scene preview độc lập, giữ gameplay và navigation của bản gốc |
| `Assets/TechStoreVisuals/Materials/NPC_VioletJacket.mat` và `.meta` | Vật liệu áo tím URP Lit |
| `Assets/TechStoreVisuals/Prefabs/GamingPC.prefab` và metadata thư mục/prefab | PC trưng bày tái sử dụng |
| `Assets/TechStoreVisuals/ShowroomVolume.asset` và `.meta` | Bloom và ACES |
| `Assets/Tests/PlayMode/VisualPreviewNavigationTests.cs` và `.meta` | Sáu test preview, tái dùng các tình huống navigation hiện có và bổ sung kiểm tra model/HUD/assembly |
| `Docs/VisualPreview-1280x720.png`, `Docs/VisualPreview-1920x1080.png` | Ảnh môi trường render bằng camera Unity |
| `Docs/Validation/*` | XML kết quả test, audit và danh sách file |
| `Docs/Visual-Upgrade-Report.md` | Báo cáo này |
| `Backups/VisualUpgrade-20261130-170654/*`, `Backups/SceneSnapshots/*` | Bản sao bảo vệ, không xóa |

Scene preview, `.meta` tương ứng và 11 vật liệu preview ban đầu đã tồn tại trước phiên làm việc. Không ghi nhận các asset đó là asset mới tự tạo trong phiên này. `TechStoreVisualUpgrade.cs` không cần sửa: đã được Unity biên dịch thành công, namespace menu `Tools/Tech Store/Visual Upgrade` hợp lệ. Công cụ mới thêm mục `Polish Existing Preview`.

Danh sách chính xác các file Git đang thay đổi được lưu riêng tại `Docs/Validation/git-status.txt`; nó bao gồm cả thay đổi có sẵn trước phiên làm việc. Danh mục toàn bộ Assets sau nâng cấp nằm trong `Docs/Validation/asset-inventory.txt`.

## Kiểm thử thực tế

| Kiểm tra | Kết quả và giới hạn |
|---|---|
| Compile và mở/lưu preview bằng Unity 6000.3.29f1 | Đạt; executeMethod kết thúc mã 0 |
| Edit Mode Tests | **32/32 passed**, XML `Validation/visual-editmode.xml` |
| Play Mode Tests | **13/13 passed**, XML `Validation/visual-playmode.xml` |
| Missing Script | 0 trong preview đã nạp, kể cả object inactive |
| Missing Material/Shader | 0 trên Renderer của preview đã nạp |
| GUID trùng trong Assets | 0 nhóm trùng; xem audit đính kèm |
| Collider trong nhóm trang trí mới | 0 |
| Model sản phẩm nằm trong mép kệ, không xuyên mặt kệ | Đạt kiểm thử bounds trên các renderer hiển thị của Keyboard, Mouse, SSD |
| NPC tránh vật cản, mua đúng một lần, ra cửa | Đạt test gốc và test preview; kiểm tra penetration theo từng frame |
| Checkout không tới được, đường bị ngắt, thiếu NavMesh | Đạt test gốc và preview; không ghi nhận giao dịch sai |
| HUD, một GameManager, mở UI lắp ráp | Đạt trên preview; không tạo thêm dịch vụ |
| Regression TV1–TV5 | Các test hiện có đều đạt; không đồng nghĩa đã chơi thủ công mọi luồng |
| Render môi trường 1280×720 và 1920×1080 | Đã tạo và xem ảnh; đây là ảnh môi trường, không phải bằng chứng kiểm thử toàn bộ UI ở hai độ phân giải |
| WASD, chuột, Space, C, E và thao tác menu thực tế | Chưa kiểm thử thủ công bằng bàn phím/chuột trong cửa sổ Game |
| FPS máy Windows tầm trung | Chưa đo bằng build/player profiler; không tuyên bố đạt |
| Build Windows phát hành | Chưa chạy; không thay scene phát hành |

Log Unity có thông báo licensing/access token/entitlement của môi trường; các lượt chạy vẫn hoàn tất thành công. Không có lỗi C# compile. Test kỳ vọng lỗi điều kiện bất hợp lệ có thể xuất hiện trong log kiểm thử; cần đọc cùng XML, không suy diễn mọi dòng Error là compile failure.

## Mở và chạy

1. Unity Hub → Add project from disk → chọn đúng `D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test`.
2. Dùng Editor **6000.3.29f1**, đợi import/compile.
3. Mở `Assets/Scenes/TechStore_VisualPreview.unity`.
4. Nhấn Play → New Game. WASD di chuyển, chuột nhìn, Space nhảy, C ngồi/đứng, E mua; I inventory, Esc menu.
5. Thử Save Game, Load Game, Continue Game và menu lắp ráp như trước.
6. Nếu muốn dựng lại phần polish: dừng Play, lưu các scene đang sửa, chọn `Tools → Tech Store → Visual Upgrade → Polish Existing Preview`. Công cụ sao lưu preview rồi thay nhóm polish; không dùng Create Demo Store.
7. Test Runner chạy EditMode/PlayMode. Giữ TechStore gốc trong Build Settings để các test gốc nạp được; preview tests nạp đường dẫn trực tiếp qua Editor.

## Hạn chế và việc cần nghiệm thu tiếp

- Đây là preview stylized có thể chạy và đã qua regression tự động, chưa phải bản phát hành được nghiệm thu toàn diện.
- Main Menu/Inventory/interaction vẫn dùng IMGUI có theme; chưa chuyển toàn bộ sang Canvas/TMP. PCAssemblyUI giữ Text UGUI cũ. Cần kiểm tra thao tác, cắt chữ và độ chồng lấn thực tế ở 720p/1080p.
- Mặt PC mô phỏng kính bằng tấm màu tối, chưa có shader kính trong suốt và nội thất chi tiết; SSD chưa có nhãn thương hiệu. Monitor/PC là đồ trưng bày, không tự tạo ID bán hàng mới.
- Hoạt ảnh NPC procedural, chưa có rig, blend tree hoặc animation clip. Nhân vật vẫn stylized từ primitive.
- Collider kệ giữ khối đặc như gameplay gốc, dù hình ảnh có tầng rỗng. Không có thay đổi obstacle nên không bake lại NavMesh; test xác nhận các lối tiếp cận hiện tại vẫn hoạt động.
- Chưa đo draw calls/FPS; các phím, vòng RGB, chữ và model là nhiều renderer nhỏ. Cần profile build trên máy mục tiêu trước quyết định static batching/mesh combine.
- Chưa có lightmap bake hoặc kiểm tra bóng đổ bằng quy trình nghệ thuật hoàn chỉnh; Bloom phụ thuộc URP renderer và cấu hình thiết bị.
- Không xác nhận thủ công tất cả thao tác save/load, nhập tồn kho, assembly và player chống kẹt. Cần chạy checklist chơi thật trước đưa preview vào Build Settings.

![Visual preview](VisualPreview-1920x1080.png)
## Furniture Shop — 2026-12-01

Scene chính `Assets/Scenes/TechStore.unity` đã được tích hợp Furniture Shop, 12 prefab/ảnh danh mục, giao kiện thực tế, Build Mode cho nội thất sở hữu, bán lại 60%, cấu hình giá/mở khóa và lưu schema 3. Kiểm thử: 40/40 Edit Mode, 27/27 Play Mode; Windows x64 DirectX 11 build thành công, kiểm tra tự động tại 1080p và 720p có 0 lỗi harness. Hướng dẫn, ảnh thực tế, giới hạn và danh sách file: [Furniture Shop](FurnitureShop/Verification.md). Yêu cầu full campaign trước đó vẫn chưa hoàn tất.
