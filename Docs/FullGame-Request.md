# TECH STORE SIMULATOR – FULL GAME DEVELOPMENT

Hãy đóng vai Senior Unity Game Developer, Game Designer, Gameplay Programmer, 3D Environment Designer và UI/UX Designer để trực tiếp nâng cấp toàn bộ project Tech Store Simulator hiện tại thành một game mô phỏng kinh doanh hoàn chỉnh, có cốt truyện, gameplay tương tác, hệ thống phát triển, thử thách tài chính, thành tựu và kết thúc game rõ ràng.

## 1. Thông tin project

- Tên game: Tech Store Simulator.
- Project: D:\Github\Tech-Store-Simulator\Tech-Store-Visual-Test
- Scene hiện tại: Assets/Scenes/TechStore.unity.
- Unity 6.3 LTS.
- Graphics API: DirectX 11.
- Giữ nguyên Render Pipeline hiện tại.
- Thể loại: FPS 3D Business Management Simulator.
- Nền tảng: Windows x64.
- Ngôn ngữ: tiếng Việt có dấu.
- Đơn vị tiền tệ: VNĐ.
- Slogan: From Graduate to Tech Entrepreneur.

Gameplay lấy cảm hứng từ Supermarket Simulator và PC Building Simulator nhưng phải có bản sắc riêng, tập trung vào kinh doanh thiết bị công nghệ mới, thu mua đồ cũ, sửa chữa và phát triển cửa hàng.

## 2. Nguyên tắc triển khai

- Kiểm tra toàn bộ project, mã nguồn, Scene, Prefab, Material, ScriptableObject và các chức năng hiện tại.
- Xác minh đúng thư mục project đang được mở trong Unity.
- Kiểm tra Git status và tạo nhánh phát triển riêng.
- Bảo toàn các thay đổi hiện có của thành viên khác.
- Không xây dựng lại project từ đầu nếu không cần thiết.
- Tận dụng các tài nguyên và hệ thống đã có.
- Giữ lại showroom lớn hiện tại để sử dụng cho cấp độ cuối game.
- Không tạo các hệ thống tiền, tồn kho hoặc giao dịch trùng lặp.
- Không chỉ viết kế hoạch hoặc code mẫu. Phải triển khai trực tiếp.
- Nếu sử dụng Unity Editor Script để tạo Scene, phải thực thi script, liên kết Components, References và lưu Scene thực tế.
- Không báo cáo hoàn thành đối với chức năng chưa được triển khai hoặc kiểm thử.

## 3. Cốt truyện New Game

Nhân vật chính là một sinh viên ngành công nghệ thông tin vừa tốt nghiệp đại học.

Nhân vật có kiến thức về máy tính, phần cứng và sửa chữa thiết bị nhưng chưa có nhiều vốn. Thay vì đi làm thuê, nhân vật quyết định vay tiền để thuê mặt bằng và mở cửa hàng công nghệ nhỏ.

Tạo đoạn cinematic hoặc phần giới thiệu đầu game ngắn gọn, thể hiện hành trình bắt đầu khởi nghiệp.

Thông số khởi đầu mặc định:

- Tiền tiết kiệm: 10.000.000 VNĐ.
- Khoản vay khởi nghiệp: 50.000.000 VNĐ.
- Tiền thuê mặt bằng: 5.000.000 VNĐ/tháng.
- Diện tích cửa hàng: khoảng 30 m².
- Nhân viên: 0.
- Một quầy thanh toán.
- Hai kệ hàng.
- Một bàn sửa chữa.
- Một máy tính quản lý.
- Một khu vực nhận hàng nhỏ.

Người chơi phải xác nhận vay vốn, thuê mặt bằng và bắt đầu kinh doanh.

Không cho người chơi sở hữu showroom lớn ngay khi New Game.

Tạo hướng dẫn tân thủ có thể bỏ qua, hướng dẫn từng thao tác thực tế.

## 4. Main Menu

Thiết kế Main Menu chuyên nghiệp:

- Trò chơi mới.
- Tiếp tục.
- Tải trò chơi.
- Cài đặt.
- Thành tựu.
- Giới thiệu.
- Thoát trò chơi.

Tạo giao diện Pause Menu.

Settings cho phép chỉnh âm lượng, độ nhạy chuột, độ phân giải, toàn màn hình và chất lượng đồ họa.

Tất cả nút bấm phải hoạt động thực tế.

## 5. Hệ thống phát triển cửa hàng

Tạo 5 cấp độ phát triển. Đây là giới hạn tối đa của game.

### Level 1 – Sinh viên khởi nghiệp

- Cửa hàng khoảng 30 m².
- Nội thất cơ bản.
- Một quầy thanh toán.
- Hai kệ hàng.
- Một bàn sửa chữa nhỏ.
- Không có nhân viên.
- Người chơi tự thực hiện toàn bộ công việc.
- Kinh doanh chuột, bàn phím, SSD và thiết bị cũ.

### Level 2 – Cửa hàng phát triển

- Diện tích khoảng 60–80 m².
- Có kho hàng nhỏ.
- Thêm kệ và bàn trưng bày.
- Mở khóa RAM, màn hình và laptop.
- Mở khóa tuyển dụng nhân viên đầu tiên.
- Có khu vực nhận hàng riêng.

### Level 3 – Cửa hàng chuyên nghiệp

- Diện tích khoảng 120–150 m².
- Có khu sửa chữa chuyên nghiệp.
- Có khu lắp ráp PC.
- Nhiều quầy thanh toán.
- Mở khóa linh kiện cao cấp.
- Có thể thuê nhiều nhân viên.

