# Tech Store Simulator — Visual Upgrade Preview

## Mục đích

Bản thử nghiệm này nâng cấp diện mạo `TechStore` theo phong cách **gaming showroom xanh tím**, nhưng **không thay đổi mã gameplay hay Scene gốc**.

Công cụ Editor `TechStoreVisualUpgrade` sẽ:

- Tạo bản sao riêng `Assets/Scenes/TechStore_VisualPreview.unity` từ `TechStore.unity`.
- Tô vật liệu URP cho sàn, tường, kệ, quầy thu ngân và bàn lắp ráp.
- Thêm lưới sàn trang trí, đèn LED xanh/tím, bảng hiệu, đèn trần và ánh sáng bổ sung.
- Trang trí Keyboard, Mouse và SSD bằng các chi tiết 3D nhỏ, giữ nguyên collider và `ProductInteraction` cũ.
- Thêm diện mạo nhân vật cách điệu cho NPC khi chạy game, không thay đổi `CustomerAI` hoặc `NavMeshAgent`.
- Giữ nguyên dữ liệu NavMesh đã Bake, vị trí sàn/tường/kệ/counter và các thành phần GameManager.

**Lưu ý:** Đây là bản *visual preview* có tạo hình đơn giản bằng primitive và vật liệu, chưa phải bộ mô hình 3D cao cấp nhập từ bên ngoài. Chưa được kiểm thử trực tiếp trong Unity của người dùng; phải kiểm tra trước khi tích hợp vào bản nộp.

## Cách chạy an toàn

1. Dùng **Unity 6000.3.29f1**.
2. Mở dự án tại nhánh visual-upgrade riêng. Để bảo vệ working copy hiện tại, có thể clone sang thư mục `Tech-Store-Visual-Test` thay vì chuyển nhánh trên project đang sử dụng.
3. Chờ Unity import và compile. Mở `Window > General > Console`, kiểm tra không có lỗi đỏ.
4. **Dừng Play Mode** nếu đang chạy.
5. Chọn **`Tools > Tech Store > Visual Upgrade > Create Preview Scene (Safe)`**.
6. Xác nhận tạo bản sao. Unity sẽ mở `TechStore_VisualPreview.unity`. Script chỉ tạo bản preview lần đầu, **không ghi đè preview có sẵn**.
7. Mở tab Scene để quan sát biển hiệu, ánh sáng, sàn, kệ và sản phẩm.
8. Nhấn **Play > New Game**. Kiểm tra Player, E mua sản phẩm, NPC đi tới kệ/quầy, Inventory, Save/Load và giao diện PC Assembly.
9. Bấm Stop. Kiểm tra lỗi Console, chạy lại EditMode và PlayMode Tests. Nếu ổn, chụp ảnh trước/sau để dùng trong báo cáo.

## Cần biết trước khi dùng

- `TechStore.unity` **không bị sửa**; công cụ tạo và thao tác trên `TechStore_VisualPreview.unity`.
- Scene preview **chưa được thêm vào Build Settings**. Build hiện tại vẫn sử dụng TechStore gốc cho đến khi nhóm chủ động nghiệm thu và thay đổi scene build.
- Các mesh trang trí được tạo **không có collider** nên không thay đổi điều hướng đã Bake. Nếu về sau di chuyển **bàn, kệ hoặc tường thật**, cần Bake lại NavMesh và kiểm thử NPC.
- `TechStoreNpcVisuals` chỉ thêm mesh trang trí theo nhân vật NPC có sẵn; không thay script CustomerAI.
- Vật liệu được tạo tại `Assets/TechStoreVisuals/Materials/`. Những tài nguyên này sẽ cần được Commit cùng scene preview nếu muốn thành viên khác xem được.
- Nên chụp ở độ phân giải Game View 1920×1080 hoặc 16:9 tương đương.
- **Không dùng** `Tools > Tech Store > Create Demo Store` để tạo lại Scene. Lệnh đó có thể làm mất dữ liệu đang tích hợp.

## Khi muốn sử dụng bản preview làm Scene chính

Chỉ thực hiện sau khi đã kiểm thử thành công và được các thành viên xác nhận:

1. Giữ backup Scene gốc và data NavMesh.
2. Đảm bảo toàn bộ `.meta` và material do Editor tạo được Commit.
3. Điều chỉnh `File > Build Profiles > Scene List` để thử build dùng **TechStore_VisualPreview.unity**, thay vì thay thế file TechStore gốc.
4. Build Windows, kiểm tra FPS, ánh sáng, đồ họa ở nhiều độ phân giải, mua hàng/NPC/Save/Load và chụp ảnh minh chứng.
5. Tạo PR riêng để review; không Merge thẳng vào `main` nếu chưa đạt test.

## Nếu gặp lỗi

- Nếu không thấy menu Visual Upgrade: kiểm tra script có ở `Assets/Editor/` và cửa sổ Console không có lỗi biên dịch.
- Nếu bảng hiệu chữ chưa rõ: kiểm tra hướng Scene camera, điều chỉnh kích thước hoặc ánh sáng TextMesh ở preview.
- Nếu vật liệu bị hồng: kiểm tra URP pipeline asset và Shader `Universal Render Pipeline/Lit`.
- Nếu gặp lỗi do Unity Licensing/token nhưng Test Runner vẫn chạy, cần phân biệt lỗi dịch vụ với lỗi compile/gameplay.
- Nếu hình sản phẩm bị đặt lệch do script ShelfController căn lại renderer: gửi ảnh, tạm thời quay về TechStore gốc; không thay đổi collider hoặc ProductId để chữa bằng thử nghiệm.