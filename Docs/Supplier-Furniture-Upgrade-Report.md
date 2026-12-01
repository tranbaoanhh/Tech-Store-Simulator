# Supplier & Furniture Upgrade

Project: `Tech-Store-Visual-Test` · Unity `6000.3.29f1` · C# / URP.

Chỉ chỉnh project thử nghiệm, trên nhánh `feature/full-game-development-20261130`. Không push, merge, chạy Create Demo Store, dựng lại bản đồ hay bake lại NavMesh.

## 1. Sao lưu và nguyên nhân lỗi

Bản sao trước khi sửa: `Backups/SupplierFurniture-20261201-060509/`, gồm script, editor tools, tất cả scene/NavMesh trong Scenes, prefab, dữ liệu, tests, ProjectSettings và trạng thái Git. Các lần cập nhật scene còn có snapshot tại `Backups/SupplierFurnitureScene/`. Các thay đổi working tree có sẵn được giữ lại.

Lỗi Furniture Box trước khi sửa:

- `UnpackHeld()` từ chối F khi người chơi chưa đứng trong hình chữ nhật cửa hàng. Thao tác thất bại không giải thích rõ; kể cả khi thành công, món đồ chỉ vào Stored và người chơi phải tự tìm lại trong menu Owned Furniture.
- `DropHeld()` dùng ray ngắm thẳng camera, đòi hit đúng nền rồi ghi cứng `y = .28`. Nhìn ngang thường không đặt được; vị trí không dựa đúng mặt sàn đã hit.
- Product boxes và furniture packages có lưới giữ chỗ khác nhau, có nguy cơ giao chồng nhau.
- Hai hệ thống cùng đọc F trong Update; sau khi furniture được unpack, hệ thống product box có thể xử lý lại cùng phím và ghi đè thông báo.
- UI supplier chỉ lọc ba ID cũ, dù balance asset đã có thêm sản phẩm. Kệ mua thêm trước đây chỉ tăng capacity, chưa tạo nơi trưng bày sản phẩm riêng.
- Canvas PC Assembly được tạo ngoài assembly host, nên Esc có thể xóa host nhưng để Canvas tồn tại.

## 2. Chức năng đã hoàn thành

### Thùng và bố trí nội thất

- E nhặt furniture box; F unpack đúng một lần và bắt đầu preview; G đặt xuống nền hợp lệ phía trước camera, kể cả khi camera nhìn ngang.
- Unpack không thu tiền lần nữa. Một ownership record chỉ đổi Delivered → Stored → Placed; không tạo thêm món đồ khi nhấn F lặp.
- Preview xuất hiện trước người chơi; vị trí hợp lệ màu xanh, không hợp lệ màu đỏ. R xoay 90°, chuột trái đặt, Esc hoặc chuột phải hủy. Hủy giữ món đồ trong Stored; B mở Owned Furniture để đặt lại.
- Đặt đồ yêu cầu cửa hàng đóng và không còn khách. Kiểm tra bounds cửa hàng, nền, collider, lối vào và các tuyến đi quan trọng. Checkout còn cần điểm đứng phục vụ khách hợp lệ.
- Nội thất đã đặt có collider và NavMeshObstacle carving; không thay thế NavMesh đã bake. G di chuyển lại món đã đặt; kệ có hàng giữ nguyên allocation khi di chuyển. Không cho cất/bán kệ còn hàng.
- Shared Receiving có 16 vị trí, dành chỗ cả cho thùng đang vận chuyển và thùng đã giao. Nếu đầy, đơn bị từ chối trước khi trừ tiền.

### Hai shop và danh mục