### Level 4 – Trung tâm công nghệ

- Diện tích khoảng 200–250 m².
- Kho hàng lớn.
- Khu trưng bày laptop.
- Khu gaming gear.
- Khu linh kiện PC.
- Khu sản phẩm đã qua sử dụng.
- Khu sửa chữa và lắp ráp chuyên biệt.
- Hệ thống quản lý nhân viên nâng cao.

### Level 5 – Showroom công nghệ hàng đầu

- Tận dụng và cải thiện showroom lớn đã có trong project.
- Diện tích khoảng 400–500 m².
- Nội thất cao cấp.
- Đầy đủ khu vực kinh doanh.
- Danh mục sản phẩm được mở khóa hoàn toàn.
- Sở hữu mặt bằng riêng.
- Đây là cấp độ tối đa của game.

Không tạo thêm Level 6 hoặc hệ thống nâng cấp vô hạn.

Người chơi phải chủ động thanh toán chi phí nâng cấp và đáp ứng điều kiện mở khóa.

Khi nâng cấp phải bảo toàn tiền, hàng hóa, nội thất, nhân viên, nhiệm vụ và tiến trình hợp lệ.

Các kích thước và chi phí phải được cấu hình để cân bằng gameplay.

## 6. Hệ thống nhập hàng

Tạo máy tính quản lý có thể tương tác bằng phím E.

Giao diện nhà cung cấp gồm:

- Danh mục sản phẩm.
- Hình ảnh sản phẩm.
- Giá nhập.
- Giá bán tham khảo.
- Số lượng tồn kho.
- Số lượng đặt hàng.
- Phí vận chuyển.
- Thời gian giao hàng.
- Giỏ hàng.
- Xác nhận đặt hàng.

Danh mục sản phẩm gồm chuột, bàn phím, SSD, RAM, CPU, GPU, Mainboard, PSU, màn hình, laptop, PC và phụ kiện công nghệ.

Khi đặt hàng:

- Trừ tiền chính xác.
- Tạo đơn hàng đang vận chuyển.
- Sau thời gian giao hàng, hàng hóa xuất hiện tại khu vực nhận hàng riêng.
- Có xe giao hàng hoặc nhân viên giao hàng nếu phù hợp.
- Không tự động đưa sản phẩm lên kệ.

## 7. Nhận hàng và vận chuyển hàng hóa

Tạo Loading Zone ở bên hông hoặc phía sau cửa hàng.

Người chơi phải trực tiếp đi đến khu vực nhận hàng.

Cho phép:

- Nhấc thùng hàng.
- Cầm thùng trước nhân vật.
- Di chuyển khi đang cầm.
- Đặt thùng xuống.
- Mở thùng.
- Lấy sản phẩm.
- Xếp sản phẩm lên kệ.
- Đưa hàng vào kho.
- Thu gom thùng rỗng.

Mỗi thùng phải có ID, loại sản phẩm, số lượng và mã đơn hàng.

Không cho phép nhân bản vật phẩm hoặc làm mất hàng hóa khi thao tác liên tục.

Sửa lỗi thùng hàng hiện tại:

- Chữ bị ngược.
- Chữ xuyên qua vật thể.
- Nhãn bị chồng chéo.
- Thùng xuyên vào kệ.
- Collider sai.
- Rotation và Scale không hợp lý.
- Material hoặc Mesh bị lỗi.

Sử dụng vật liệu carton, băng keo, mã vạch và nhãn vận chuyển phù hợp.

Ưu tiên texture hoặc decal thay cho nhiều đối tượng chữ 3D.

## 8. Hệ thống khách hàng NPC

Thay thế cơ chế tự động bán hàng hiện tại bằng NPC thực tế.

Khách hàng phải:

- Xuất hiện từ khu phố bên ngoài.
- Đi bộ trên vỉa hè.
- Đi vào cửa hàng khi mở cửa.
- Tìm sản phẩm phù hợp với nhu cầu.
- Di chuyển đến kệ hàng.
- Lựa chọn sản phẩm.
- Xếp hàng tại quầy thanh toán.
- Thanh toán.
- Rời cửa hàng.

Mỗi NPC có ngân sách, nhu cầu, sở thích, mức độ kiên nhẫn và khả năng chấp nhận giá bán.

Nếu hết hàng, giá quá cao hoặc phải chờ quá lâu, khách có thể bỏ đi.

Sử dụng NavMesh hoặc hệ thống điều hướng phù hợp.

Không tự động cộng tiền khi chưa hoàn thành giao dịch hợp lệ.

## 9. Hệ thống thu ngân

Ban đầu người chơi là người trực tiếp tính tiền.

Tại quầy thanh toán, người chơi phải:

- Nhận sản phẩm từ khách.
- Quét mã sản phẩm.
- Xem tổng tiền.
- Nhận thanh toán tiền mặt hoặc thẻ.
- Trả tiền thừa nếu cần.
- Xác nhận hoàn thành giao dịch.

Chỉ sau khi giao dịch hoàn tất mới được cộng tiền, ghi nhận doanh thu, giá vốn, lợi nhuận và cập nhật tồn kho.

Không cho phép người chơi đứng yên và tiền tự tăng.

Chỉ cho phép tự động thanh toán khi có nhân viên thu ngân được thuê, đang làm việc và thực sự phục vụ khách tại quầy.

## 10. Hệ thống thu mua đồ công nghệ cũ

Tạo NPC mang thiết bị cũ đến cửa hàng để bán.

Các thiết bị có thể thu mua:

