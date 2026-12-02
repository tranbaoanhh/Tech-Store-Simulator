using System;
using System.Collections.Generic;

namespace TechStoreSimulator
{
    /// <summary>Vietnamese player-facing labels and notices for the current game.</summary>
    public static class GameLanguage
    {
        static readonly Dictionary<string,string> products=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase)
        {
            ["mouse"]="Chuột chơi game",["keyboard"]="Bàn phím chơi game",["ssd"]="Ổ SSD 1 TB",["ram"]="RAM DDR4 16 GB",
            ["monitor"]="Màn hình chơi game",["laptop"]="Máy tính xách tay",["cpu"]="Bộ xử lý CPU",["gpu"]="Card đồ họa",
            ["mainboard"]="Bo mạch chủ",["psu"]="Bộ nguồn",["pc"]="Máy tính hoàn chỉnh",["accessory"]="Phụ kiện",
            ["headset"]="Tai nghe chơi game",["case"]="Vỏ máy tính",["fan"]="Quạt tản nhiệt"
        };
        static readonly Dictionary<string,string> furniture=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase)
        {
            ["table"]="Bàn làm việc",["chair"]="Ghế văn phòng",["small_shelf"]="Kệ trưng bày nhỏ",["shelf"]="Kệ trưng bày lớn",
            ["cabinet"]="Tủ kính trưng bày",["checkout"]="Quầy thanh toán",["computer"]="Máy tính quản lý",
            ["repair"]="Bàn bảo trì",["tools"]="Xe dụng cụ",["lamp"]="Đèn đứng",["plant"]="Cây trang trí",
            ["decor"]="Đồ trang trí",["premium"]="Tủ trưng bày cao cấp",["assembly_table"]="Bàn lắp ráp PC",
            ["storage_rack"]="Kệ kho lớn",["led_sign"]="Biển hiệu đèn LED"
        };
        static readonly (string from,string to)[] phrases=
        {
            ("TECH STORE SIMULATOR","MÔ PHỎNG CỬA HÀNG CÔNG NGHỆ"),("TECH STORE - INVENTORY","KHO HÀNG CỬA HÀNG"),("TECH STORE /","CỬA HÀNG /"),
            ("FURNITURE SHOP","CỬA HÀNG NỘI THẤT"),("OWNED FURNITURE","NỘI THẤT ĐÃ SỞ HỮU"),("STORE MANAGEMENT","QUẢN LÝ CỬA HÀNG"),
            ("SUPPLIER / Stock your next sale","NHÀ CUNG CẤP / Nhập hàng để bán"),("FURNITURE / Design your store","NỘI THẤT / Sắp xếp cửa hàng"),
            ("GETTING STARTED","BẮT ĐẦU"),("CUSTOMER REQUIREMENTS","YÊU CẦU CỦA KHÁCH"),("YOUR CART","GIỎ HÀNG"),
            ("From Graduate to Tech Entrepreneur","Từ sinh viên đến chủ cửa hàng công nghệ"),("Build and operate your technology store.","Xây dựng và vận hành cửa hàng công nghệ."),
            ("Start Game / Visit Bank","Bắt đầu / Đến ngân hàng"),("Accept / Skip Tutorial","Đồng ý / Bỏ qua hướng dẫn"),("Accept Loan and Lease","Nhận khoản vay và trả tiền thuê"),
            ("Only valid completed transactions update stock and revenue. Serve customers manually.","Chỉ giao dịch hợp lệ mới cập nhật hàng tồn và doanh thu. Bạn tự phục vụ khách."),
            ("No customer at checkout.","Chưa có khách tại quầy thanh toán."),("Maximum store level reached.","Cửa hàng đã đạt cấp tối đa."),
            ("Gaming Mouse","Chuột chơi game"),("Gaming Keyboard","Bàn phím chơi game"),("SSD 1 TB","Ổ SSD 1 TB"),("RAM 16 GB","RAM 16 GB"),
            ("144 Hz Monitor","Màn hình 144 Hz"),("Laptop","Máy tính xách tay"),("GPU","Card đồ họa"),
            ("Mainboard","Bo mạch chủ"),("Power Supply","Bộ nguồn"),("Complete PC","Máy tính hoàn chỉnh"),("Accessories","Phụ kiện"),
            ("Mouse","Chuột"),("Keyboard","Bàn phím"),("STOCKROOM","KHO HÀNG"),("DAILY MARKET","CHỢ MỖI NGÀY"),
            ("ACCESSORIES","PHỤ KIỆN"),("NORTH CAFE","QUÁN CÀ PHÊ PHÍA BẮC"),("RECEIVING","NHẬN HÀNG"),
            ("POWER SUPPLY","BỘ NGUỒN"),("GAMING HEADSET","TAI NGHE CHƠI GAME"),("CHECKOUT","THANH TOÁN"),
            ("MOTHERBOARD","BO MẠCH CHỦ"),("GAMING MONITOR","MÀN HÌNH CHƠI GAME"),("COMPLETE PC","MÁY TÍNH HOÀN CHỈNH"),
            ("PC LAB","KHU LẮP PC"),("HOME & LIVING","NHÀ & ĐỜI SỐNG"),("PC CASE","VỎ MÁY TÍNH"),
            ("COOLING FAN","QUẠT TẢN NHIỆT"),("PERIPHERALS","THIẾT BỊ NGOẠI VI"),("COMPONENTS","LINH KIỆN"),
            ("16 GB DDR4 RAM","RAM DDR4 16 GB"),("OPEN / CLOSE","MỞ / ĐÓNG"),("GRAPHICS CARD","CARD ĐỒ HỌA"),
            ("Pick Up Box","Nhặt thùng hàng"),("Checkout","Thanh toán"),("Move Counter","Di chuyển quầy"),
            ("Bank / Startup Funding","Ngân hàng / Vay khởi nghiệp"),("Store Computer","Máy tính quản lý"),("Stock Shelf","Xếp hàng lên kệ"),
            ("Pick Up Delivery","Nhận hàng giao"),("Open / Close Store","Mở / Đóng cửa hàng"),("Recycle Empty Box","Tái chế thùng rỗng"),
            ("Maintenance Station","Bàn bảo trì"),("Your sale price (VND)","Giá bán của bạn (VND)"),
            ("Supplier:","Giá nhập:"),("Gross margin per item:","Lãi gộp mỗi món:"),("in cart","trong giỏ"),("Shelf ","Trên kệ "),
            ("Items  ","Tiền hàng  "),("Shipping  ","Phí giao  "),("TOTAL  ","TỔNG CỘNG  "),("Wallet  ","Tiền trong ví  "),
            ("FURNITURE SHOP","CỬA HÀNG NỘI THẤT"),("Wallet ","Tiền trong ví "),("Assets ","Giá trị nội thất "),("Spent ","Đã chi "),
            ("Resale ","Bán lại "),("Comfort +","Thoải mái +"),(" (maximum "," (tối đa "),(") • Reputation ",") • Danh tiếng "),
            ("Level ","Cấp "),("Shipping ","Phí giao "),("original price","giá gốc"),("Condition ","Tình trạng "),
            ("Under maintenance","Đang bảo trì"),("Maintain (stand near maintenance desk)","Bảo trì (đứng cạnh bàn bảo trì)"),
            ("Buy","Mua"),("Locked","Chưa mở khóa"),("Install","Lắp đặt"),("Move / Rotate","Di chuyển / Xoay"),
            ("Return to Storage","Cất vào kho"),("CONFIRM SALE","XÁC NHẬN BÁN"),("Page ","Trang "),
            ("No furniture owned. Buy items through the computer and collect the delivery.","Bạn chưa sở hữu nội thất. Hãy mua bằng máy tính rồi nhận kiện hàng."),
            ("Valid build! Total price: ","Lắp ráp hợp lệ! Tổng giá trị: "),("Invalid build: ","Lắp ráp chưa hợp lệ: "),
            ("ESC: Pause / Help","ESC: Tạm dừng / Hướng dẫn"),("Full Map","Bản đồ toàn khu"),
            ("Customer ","Khách hàng "),("Walk to the BANK desk outside the store to apply for startup funding.","Đến quầy ngân hàng bên ngoài cửa hàng để đăng ký vay vốn khởi nghiệp."),
            ("Visit the BANK desk in person to accept funding.","Hãy đến trực tiếp quầy ngân hàng để nhận khoản vay."),
            ("Bank funding accepted. Order products at the store computer.","Đã nhận khoản vay. Hãy đặt hàng trên máy tính trong cửa hàng."),
            ("Your furniture delivery has arrived beside the store.","Đồ nội thất đã được giao bên cạnh cửa hàng."),("Furniture maintenance completed.","Đã hoàn tất bảo trì nội thất."),
            ("Invalid furniture cart.","Giỏ nội thất không hợp lệ."),("Delivery area is full. Clear packages before ordering.","Khu nhận hàng đã đầy. Hãy dọn kiện hàng trước khi đặt tiếp."),
            ("Insufficient funds for furniture and shipping.","Không đủ tiền mua nội thất và trả phí giao hàng."),
            ("Furniture order confirmed. Collect your boxes at Receiving.","Đã xác nhận đơn nội thất. Hãy nhận kiện hàng tại khu giao nhận."),
            ("Furniture package picked up. See Controls for unpack and place keys.","Đã nhặt kiện nội thất. Xem mục Điều khiển để biết phím mở kiện và đặt đồ."),
            ("Pick Up Furniture Box First","Hãy nhặt kiện nội thất trước."),("Furniture unpacked. Close the store and use Owned Furniture to place it.","Đã mở kiện nội thất. Đóng cửa hàng rồi vào mục Nội thất đã sở hữu để đặt đồ."),
            ("No valid floor for this furniture box.","Không thể đặt kiện nội thất tại vị trí sàn này."),("Keep the entrance clear.","Hãy để lối vào thông thoáng."),
            ("Furniture box placement is blocked.","Vị trí đặt kiện nội thất đang bị chắn."),("Furniture box dropped. [E] Pick Up Furniture Box","Đã đặt kiện nội thất xuống. [E] Nhặt kiện."),
            ("Move shelf: aim at an open floor spot, R to rotate, left click to place, right click to cancel.","Di chuyển kệ: ngắm vào vị trí sàn trống, nhấn R để xoay, chuột trái để đặt, chuột phải để hủy."),
            ("Shelf placed.","Đã đặt kệ."),("Move checkout: aim at an open floor spot, R to rotate, left click to place, right click to cancel.","Di chuyển quầy: ngắm vào vị trí sàn trống, nhấn R để xoay, chuột trái để đặt, chuột phải để hủy."),
            ("Checkout counter moved.","Đã di chuyển quầy thanh toán."),("BUILD / Aim at the floor. Use the rotate key, Left Mouse Button to place, Right Mouse Button to cancel.","XÂY DỰNG / Ngắm xuống sàn. Dùng phím xoay, chuột trái để đặt, chuột phải để hủy."),
            ("This shelf holds up to ","Kệ này chứa tối đa "),(" mixed products. Pick up a delivery box and stock any product on any shelf."," sản phẩm khác loại. Nhặt thùng hàng rồi xếp sản phẩm lên bất kỳ kệ nào."),
            ("This is ","Bây giờ là "),(". The store is closed for today; serve the remaining customers, then end the day.",". Cửa hàng đã đến giờ đóng cửa; phục vụ hết khách rồi kết thúc ngày."),
            ("Your delivery has arrived beside the store.","Đơn hàng đã được giao bên cạnh cửa hàng."),
            ("Delivery area is full. Clear existing packages before ordering.","Khu nhận hàng đã đầy. Hãy dọn các kiện hàng trước khi đặt tiếp."),
            ("Supplier order placed.","Đã đặt hàng từ nhà cung cấp."),("Insufficient funds for this order.","Không đủ tiền để đặt đơn hàng này."),
            ("Order dispatched. Products must be delivered and stocked before sale.","Đơn hàng đã được gửi đi. Cần nhận và xếp sản phẩm lên kệ trước khi bán."),
            ("Cannot set this product price.","Không thể đặt giá cho sản phẩm này."),("Finish the current checkout before changing sale prices.","Hãy hoàn tất giao dịch hiện tại trước khi đổi giá bán."),
            ("Could not update the product price.","Không thể cập nhật giá sản phẩm."),(" sale price set to "," đã đặt giá bán là "),
            ("Start a campaign before expanding the store.","Hãy bắt đầu chiến dịch trước khi mở rộng cửa hàng."),("Your shop is already at its maximum size.","Cửa hàng đã đạt kích thước tối đa."),
            ("Not enough money for the store expansion (","Không đủ tiền để mở rộng cửa hàng (") ,("Store opened. Customers will arrive gradually.","Cửa hàng đã mở. Khách sẽ đến dần dần."),
            ("Store closed. Serve remaining customers before ending the day.","Cửa hàng đã đóng. Hãy phục vụ hết khách trước khi kết thúc ngày."),
            ("Customer left the queue. No transaction recorded.","Khách đã rời hàng chờ. Không ghi nhận giao dịch."),("Incorrect change. Transaction not recorded.","Tiền thừa chưa đúng. Không ghi nhận giao dịch."),
            ("Checkout completed:","Đã thanh toán: "),("Close the store and wait for all customers to leave.","Hãy đóng cửa và đợi tất cả khách rời đi."),
            ("Insufficient funds for operating costs. Earn more before ending the day.","Không đủ tiền trả chi phí vận hành. Hãy kiếm thêm trước khi kết thúc ngày."),
            ("Only empty boxes can be recycled.","Chỉ có thể tái chế thùng rỗng."),("Empty box recycled.","Đã tái chế thùng rỗng."),
            ("Box picked up. [F] Open Box | [G] Drop Box","Đã nhặt thùng. [F] Mở thùng | [G] Đặt thùng xuống"),
            ("Pick Up Box First","Hãy nhặt thùng hàng trước."),("Box Already Open","Thùng hàng đã được mở."),
            ("No valid surface to drop the box.","Không thể đặt thùng lên bề mặt này."),("Keep the store entrance clear.","Hãy để lối vào cửa hàng thông thoáng."),
            ("The placement location is blocked.","Vị trí này đang bị chắn."),("Box placed. [E] Pick Up Box","Đã đặt thùng xuống. [E] Nhặt thùng"),
            ("Invalid furniture cart.","Giỏ nội thất không hợp lệ."),("Insufficient funds for furniture and shipping.","Không đủ tiền mua nội thất và trả phí giao hàng."),
            ("Furniture unpacked. Close the store and use Owned Furniture to place it.","Đã mở kiện nội thất. Đóng cửa hàng rồi vào mục Nội thất đã sở hữu để đặt đồ."),
            ("No valid floor for this furniture box.","Không thể đặt kiện nội thất tại vị trí sàn này."),("Furniture box placement is blocked.","Vị trí đặt kiện nội thất đang bị chắn."),
            ("Furniture box dropped. [E] Pick Up Furniture Box","Đã đặt kiện nội thất xuống. [E] Nhấn E để nhặt."),
            ("Furniture box placement is blocked.","Vị trí đặt kiện nội thất đang bị chắn."),
            ("Cannot buy: check cash, required store level and delivery space.","Không mua được: hãy kiểm tra tiền, cấp cửa hàng và chỗ nhận hàng."),
            ("Cannot buy: check money, price and stock.","Không mua được: hãy kiểm tra tiền, giá và hàng tồn."),
            ("Insufficient funds or invalid cost.","Không đủ tiền hoặc chi phí không hợp lệ."),("Sales service is not ready.","Hệ thống bán hàng chưa sẵn sàng."),
            ("The store has reached closing time (","Đã đến giờ đóng cửa (") ,("). End the day to open again tomorrow.","). Kết thúc ngày để mở cửa lại vào ngày mai."),
            ("New store level! ","Cửa hàng vừa lên cấp! "),("Customer left the queue. No transaction recorded.","Khách đã rời hàng chờ. Không ghi nhận giao dịch."),
            (" is browsing "," đang xem "),(" is taking a product to checkout."," đang mang sản phẩm đến quầy thanh toán."),
            (" bought "," đã mua "),(" successfully: "," thành công: "),(" could not buy: "," không mua được: "),
            ("Not stocked:","Chưa đủ hàng:"),("Shelf display / Serve customers at checkout","Trưng bày hàng trên kệ / Phục vụ khách tại quầy thanh toán"),
            ("Incorrect change. Transaction not recorded.","Tiền thừa chưa đúng. Không ghi nhận giao dịch."),
            ("Close the store and wait for all customers to leave.","Hãy đóng cửa và đợi tất cả khách rời đi."),
            ("Insufficient funds for operating costs. Earn more before ending the day.","Không đủ tiền trả chi phí vận hành. Hãy kiếm thêm trước khi kết thúc ngày."),
            ("Only empty boxes can be recycled.","Chỉ có thể tái chế thùng rỗng."),("Empty box recycled.","Đã tái chế thùng rỗng."),
            ("Invalid or unavailable sale.","Giao dịch không hợp lệ hoặc sản phẩm không có sẵn."),("Customer could not buy:","Khách không mua được:"),
            ("Maximum expansion level reached","Cửa hàng đã mở rộng tối đa"),("In transit","Đang vận chuyển"),("Delivered","Đã giao"),
            ("In stock","Còn hàng"),("Out of stock","Hết hàng"),("Under maintenance","Đang bảo trì"),("Delivered package","Kiện hàng đã giao"),
            ("Fixed checkout counter","Quầy thanh toán cố định"),("Access store management","Dùng để quản lý cửa hàng"),
            ("Compact three-tier shelf; holds up to 12 mixed products","Kệ nhỏ 3 tầng, chứa tối đa 12 sản phẩm khác loại"),
            ("Large four-tier shelf; holds up to 24 mixed products","Kệ lớn 4 tầng, chứa tối đa 24 sản phẩm khác loại"),
            ("Large four-tier rack; holds up to 24 mixed products","Kệ kho lớn 4 tầng, chứa tối đa 24 sản phẩm khác loại"),
            ("Large glass cabinet; holds up to 24 mixed products","Tủ kính lớn, chứa tối đa 24 sản phẩm khác loại"),
            ("Freestanding illuminated TECH STORE sign","Biển hiệu cửa hàng có đèn"),("Press E to assemble and validate a PC","Nhấn E để lắp và kiểm tra PC"),
            ("Press E to activate while the store is closed","Nhấn E để kích hoạt khi cửa hàng đóng cửa"),("Work surface","Bàn làm việc"),
            ("Office furniture","Nội thất văn phòng"),("Open management and online shop","Mở quản lý và cửa hàng trực tuyến"),
            ("Repair computer and checkout wear","Sửa máy tính và quầy thanh toán"),("Reduce maintenance cost and time by 50%","Giảm 50% chi phí và thời gian bảo trì"),
            ("Neutral lighting","Ánh sáng trung tính"),("Furnish and decorate your store","Trang trí và sắp xếp cửa hàng"),
            ("Display","Trưng bày"),("Workspace","Khu làm việc"),("Operations","Vận hành"),("Decor","Trang trí"),("All","Tất cả"),
            ("Close","Đóng"),("Catalog","Danh mục"),("Owned Furniture","Đồ đã sở hữu"),("Store Reports","Báo cáo cửa hàng"),
            ("Confirm Order","Xác nhận đặt hàng"),("Clear Cart","Xóa giỏ hàng"),("Your sale price (VND)","Giá bán (VND)"),("Gross margin per item:","Lãi gộp mỗi món:"),
            ("Supplier:","Giá nhập:"),("in cart","trong giỏ"),("Shelf ","Trên kệ "),("Items  ","Tiền hàng  "),
            ("Shipping  ","Phí giao  "),("TOTAL  ","TỔNG CỘNG  "),("Wallet  ","Tiền trong ví  "),
            ("Cash:","Tiền mặt:"),("Debt:","Nợ:"),("Day ","Ngày "),(" / Time "," / Giờ "),(" / Store "," / Cửa hàng "),
            ("open / closed","mở / đóng"),(" / Level "," / Cấp "),("Current shop size:","Kích thước cửa hàng:"),("Expansion "," • Cấp mở rộng "),
            ("Invested "," • Đã đầu tư "),("Revenue:","Doanh thu:"),("Cost of goods:","Vốn hàng:"),("Expenses:","Chi phí:"),("Net profit:","Lợi nhuận ròng:"),
            ("Current Objective","Mục tiêu hiện tại"),("Store Level:","Cấp cửa hàng:"),("Customers served:","Khách đã phục vụ:"),("Orders placed:","Đơn hàng đã đặt:"),
            ("Master Volume","Âm lượng tổng"),("Mouse Sensitivity","Độ nhạy chuột"),("Music Volume","Âm lượng nhạc"),("Sound Effects Volume","Âm lượng hiệu ứng"),
            ("Graphics Quality","Chất lượng đồ họa"),("Resolution","Độ phân giải"),("Fullscreen / Windowed","Toàn màn hình / Cửa sổ"),
            ("Low Quality","Chất lượng thấp"),("High Quality","Chất lượng cao"),("Settings apply to audio, mouse sensitivity and graphics quality.","Cài đặt áp dụng cho âm thanh, độ nhạy chuột và đồ họa."),
            ("BANK TELLER","NHÂN VIÊN NGÂN HÀNG"),("BANK / Startup funding","NGÂN HÀNG / Vay khởi nghiệp"),("Startup funding","Vay khởi nghiệp"),
            ("First month lease:","Tiền thuê tháng đầu:"),("Loan:","Khoản vay:"),("First month's rent:","Tiền thuê tháng đầu:"),
            ("Cash tendered:","Tiền khách đưa:"),("Card Payment","Thanh toán thẻ"),("Scanned:","Đã quét:"),("Payment received:","Đã nhận tiền:"),
            ("Product:","Sản phẩm:"),("Total ","Tổng tiền "),("Yes","Rồi"),("No","Chưa"),
            ("Confirm sale:","Xác nhận bán:"),("price ","giá "),("Use the confirmation button below.","Nhấn nút xác nhận bên dưới."),
            ("Resale ","Giá bán lại "),("original price","giá gốc"),("Condition ","Tình trạng "),("Page ","Trang "),
            ("No furniture owned. Buy items through the computer and collect the delivery.","Bạn chưa sở hữu nội thất. Hãy mua bằng máy tính rồi nhận kiện hàng."),
            ("Collect the package at the delivery area, carry it inside and unpack it. See Controls for current keys.","Nhận kiện hàng ở khu giao nhận, mang vào trong rồi mở kiện. Xem mục Điều khiển để biết phím."),
            ("Cannot buy: check cash, required store level and delivery space.","Không mua được: hãy kiểm tra tiền, cấp cửa hàng và chỗ nhận hàng."),
            ("Requires a placed maintenance desk, cash and a worn item.","Cần có bàn bảo trì đã đặt, đủ tiền và món đồ cần sửa."),
            ("Close the store, wait for customers to leave and put down held boxes first.","Hãy đóng cửa, đợi khách rời đi và đặt thùng đang cầm xuống trước."),
            ("Cannot store the active checkout or an item under maintenance.","Không thể cất quầy đang sử dụng hoặc đồ đang bảo trì."),
            ("Cannot buy: check money, price and stock.","Không mua được: hãy kiểm tra tiền, giá và hàng tồn."),("Cannot order stock.","Không thể nhập thêm hàng."),
            ("Insufficient funds or invalid cost.","Không đủ tiền hoặc chi phí không hợp lệ."),("Sales service is not ready.","Hệ thống bán hàng chưa sẵn sàng."),
            ("Enter a whole-number sale price.","Hãy nhập giá bán bằng số nguyên."),("Add products to your cart first.","Hãy thêm sản phẩm vào giỏ trước."),
            ("No customer at checkout.","Chưa có khách tại quầy thanh toán."),("Store expanded to ","Đã mở rộng cửa hàng lên "),
            ("maximum level reached","đã đạt cấp tối đa"),("Next upgrade costs ","Nâng cấp tiếp theo cần "),
            ("SHOP/", "CỬA HÀNG/"),("CHECKOUT","THANH TOÁN"),("OPEN / CLOSE","MỞ / ĐÓNG"),("RECEIVING","KHU NHẬN HÀNG"),
            ("BANK\n[E] Startup Funding","NGÂN HÀNG\n[E] Vay khởi nghiệp"),("BANK\n[E] Startup Funding","NGÂN HÀNG\n[E] Vay khởi nghiệp"),
            ("STOP","DỪNG LẠI"),("NORTH / DISTRICT","BẮC / KHU VỰC"),("OPEN MAP","MỞ BẢN ĐỒ"),("CLOSE MAP","ĐÓNG BẢN ĐỒ"),
            ("T STORE","T CỬA HÀNG"),("E ENTRANCE","E LỐI VÀO"),("W DELIVERY","W KHU GIAO NHẬN"),("$ CHECKOUT","$ QUẦY THU NGÂN"),("P PC LAB","P KHU LẮP PC"),
            ("You are receiving notifications because you were assigned.",""),("BUILD | ","XÂY DỰNG | "),("Rotate","Xoay"),("Left Click: Place","Chuột trái: Đặt"),("Right Click: Cancel","Chuột phải: Hủy"),("ESC: Cancel","ESC: Hủy"),
            ("ESC: Pause / Help","ESC: Tạm dừng / Hướng dẫn"),("Full Map","Bản đồ toàn khu"),("Store Management","Quản lý cửa hàng")
        };

        static GameLanguage()=>Array.Sort(phrases,(left,right)=>right.from.Length.CompareTo(left.from.Length));

        public static string ProductName(string id,string fallback)=>products.TryGetValue(id??"",out var name)?name:fallback;
        public static string FurnitureName(string id,string fallback)=>furniture.TryGetValue(id??"",out var name)?name:fallback;
        public static string CategoryName(string value)=>value=="Components"?"Linh kiện":value=="Peripherals"?"Thiết bị ngoại vi":value=="Computers"?"Máy tính":value=="Display"?"Trưng bày":value=="Workspace"?"Khu làm việc":value=="Operations"?"Vận hành":value=="Decor"?"Trang trí":value;
        public static string StatusName(FurnitureStatus value)=>value==FurnitureStatus.Shipping?"Đang giao":value==FurnitureStatus.Delivered?"Đã giao":value==FurnitureStatus.Stored?"Đang cất":value==FurnitureStatus.Placed?"Đã đặt":"Đã bán";
        public static string Translate(string value)
        {
            if(string.IsNullOrEmpty(value))return value;
            foreach(var pair in phrases)value=value.Replace(pair.from,pair.to);
            return value;
        }
    }
}