- **15 sản phẩm**, giữ các ID cũ và bổ sung `headset`, `case`, `fan`. Có đủ Mouse, Keyboard, SSD, Monitor, GPU, CPU, Motherboard, RAM, Headset, Case, PSU, Fan.
- Mỗi sản phẩm có tên tiếng Anh, category, giá nhập/bán, prefab trưng bày và sprite thumbnail render từ mô hình. Mô hình dùng nhiều bộ phận nhận diện: màn hình/chân đế, PCB/socket/DIMM, GPU/quạt, RAM/chip, tai nghe/headband, case/quạt, PSU/cáp; không chỉ phân biệt bằng màu Cube.
- **15 nội thất**, gồm Gaming Desk, Gaming Chair, Display Shelf, Checkout Counter, PC Assembly Table, Glass Display Cabinet, Storage Rack, LED Sign và Decorative Plant. Giữ các ID ownership cũ; enum mới được nối ở cuối. Premium giữ khóa cấp 4 cũ.
- Supplier và Furniture Shop dùng Canvas/TMP dạng lưới, icon, tab category, tăng/giảm số lượng, giỏ hàng, tổng tiền hàng/phí giao, thanh cuộn và thông báo tiếng Anh.
- Confirm dùng snapshot giỏ hàng, kiểm tra hợp lệ/số dư/vị trí trước khi debit, rồi xóa giỏ khi thành công. Test gọi cùng nút Confirm hai lần xác nhận không trừ tiền hoặc sinh hàng lặp.
- Mua nhiều furniture trong một đơn tạo đúng số box; không tự đặt món đồ. Furniture shipping tính một lần cho giỏ hàng. API mua lẻ cũ vẫn hoạt động.
- Giới hạn UI: product 50 đơn vị/mỗi dòng; furniture 10 món/mỗi dòng; tổng số box phải vừa Receiving.

### Kệ, NPC và TV4

- Ba kệ cũ vẫn dùng E/F/G và giữ mô hình/ID. Scene chỉ thêm `Component Display Rack` có các vùng sản phẩm mới; có collider và obstacle carving.
- Kệ/cabinet mua thêm nhận loại hàng từ box ở lần xếp đầu tiên, có capacity riêng và mô hình riêng. Không tạo thêm ProductInteraction ở mỗi lần cộng một đơn vị.
- `ProductService.stock` vẫn là tổng hàng được trưng bày, có thể bán. `BusinessState.shelves` chỉ phân bổ tổng đó theo kệ, không phải kho thứ hai. Checkout/SalesService không đổi nguồn tồn kho.
- Khi checkout giảm stock chung, allocation được giảm tương ứng; display hết hàng được ẩn. Có thể trả hàng từ đúng kệ vào đúng box bằng chuột phải.
- NPC chỉ tìm display đang có hàng. Test xác nhận NPC mua CPU chỉ có trên kệ nội thất, đến checkout và tạo đúng doanh thu; mua nội thất không được tính là doanh thu.
- PC Assembly Table mở UI TV4 hiện có, dùng metadata supplier và kiểm tra linh kiện thực có. Profile hiện tại là bộ LGA1700/DDR4 cùng quy tắc đã có trong TV4; metadata rỗng của các mặt hàng không phải linh kiện được bỏ qua. Test cố tình đổi RAM DDR5/socket AM5 xác nhận bị từ chối.
- Trong chế độ supplier, TV4 là **kiểm tra cấu hình**, không tự tiêu thụ linh kiện, tạo PC mới hay ghi nhận doanh thu. Chế độ demo TV4 cũ vẫn được giữ.

## 3. Save/Load và tính nhất quán

Giữ save version 3 và tất cả khóa cũ. Thêm trường `campaign.shelves` tùy chọn, gồm ID kệ, Product ID, quantity và capacity. File version 2/3 cũ thiếu trường này được phân bổ an toàn từ stock đã có khi restore; không cấp thêm hàng hay tiền. Catalog mới được đăng ký với stock 0 khi load save cũ thiếu các SKU mới; giữ giá và stock đã lưu của SKU cũ.

Save/Load giữ tiền, giá, stock, shipment/order ID, timer, box quantity/opened/position, furniture Shipping/Delivered/Stored/Placed/Sold, vị trí/yaw, active checkout, trạng thái cửa hàng và allocation từng kệ. Ghost preview không được lưu như tài sản mới: món chưa đặt vẫn là Stored; di chuyển chưa xác nhận giữ vị trí Placed cũ.

Held boxes trở lại vị trí nền đã lưu khi Load/Continue. Đây là cách tránh phục hồi một box nổi trước camera hoặc sinh thêm box. Một API wrapper cũ cũng chuyển qua cùng logic allocation, tránh hai đường cộng/trừ stock khác nhau.

## 4. File thay đổi

Danh sách đầy đủ, gồm từng prefab/icon và `.meta`: [modified-files.json](ShopUpgrade/modified-files.json). So sánh với backup của chính lượt này, không gộp các thay đổi đã có từ trước.

Các file thêm:

- `Assets/Scripts/Core/BusinessCampaignShelves.cs`: allocation theo kệ, stock/return, reconciliation và validation.
- `Assets/Scripts/Core/FurniturePurchases.cs`: shared Receiving slots.
- `Assets/Scripts/UI/ShopCatalogUI.cs`: lưới shop/giỏ hàng/thanh cuộn Canvas/TMP.
- `Assets/Editor/SupplierFurnitureUpgradeInstaller.cs`: cập nhật asset và thêm fixture vào scene hiện có; không rebuild map.
- `Assets/Tests/Editor/SupplierFurnitureUpgradeTests.cs`.
- `Assets/Tests/PlayMode/SupplierFurnitureUpgradePlayTests.cs`.
- `Assets/TechStoreVisuals/ShopUpgrade/`: 15 product prefab/icon, ba furniture prefab/icon mới và các `.meta` tương ứng.

Các file hiện có được chỉnh:

- Core: `BusinessBalance.cs`, `BusinessCampaign.cs`, `FurnitureShop.cs`, `PlayerController.cs`, `GameplayBindings.cs`.
- Gameplay: `CustomerAI.cs` (dịch thông báo còn sót), `FurnitureWorldHandle.cs`, `ProductInteraction.cs`, `ShelfController.cs`.
- Save: `SaveGameService.cs` (validation trường allocation tùy chọn; không thay dịch vụ).
- UI: `BusinessCampaignUI.cs`, `FurnitureShopUI.cs`, `MainMenuUI.cs`, `PCAssemblyUI.cs`, `TechStoreMainMenuCanvas.cs`.
- Scene/data: `Assets/Scenes/TechStore.unity`, `Assets/Settings/BusinessBalance.asset`.
- Tests: `FurnitureSaveTests.cs`, `FurnitureShopTests.cs`, `MainStoreUpgradeTests.cs`. Hai assertion cũ được cập nhật theo catalog mở rộng và menu controller đang thực sự cài đặt, thay vì đòi đúng 12 món hay GameObject `MainMenuCanvas` vốn đã vắng mặt trước lượt sửa này. Không Ignore hoặc bỏ chạy test.

## 5. Kiểm thử thực tế

Kết quả cuối đang được đối chiếu với XML của Unity; các số dưới đây sẽ được chốt khi tiến trình cuối kết thúc.

| Bộ kiểm thử | Kết quả | Bằng chứng |
|---|---|---|
| Edit Mode | 48/48 PASS; 0 FAIL | [editmode.xml](ShopUpgrade/editmode.xml) |
| Play Mode toàn bộ | 35/35 PASS; 0 FAIL | [playmode.xml](ShopUpgrade/playmode.xml) |
| Render UI bằng graphics device | 1/1 PASS | [visual-test.xml](ShopUpgrade/visual-test.xml) |

Các test thực sự chạy gồm:

- Mua Mouse/Keyboard qua nút UI; CPU/GPU/RAM/Monitor trong một đơn; delivery đúng số lượng; từ chối khi thiếu tiền.
- Nhận/pick/open/drop/repick, repeat-open, đúng/sai kệ, shelf full, box empty, conservation hàng và tiền.
- Mua nhiều Gaming Desk qua UI và gọi lặp Confirm không tạo giao dịch trùng.
- Furniture box unpack ngoài cửa hàng, tự preview, hủy bằng Escape, restore Stored, đặt sai tường/ngoài cửa hàng/lối vào bị từ chối, đặt và xoay lại bàn.
- Kệ nội thất có display CPU, snapshot và **Continue đọc file JSON bằng reader mới**, giữ quantity/position/opened; NPC tìm đúng CPU đó, đi đến quầy, checkout giảm allocation và ẩn display; cất kệ trống vẫn tạo save hợp lệ.
- Checkout nội thất, maintenance, resale, comfort, ngân hàng và các hồi quy hiện có.
- PC Assembly Table dùng supplier mode; Esc xóa cả Canvas và trả timeScale về 1.
- Catalog/prefab/icon/category, metadata không tương thích, migration save cũ, dữ liệu allocation lỗi và văn bản tiếng Anh.
- UI được render thật vào RenderTexture **1280×720 và 1920×1080**, kiểm tra kích thước Canvas và panel; ảnh đã được mở để xem. Đã sửa icon alpha 0 và tab Components xuống dòng trước khi chốt ảnh.

Ảnh: [Supplier 720p](ShopUpgrade/supplier-1280.png), [Supplier 1080p](ShopUpgrade/supplier-1920.png), [Furniture 720p](ShopUpgrade/furniture-1280.png), [Furniture 1080p](ShopUpgrade/furniture-1920.png). Log tương ứng nằm cùng thư mục.