- Laptop.
- PC.
- Màn hình.
- Chuột.
- Bàn phím.
- RAM.
- SSD.
- CPU.
- GPU.
- Mainboard.

Mỗi thiết bị có:

- Giá trị thị trường.
- Tình trạng ngoại hình.
- Độ bền từ 0 đến 100%.
- Tình trạng hoạt động.
- Lỗi phần cứng.
- Linh kiện bị hỏng.
- Giá khách mong muốn.
- Chi phí sửa chữa dự kiến.

Một số lỗi chỉ được phát hiện sau khi kiểm tra kỹ thuật.

Người chơi được kiểm tra sơ bộ, thương lượng giá, chấp nhận hoặc từ chối thu mua.

Khi mua thành công, trừ tiền và tạo thiết bị vật lý để người chơi mang đến bàn sửa chữa.

## 11. Hệ thống sửa chữa thiết bị

Tạo Repair Workbench có thể tương tác.

Cho phép người chơi:

- Kiểm tra ngoại hình.
- Kiểm tra nguồn điện.
- Kiểm tra khả năng khởi động.
- Chẩn đoán lỗi phần cứng.
- Kiểm tra RAM.
- Kiểm tra SSD.
- Kiểm tra nhiệt độ.
- Vệ sinh thiết bị.
- Tháo linh kiện hỏng.
- Thay linh kiện mới.
- Kiểm tra lại sau sửa chữa.

Có thể sử dụng minigame hoặc giao diện thao tác đơn giản nhưng phải có tương tác thực tế.

Linh kiện thay thế phải được lấy từ kho hoặc mua từ nhà cung cấp.

Không cho phép sửa chữa miễn phí hoặc tăng độ bền vô hạn.

Sau khi sửa chữa:

- Cập nhật tình trạng thiết bị.
- Tính chi phí thu mua và sửa chữa.
- Cho phép người chơi định giá.
- Đưa thiết bị lên kệ bán đồ cũ.

Phân biệt rõ sản phẩm mới và sản phẩm đã qua sử dụng.

## 12. Hệ thống lắp ráp PC

Cho phép người chơi lắp ráp máy tính từ:

- Case.
- Mainboard.
- CPU.
- RAM.
- SSD.
- GPU.
- PSU.
- Tản nhiệt.

Kiểm tra khả năng tương thích Socket, chuẩn RAM, công suất nguồn và kích thước linh kiện ở mức phù hợp với phạm vi game.

Cho phép bán PC đã lắp ráp hoặc thực hiện đơn đặt hàng theo yêu cầu khách.

Tận dụng hệ thống Assembly hiện có nếu đã triển khai.

## 13. Tự do thiết kế cửa hàng

Tạo Build Mode.

Người chơi có thể tự mua, đặt, di chuyển, xoay, thu hồi và bán nội thất.

Các loại nội thất:

- Kệ hàng.
- Bàn trưng bày.
- Tủ kính.
- Bàn ghế.
- Quầy thanh toán.
- Bàn sửa chữa.
- Bàn lắp ráp PC.
- Kệ kho.
- Máy tính quản lý.
- Đèn.
- Cây trang trí.

Điều khiển đề xuất:

- B: bật hoặc tắt Build Mode.
- Chuột trái: xác nhận đặt.
- Chuột phải: hủy.
- R: xoay.
- G: nhấc hoặc di chuyển.
- Esc: thoát Build Mode.

Hiển thị Ghost Preview màu xanh nếu vị trí hợp lệ và màu đỏ nếu không hợp lệ.

Kiểm tra va chạm, giới hạn mặt bằng và lối đi.

Không cho phép đặt nội thất xuyên tường, chồng lên nhau hoặc chặn cửa ra vào.

Khi di chuyển kệ có sản phẩm phải bảo toàn hàng hóa hoặc yêu cầu lấy hàng xuống trước.

Cập nhật điều hướng NPC khi bố cục thay đổi.

Lưu toàn bộ vị trí nội thất vào Save Game.

## 14. Hệ thống thuê nhân viên

Người chơi không có nhân viên khi bắt đầu.

Sau khi đạt điều kiện mở khóa, người chơi có quyền lựa chọn thuê hoặc không thuê nhân viên.

Các vị trí:

- Thu ngân: phục vụ khách và thanh toán.
- Nhân viên kho: nhận hàng và bổ sung sản phẩm lên kệ.
- Kỹ thuật viên: kiểm tra, sửa chữa và lắp ráp thiết bị.
- Nhân viên bán hàng: hỗ trợ khách hàng.
- Quản lý: hỗ trợ vận hành cửa hàng ở cấp độ cao.

Mỗi nhân viên có tên, lương, kỹ năng, tốc độ làm việc và lịch làm việc.

Cho phép tuyển dụng, phân công nhiệm vụ, đào tạo và cho nghỉ việc.

Nhân viên phải thực hiện công việc thực tế trong game.

Không tự động thuê nhân viên.

Không bắt buộc thuê nhân viên để phá đảo game.

## 15. Hệ thống tài chính

Tạo hệ thống tài chính thống nhất, theo dõi:

- Tiền mặt.
- Vốn ban đầu.
- Khoản vay.
- Nợ còn lại.
- Tiền nhập hàng.
- Doanh thu.
- Giá vốn hàng bán.
- Chi phí sửa chữa.
- Tiền thuê mặt bằng.
- Tiền điện nước.
- Lương nhân viên.
- Chi phí nâng cấp.
- Lợi nhuận gộp.
- Lợi nhuận ròng.
- Lợi nhuận ròng tích lũy.

Tạo hệ thống trả nợ định kỳ và cho phép trả nợ trước hạn.

Cho phép xem báo cáo tài chính theo ngày, tuần và tháng.

Không tính tiền vay hoặc vốn ban đầu là doanh thu hay lợi nhuận.

Không tính việc trả gốc khoản vay là chi phí kinh doanh; tiền lãi vay được tính vào chi phí.

Không cho phép tồn kho âm, giao dịch trùng lặp hoặc cộng tiền nhiều lần.

Cân bằng kinh tế để người chơi phải thực sự kinh doanh mới có thể phát triển.

## 16. Chu kỳ ngày làm việc

Tạo hệ thống ngày giờ trong game.

Người chơi có thể:

- Chuẩn bị cửa hàng.
- Đặt hàng.
- Nhận hàng.
- Mở cửa.
- Phục vụ khách.
- Thu mua đồ cũ.
- Sửa chữa thiết bị.
- Đóng cửa.
- Tổng kết cuối ngày.
- Chuyển sang ngày tiếp theo.

Không tạo thêm khách mua hàng mới khi cửa hàng đóng cửa.

Tạo bảng tổng kết cuối ngày gồm doanh thu, giá vốn, chi phí, lợi nhuận, số khách phục vụ và số sản phẩm bán được.

Tạo chu kỳ ngày đêm và ánh sáng môi trường phù hợp.

## 17. Hệ thống uy tín cửa hàng

Tạo chỉ số uy tín từ 0 đến 100.

Uy tín tăng khi:

- Phục vụ khách nhanh.
- Giá bán hợp lý.
- Sản phẩm có chất lượng tốt.
- Sửa chữa thành công.
- Cửa hàng có đủ hàng hóa.

Uy tín giảm khi:

- Khách chờ quá lâu.
- Giá bán quá cao.
- Sản phẩm chất lượng thấp.
- Thường xuyên hết hàng.

Uy tín ảnh hưởng đến lượng khách hàng, nhu cầu và khả năng kinh doanh sản phẩm cao cấp.

Giới hạn uy tín tối đa là 100.

## 18. Hệ thống nhiệm vụ và thành tựu

Tạo Achievement System và Quest System.

Các thành tựu đề xuất:

### Khởi nghiệp

- Bước chân đầu tiên: hoàn thành giao dịch đầu tiên.
- Nhà kinh doanh trẻ: nhập lô hàng đầu tiên.
- Kỹ thuật viên tập sự: sửa thành công thiết bị đầu tiên.
- Biến cũ thành mới: bán thiết bị đã sửa chữa đầu tiên.

### Phát triển

- Cửa hàng tiềm năng: nâng cấp lên Level 2.
- Tự lực cánh sinh: kiếm 100 triệu đồng lợi nhuận mà chưa thuê nhân viên.
- Ông chủ: thuê nhân viên đầu tiên.
- Chuyên gia phần cứng: lắp ráp thành công 20 PC.
- Kỹ thuật viên chuyên nghiệp: sửa chữa thành công 50 thiết bị.

### Thành công

- Tự do tài chính: trả hết khoản vay.
- Chủ mặt bằng: mua lại mặt bằng cửa hàng.
- Thương hiệu uy tín: đạt 95 điểm uy tín.
- Khách hàng tin tưởng: phục vụ thành công 500 khách hàng.
- Triệu phú công nghệ: đạt 1 tỷ đồng lợi nhuận ròng tích lũy.
- Showroom hàng đầu: đạt Level 5.

### Thành tựu cuối cùng

Tên thành tựu: HUYỀN THOẠI CÔNG NGHỆ.

Tên tiếng Anh: TECH EMPIRE.

Đây là thành tựu cao nhất và là điều kiện xác nhận người chơi đã phá đảo game.

Tạo giao diện thành tựu hiển thị tiến độ thực tế.

Các thành tựu chỉ được mở khóa một lần và phải được lưu vào Save Game.

Không bắt buộc hoàn thành các thành tựu tùy chọn như thuê nhân viên hoặc kinh doanh không thuê nhân viên để phá đảo.

## 19. Hệ thống phá đảo và giới hạn tối đa của game

Game phải có điểm kết thúc chính thức, không phải mô phỏng kinh doanh vô hạn.

Tạo GameCompletionSystem hoặc hệ thống tương đương.

Người chơi chỉ phá đảo khi hoàn thành đồng thời toàn bộ các điều kiện sau:

1. Đạt Level 5, cấp độ cửa hàng tối đa.
2. Trả hết toàn bộ khoản vay ngân hàng.
3. Mua và sở hữu mặt bằng cửa hàng.
4. Đạt ít nhất 1.000.000.000 VNĐ lợi nhuận ròng tích lũy.
5. Đạt ít nhất 95/100 điểm uy tín.
6. Phục vụ thành công ít nhất 500 khách hàng.
7. Sửa chữa và bán thành công ít nhất 50 thiết bị cũ.
8. Lắp ráp và bán thành công ít nhất 20 PC.
9. Mở khóa toàn bộ danh mục sản phẩm chính.
10. Duy trì lợi nhuận ròng dương trong 30 ngày kinh doanh liên tiếp.

Các điều kiện phải được kiểm tra bằng dữ liệu gameplay thực tế.

Không tính giao dịch hủy, giao dịch thử nghiệm, thiết bị bị nhân bản hoặc số liệu debug vào thành tựu.

Nếu một điều kiện chưa đạt, game chưa được kết thúc.

Tạo giao diện mục tiêu cuối game, hiển thị rõ tiến độ từng điều kiện.

Khi đạt đủ điều kiện:

- Hoàn thành ngày kinh doanh hiện tại.
- Mở khóa thành tựu HUYỀN THOẠI CÔNG NGHỆ.
- Lưu trạng thái GameCompleted.
- Lưu toàn bộ thống kê cuối game.
- Kích hoạt cinematic kết thúc.
- Không tiếp tục tạo khách hàng, đơn hàng hoặc chi phí mới.
- Không mở khóa Level 6.
- Không tạo Endless Mode.
- Không tiếp tục vòng lặp kinh doanh sau khi kết thúc chính thức.

Mọi ngưỡng thành tựu phải được cấu hình trong ScriptableObject hoặc GameBalanceConfig để có thể cân bằng sau khi kiểm thử.

## 20. Cinematic kết thúc game

Tạo đoạn cinematic kết thúc có ý nghĩa, thể hiện sự thay đổi từ một sinh viên mới tốt nghiệp đến một doanh nhân thành công.

Trình tự đề xuất:

- Hiển thị hình ảnh cửa hàng nhỏ lúc khởi nghiệp.
- Hiển thị các giai đoạn nâng cấp cửa hàng.
- Hiển thị quá trình nhập hàng, sửa chữa và phục vụ khách.
- Chuyển cảnh đến showroom Level 5.
- Camera di chuyển từ đường phố vào showroom.
- Hiển thị biển hiệu TECH STORE.
- Hiển thị thành tựu HUYỀN THOẠI CÔNG NGHỆ.
- Phát nhạc kết thúc phù hợp.

Hiển thị thông điệp:

"Từ một sinh viên mới tốt nghiệp với khoản vay khởi nghiệp, bạn đã xây dựng thành công thương hiệu công nghệ của riêng mình. Hành trình khởi nghiệp của bạn đã hoàn thành."

Tạo Victory Screen với tiêu đề:

TECH STORE SIMULATOR

FROM GRADUATE TO TECH ENTREPRENEUR

HUYỀN THOẠI CÔNG NGHỆ

HIỂN THỊ THỐNG KÊ:

- Tổng số ngày kinh doanh.
- Tổng thời gian chơi.
- Tổng doanh thu.
- Tổng lợi nhuận ròng.
- Tổng số khách hàng đã phục vụ.
- Tổng số sản phẩm đã bán.
- Tổng số thiết bị đã sửa chữa.
- Tổng số PC đã lắp ráp.
- Số nhân viên từng thuê.
- Tổng số lần nâng cấp.
- Uy tín cuối game.
- Nợ còn lại.
- Số thành tựu đã mở khóa.

Tất cả số liệu phải lấy từ tiến trình thực tế của người chơi.

Các nút cuối game:

- Xem lại thành tựu.
- Xem thống kê hành trình.
- Chơi lại từ đầu.
- Về menu chính.

Save đã hoàn thành chỉ cho phép xem lại kết quả hoặc cinematic, không tiếp tục kinh doanh.

Không kích hoạt cinematic nhiều lần ngoài thao tác xem lại của người chơi.

## 21. Hệ thống thất bại và phá sản

Tạo điều kiện thất bại hợp lý.

Khi người chơi không đủ tiền trả nợ, tiền thuê hoặc chi phí vận hành:

- Hiển thị cảnh báo tài chính.
- Cho thời gian gia hạn.
- Cho phép thanh lý hàng tồn kho.
- Cho phép bán nội thất.
- Cho phép cắt giảm nhân viên.
- Cho phép thu hẹp hoạt động kinh doanh.

Không Game Over ngay khi tiền mặt bằng 0.

Chỉ kích hoạt Game Over khi hết thời gian gia hạn, không thể thanh toán nghĩa vụ bắt buộc và không còn khả năng khôi phục tài chính theo quy tắc game.

Tạo màn hình thất bại hiển thị nguyên nhân, thống kê và lựa chọn tải bản lưu hoặc chơi lại.

## 22. Cải thiện đồ họa cửa hàng

Dựa trên các ảnh gameplay hiện tại, sửa toàn bộ vấn đề về chữ và ánh sáng.

- Giảm số lượng chữ và biển hiệu.
- Xóa chữ trang trí dư thừa.
- Không để chữ lơ lửng.
- Không để chữ xuyên qua vật thể.
- Không để chữ bị ngược.
- Không để biển hiệu chồng chéo.
- Chỉ giữ biển hiệu TECH STORE và biển chỉ dẫn cần thiết.
- Sử dụng font chữ đồng nhất.
- Tăng độ sáng tổng thể vừa phải.
- Sử dụng trắng, xám sáng, xanh navy và cyan làm điểm nhấn.
- Tạo sàn gạch hoặc vật liệu đá hiện đại.
- Cải thiện ánh sáng tự nhiên từ cửa kính.
- Bổ sung ánh sáng khu trưng bày và kho hàng.
- Hạn chế Bloom và hiệu ứng phát sáng quá mạnh.
- Sửa hiện tượng Z-fighting trên sàn.
- Kiểm tra các Mesh và bề mặt bị chồng lên nhau.
- Cải thiện vật liệu, bóng đổ và Reflection.

Cửa hàng Level 1 phải đơn giản, phù hợp với người mới khởi nghiệp.

Càng nâng cấp thì cửa hàng càng rộng, sáng, đẹp và chuyên nghiệp.

Level 5 phải thể hiện rõ thành quả phát triển của người chơi.

## 23. Khu phố bên ngoài cửa hàng

Tạo khu phố nhỏ hoàn chỉnh thay vì chỉ có cửa hàng nằm giữa khoảng không trống.