**Giới hạn xác nhận:** test gọi action API, raycast và nút Unity UI bằng code; chưa gửi phím E/F/G/R vật lý qua hệ điều hành. Continue đọc file thật đã được test trong cùng phiên Unity với reader mới; chưa đóng rồi chạy lại một executable Windows độc lập. Chưa kiểm tra trực tiếp màu preview bằng mắt trong Game View. Không gán PASS thủ công cho các bước này.

## 6. Hướng dẫn chơi và kiểm tra trong Unity

1. Mở đúng project `Tech-Store-Visual-Test` bằng Unity 6000.3.29f1, scene `Assets/Scenes/TechStore.unity`. Chờ import/compile xong; không chạy trình dựng scene cũ.
2. Play, focus Game View, New Game. Tới BANK để nhận khoản vay/thuê như cũ. Mở Store Computer → Order Products hoặc Furniture Shop.
3. Dùng category, cuộn, +/− và Confirm Order. Chờ timer game; lấy box tại Receiving. Dọn/recycle box cũ nếu Receiving đầy.
4. Product box: **E** pick → **F** open → mang tới section đúng → **E** stock. **G** drop, E pick lại; chuột phải trả một đơn vị về box đúng loại.
5. Furniture box: **E** pick → **F** unpack → mang preview vào cửa hàng → **R** rotate → **Left Click** place. **Esc** cancel giữ quyền sở hữu. **B** → Owned Furniture → Install để thử lại.
6. Preview phải xanh ở vị trí hợp lệ, đỏ khi ngoài cửa hàng, trong tường/đồ khác hoặc chặn lối. Đóng cửa hàng và chờ khách rời đi trước khi bố trí. Nhắm món đã đặt, **G** để move.
7. Kệ mua thêm: mang box đã mở tới kệ; E gán loại hàng và chuyển từng đơn vị. Checkout Counter: E để kích hoạt quầy. PC Assembly Table: E mở trình kiểm tra linh kiện supplier; Esc đóng.
8. ESC → Save Game; thử Load Game và Main Menu → Continue. Với kiểm tra thủ công đầy đủ, đóng/mở lại Unity hoặc bản build rồi Continue và đối chiếu số tiền, box, furniture, shelf count.
9. Trong Test Runner, chạy EditMode và PlayMode. Log/XML/ảnh nằm tại `Docs/ShopUpgrade/`. Nếu phím đã được rebind từ phiên cũ, vào ESC → Settings để xem hoặc Reset to Default.

## 7. Phần còn giới hạn

- Chưa có giao dịch sản xuất PC hoàn chỉnh từ linh kiện: bàn PC hiện kiểm tra tương thích/stock như mô tả, không nhận đơn chế tạo hay tự tạo doanh thu.
- Preview cần nền trong startup store hiện tại; không hỗ trợ bố trí nhiều tầng hoặc vị trí ngoài vùng cửa hàng.
- Mỗi section hiển thị một mô hình đại diện; quantity được quản lý trong allocation. Không tạo hàng chục bản sao mô hình cho cùng một SKU.
- Kệ mua thêm giữ loại sản phẩm đã được gán. Muốn dùng một loại khác, mua/đặt kệ khác; chưa có UI đổi loại kệ.
- Những bước kiểm tra thủ công còn lại được nêu rõ ở mục 5; không phải các kết quả tự động đã PASS.

## 8. Lưu ý tích hợp

Tích hợp cả code, `BusinessBalance.asset`, phần scene thêm fixture, thư mục ShopUpgrade và `.meta` đi cùng. Giữ nguyên GUID/ID; không copy chỉ script rồi bỏ các asset tham chiếu. Giữ enum FurnitureKind theo thứ tự đã có và chỉ nối giá trị mới ở cuối. Backup save trước khi kiểm tra migration trên bản chính.

`ProductService`, `SalesService`, `FinanceService`, wallet và luồng checkout vẫn là nguồn chung. `shelves` là breakdown của stock; tuyệt đối không cộng tổng allocation thêm một lần vào stock. Các NavMesh scene asset đã được so sánh byte với backup và giữ nguyên. Không dùng installer cũ để ghi đè danh mục nâng cấp. Chưa có push hoặc merge lên GitHub.

Ki?m tra cu?i: 20 file hi?n c? thay ??i, 85 file asset/script/meta m?i trong Assets; kh?ng c? GUID tr?ng. Thay ??i scripting define do Unity t? ghi l?c ch?y test ?? ???c tr? v? ??ng tr?ng th?i backup tr??c l??t n?y. Xem [validation.json](ShopUpgrade/validation.json).