Bổ sung:

- Đường nhựa hai chiều.
- Vạch kẻ đường.
- Vỉa hè.
- Vạch sang đường.
- Bãi đỗ xe.
- Đèn đường.
- Cây xanh.
- Ghế công cộng.
- Thùng rác.
- Biển báo giao thông.
- Xe ô tô đỗ ven đường.
- Nhà ở.
- Các cửa hàng đối diện.
- Quán cà phê.
- Cửa hàng tiện lợi.
- Các tòa nhà từ 2 đến 4 tầng.
- NPC đi bộ.

Các công trình đối diện phải có mặt tiền, cửa kính, cửa sổ, mái và vật liệu phù hợp.

Không cần tạo nội thất cho những công trình không liên quan đến gameplay.

Cho phép người chơi đi ra ngoài cửa hàng, đến khu nhận hàng, vỉa hè và bãi đỗ xe.

Tạo ranh giới tự nhiên, Collider đầy đủ và không cho người chơi rơi khỏi map.

Không cần xây dựng cả thành phố. Ưu tiên một khu phố nhỏ có chất lượng hình ảnh tốt và hiệu năng ổn định.

## 24. Mini Map

Tạo Mini Map ở góc trên bên phải.

Hiển thị:

- Vị trí người chơi.
- Hướng nhìn.
- Cửa hàng.
- Đường phố.
- Khu nhận hàng.
- Kho hàng.
- Quầy thanh toán.
- Khu sửa chữa.
- Cửa ra vào.

Mini Map cập nhật theo thời gian thực.

Nhấn M để mở hoặc đóng bản đồ lớn.

Sử dụng camera Orthographic hoặc giải pháp bản đồ 2D phù hợp.

Tối ưu Layer, Render Texture và tần suất cập nhật.

Không để Mini Map che khuất HUD.

## 25. Điều khiển nhân vật

Giữ góc nhìn FPS.

Điều khiển đề xuất:

- WASD: di chuyển.
- Chuột: xoay góc nhìn.
- Shift: chạy.
- Space: nhảy.
- Ctrl: ngồi.
- E: tương tác.
- B: Build Mode.
- M: bản đồ.
- Tab: nhiệm vụ hoặc quản lý nhanh.
- Esc: tạm dừng.

Kiểm tra xung đột phím giữa gameplay, UI, Build Mode và các minigame.

Khi mở giao diện quản lý, phải khóa điều khiển góc nhìn và hiển thị con trỏ chuột phù hợp.

Sửa lỗi Camera xuyên tường, xuyên sàn hoặc xuyên vật thể.

## 26. HUD và UI/UX

Thiết kế HUD tối giản, hiện đại và dễ nhìn.

HUD chỉ hiển thị:

- Tiền hiện tại.
- Ngày và giờ.
- Trạng thái mở cửa.
- Nhiệm vụ hiện tại.
- Mini Map.
- Tâm ngắm.
- Hướng dẫn tương tác theo ngữ cảnh.

Không hiển thị quá nhiều chữ và số liệu trên màn hình.

Chuyển thông tin tồn kho, tài chính, nhân viên và báo cáo chi tiết vào máy tính quản lý.

Sử dụng TextMeshPro, Canvas Scaler và bố cục thích ứng với nhiều độ phân giải.

Thống nhất ngôn ngữ tiếng Việt có dấu.

Tạo thông báo ngắn khi nhận hàng, hoàn thành giao dịch, mở khóa thành tựu hoặc có vấn đề tài chính.

## 27. Âm thanh

Bổ sung âm thanh phù hợp:

- Bước chân.
- Mở cửa.
- Nhấc và đặt thùng hàng.
- Quét mã sản phẩm.
- Thanh toán.
- Thao tác sửa chữa.
- Môi trường đường phố.
- Xe giao hàng.
- Nhạc nền cửa hàng.
- Âm thanh mở khóa thành tựu.
- Nhạc cinematic kết thúc.

Sử dụng tài nguyên hợp lệ, không phụ thuộc dịch vụ trả phí.

Cho phép điều chỉnh âm lượng.

## 28. Save và Load Game

Tạo hệ thống lưu game hoàn chỉnh.

Lưu:

- Tiền.
- Khoản vay.
- Ngày giờ.
- Cấp độ cửa hàng.
- Quyền sở hữu mặt bằng.
- Hàng tồn kho.
- Sản phẩm trên kệ.
- Đơn hàng đang vận chuyển.
- Thùng hàng.
- Thiết bị cũ.
- Tình trạng sửa chữa.
- Nội thất và vị trí.
- Nhân viên.
- Uy tín.
- Nhiệm vụ.
- Thành tựu.
- Lịch sử tài chính.
- Vị trí người chơi.
- Tiến độ mục tiêu phá đảo.
- Trạng thái GameCompleted.
- Thống kê cuối game.

Có Auto Save cuối ngày và Manual Save.

Sử dụng ID ổn định và Save Schema có phiên bản.

Không để việc lưu và tải gây nhân bản hàng hóa, cộng tiền sai hoặc mở khóa thành tựu nhiều lần.

Không ghi đè bản lưu cũ khi New Game nếu người chơi chưa xác nhận.

## 29. Kiến trúc mã nguồn

Tổ chức mã nguồn theo các module phù hợp:

- GameManager.
- PlayerController.
- InteractionSystem.
- EconomyManager.
- LoanSystem.
- TimeManager.
- ProductDatabase.
- InventorySystem.
- SupplierSystem.
- DeliverySystem.
- BoxInteractionSystem.
- ShelfSystem.
- CustomerAI.
- CheckoutSystem.
- UsedProductSystem.
- RepairSystem.
- PCAssemblySystem.
- FurniturePlacementSystem.
- EmployeeSystem.
- StoreUpgradeSystem.
- ReputationSystem.
- QuestSystem.
- AchievementSystem.
- GameCompletionSystem.
- BankruptcySystem.
- SaveSystem.
- MinimapSystem.
- CinematicSystem.
- UIManager.
- GameBalanceConfig.

Tên module chỉ là đề xuất. Tận dụng các hệ thống tương đương đã tồn tại.

Không tạo nhiều nguồn dữ liệu tiền hoặc tồn kho hoạt động song song.

Sử dụng cấu hình tập trung cho các thông số kinh tế, cấp độ, giá nâng cấp, thành tựu và điều kiện phá đảo.

## 30. Tối ưu và sửa lỗi

- Giữ Unity 6.3 LTS.
- Giữ DirectX 11.
- Không tự ý thay đổi Render Pipeline.
- Kiểm tra lỗi Unity Editor crash đã gặp trước đây.
- Kiểm tra LightingData không tương thích.
- Kiểm tra Missing Scripts.
- Kiểm tra Missing References.
- Kiểm tra NullReferenceException.
- Kiểm tra lỗi Compile và Runtime.
- Kiểm tra Collider, Rigidbody, Camera và NavMesh.
- Sử dụng Prefab, Material dùng chung, Static Batching, GPU Instancing và LOD khi phù hợp.
- Hạn chế đèn realtime và GameObject không cần thiết.
- Tối ưu môi trường bên ngoài và Mini Map.
- Không phụ thuộc Unity AI Subscription.
- Hướng tới 60 FPS ở 1080p trên máy phù hợp và đo thực tế trước khi xác nhận.

## 31. Thứ tự triển khai

### Phase 1 – Gameplay cốt lõi

- Main Menu.
- New Game.
- Cốt truyện khởi nghiệp.
- Cửa hàng Level 1.
- Vay vốn và thuê mặt bằng.
- Nhập hàng.
- Nhận hàng.
- Bê thùng.
- Xếp sản phẩm lên kệ.
- NPC khách hàng.
- Thanh toán trực tiếp.

Phải hoàn thành một vòng lặp kinh doanh thực tế trước khi chuyển Phase 2.

### Phase 2 – Gameplay nâng cao

- Thu mua đồ cũ.
- Kiểm tra thiết bị.
- Sửa chữa.
- Bán thiết bị cũ.
- Lắp ráp PC.
- Build Mode.
- Tự do bố trí nội thất.

### Phase 3 – Phát triển doanh nghiệp

- Thuê nhân viên.
- Quản lý nhân viên.
- Tài chính.
- Trả nợ.
- Ngày làm việc.
- Uy tín.
- Nhiệm vụ.
- Nâng cấp Level 1 đến Level 5.
- Mua mặt bằng.
- Save và Load Game.

### Phase 4 – Mục tiêu và kết thúc game

- Achievement System.
- Theo dõi tiến độ phá đảo.
- Thành tựu HUYỀN THOẠI CÔNG NGHỆ.
- GameCompletionSystem.
- BankruptcySystem.
- Cinematic mở đầu.
- Cinematic kết thúc.
- Victory Screen.
- Game Over Screen.
- Trạng thái hoàn thành game.

### Phase 5 – Hoàn thiện sản phẩm

- Cải thiện đồ họa.
- Sửa biển hiệu và chữ.
- Sửa thùng hàng.
- Xây dựng khu phố.
- Mini Map.
- UI/UX.
- Âm thanh.
- Tối ưu hiệu năng.
- Kiểm thử toàn diện.
- Build Windows x64.

Thực hiện lần lượt các Phase trong cùng một yêu cầu triển khai.

Tạo checkpoint Git sau mỗi Phase hoàn thành.

Không dừng lại chỉ để hỏi người dùng có muốn tiếp tục Phase tiếp theo hay không, trừ khi gặp trở ngại thực sự cần quyết định hoặc quyền truy cập.

Nếu giới hạn môi trường hoặc phiên làm việc khiến không thể hoàn thành toàn bộ, ghi lại tiến trình chi tiết để có thể tiếp tục chính xác.

## 32. Tiêu chí nghiệm thu

Game chỉ được xem là hoàn chỉnh khi kiểm chứng được:

1. New Game bắt đầu đúng tại cửa hàng nhỏ.
2. Người chơi vay vốn và thuê mặt bằng.
3. Người chơi đặt hàng từ nhà cung cấp.
4. Hàng xuất hiện tại khu nhận hàng.
5. Người chơi tự bê thùng và xếp hàng.
6. NPC đi vào cửa hàng và chọn sản phẩm.
7. Người chơi trực tiếp thanh toán.
8. Tiền, doanh thu và tồn kho chính xác.
9. NPC mang thiết bị cũ đến bán.
10. Người chơi thương lượng và thu mua.
11. Người chơi sửa chữa và bán lại thiết bị.
12. Người chơi lắp ráp và bán PC.
13. Người chơi tự bố trí nội thất.
14. Người chơi được quyền thuê hoặc không thuê nhân viên.
15. Nhân viên thực hiện đúng công việc.
16. Người chơi nâng cấp từ Level 1 đến Level 5.
17. Người chơi trả nợ và mua mặt bằng.
18. Save và Load bảo toàn toàn bộ tiến trình.
19. Mini Map hoạt động.
20. Khu phố có đường sá và các công trình đối diện.
21. Chữ, biển hiệu và thùng hàng không còn lỗi hiển thị nghiêm trọng.
22. Điều kiện phá đảo được theo dõi chính xác.
23. Thiếu một điều kiện thì chưa được phá đảo.
24. Đủ toàn bộ điều kiện thì kích hoạt thành tựu cuối cùng.
25. Cinematic và Victory Screen hoạt động.
26. Game kết thúc chính thức, không tiếp tục kinh doanh vô hạn.
27. Game Over hoạt động đúng khi phá sản.
28. Không có lỗi Compile hoặc Runtime nghiêm trọng trong các kịch bản đã kiểm thử.

Tạo công cụ kiểm thử dành riêng cho Developer để kiểm tra các cấp độ, điều kiện thành tựu và kết thúc game mà không cần chơi hàng trăm ngày.

Công cụ debug không được xuất hiện trong bản build chính thức.

## 33. Bàn giao

Sau khi hoàn thành:

- Lưu toàn bộ Scene, Prefab, Material và Scripts.
- Cấu hình đúng Scene khởi động trong Build Profiles.
- Chạy EditMode Tests và PlayMode Tests nếu môi trường hỗ trợ.
- Kiểm thử vòng lặp gameplay thực tế.
- Kiểm thử điều kiện phá đảo.
- Kiểm thử lưu và tải.
- Build Windows x64 nếu có thể.
- Cập nhật README.md.
- Tạo DEVELOPMENT_STATUS.md.
- Tạo TEST_REPORT.md.
- Tạo GAME_DESIGN.md.
- Tạo GAME_BALANCE.md.
- Cung cấp danh sách file đã thay đổi.
- Cung cấp đường dẫn Scene chính.
- Cung cấp đường dẫn bản build.
- Cung cấp ảnh gameplay thực tế nếu có thể.
- Ghi rõ những chức năng chưa hoàn thành hoặc chưa được kiểm chứng.

Không chỉ tạo code mà chưa gắn Components hoặc chưa thực thi Editor Script.

Không tạo giao diện minh họa không hoạt động.

Không báo cáo số liệu kiểm thử giả.

Không yêu cầu người dùng kéo thả thủ công hàng loạt đối tượng.

Mục tiêu cuối cùng:

Tech Store Simulator phải là một game có hành trình hoàn chỉnh, từ sinh viên mới tốt nghiệp vay vốn khởi nghiệp, tự điều hành cửa hàng nhỏ, nhập hàng, sửa chữa, kinh doanh, tự thiết kế nội thất, tùy chọn thuê nhân viên, mở rộng cửa hàng, trả hết nợ, sở hữu mặt bằng và đạt đến showroom công nghệ cấp độ tối đa.

Khi đạt đủ các điều kiện thành tựu cuối cùng, người chơi chính thức phá đảo game và kết thúc hành trình.

Hãy bắt đầu phân tích project hiện tại và triển khai trực tiếp ngay bây giờ.

## Bổ sung bắt buộc — Furniture Shop (yêu cầu tích hợp tiếp theo)

Tích hợp trực tiếp vào game hiện tại; không xây dựng lại game và không làm mất các chức năng đã có.

- Cửa hàng nội thất trực tuyến truy cập từ máy tính quản lý: bàn, ghế, kệ hàng, tủ kính, quầy thanh toán, máy tính, bàn sửa chữa, dụng cụ kỹ thuật, đèn, cây và đồ trang trí.
- Mỗi mặt hàng có tên, ảnh, giá, kích thước, công dụng, cấp mở khóa và prefab. Tất cả giá và điều kiện mở khóa chỉnh trong GameBalanceConfig.
- Xác nhận mua trừ tiền từ tài khoản hiện có; thiếu tiền phải từ chối. Không tạo ví hay dịch vụ dữ liệu trùng lặp.
- Giao kiện tới khu nhận hàng; người chơi trực tiếp mang kiện vào cửa hàng, mở kiện và lắp qua Build Mode.
- Chỉ đặt đồ đã sở hữu. Di chuyển, xoay và sắp xếp đồ sở hữu miễn phí; kiểm tra collider, cửa, lối đi và NavMesh.
- Thu hồi vào kho hoặc bán lại mặc định 60% giá mua ban đầu; mỗi ID chỉ được bán một lần, không hoàn tiền lặp.
- Máy tính, quầy thanh toán, bàn bảo trì và dụng cụ phải có chức năng thực tế. Phạm vi bảo trì nội thất không thay thế yêu cầu hệ thống sửa chữa thiết bị khách hàng trong phần phát triển đầy đủ.
- Đồ cao cấp khóa theo cấp cửa hàng. Đồ trang trí tăng nhẹ hài lòng/uy tín có giới hạn; không cộng thưởng vĩnh viễn khi đặt/thu hồi liên tục.
- Lưu toàn bộ quyền sở hữu, trạng thái kiện/kho/đã đặt/đã bán, vị trí, góc xoay và tình trạng thiết bị trong Save Game hiện có. Nâng schema có tương thích bản lưu cũ.
- Tích hợp chi phí nội thất vào tài chính; kiểm thử thiếu tiền, khóa cấp, nhận hàng, vị trí đặt, di chuyển miễn phí, bán lại, lưu/tải, chống nhân bản và hồi quy gameplay.
- Thực thi Editor Script nếu dùng, lưu Scene chính Assets/Scenes/TechStore.unity, chạy Unity 6000.3.29f1 DirectX 11, Play Mode và Windows x64 nếu hỗ trợ. Báo cáo đúng bằng chứng và hạn chế; không push/merge hay xóa backup.
