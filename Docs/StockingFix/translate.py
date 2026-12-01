from pathlib import Path
import re,json

# Exact visible phrases only; identifiers, save keys and APIs are preserved.
pairs = '''
THANH TOÁN|CHECKOUT
MỞ / ĐÓNG|OPEN / CLOSE
MỞ CỬA|OPEN STORE
ĐÓNG CỬA|CLOSE STORE
BÀN PHÍM|KEYBOARD
CHUỘT|MOUSE
KỆ HÀNG|DISPLAY SHELF
NHẬP HÀNG|ORDER STOCK
NHẬN HÀNG|RECEIVING
CỬA HÀNG|STORE
CỬA VÀO|ENTRANCE
THU NGÂN|CHECKOUT
BÀN SỬA|REPAIR DESK
KHO HÀNG|INVENTORY
KHO|STOCKROOM
Chuột gaming|Gaming Mouse
Bàn phím gaming|Gaming Keyboard
Màn hình 144 Hz|144 Hz Monitor
Nguồn PSU|Power Supply
PC hoàn chỉnh|Complete PC
Phụ kiện|Accessories
Khách hàng |Customer 
Thùng hàng |Delivery Box 
Tiến trình kinh doanh không hợp lệ.|Invalid business progress.
Thùng hàng không hợp lệ.|Invalid delivery box.
Không đủ tiền hoặc chi phí không hợp lệ.|Insufficient funds or invalid cost.
Đã mua nội thất; kiện hàng đang vận chuyển.|Furniture purchased; package is shipping.
Đã bán lại nội thất.|Furniture resold.
Đã thanh toán bảo trì.|Maintenance paid.
Quyền sở hữu nội thất không hợp lệ.|Invalid furniture ownership.
Không tìm thấy prefab nội thất.|Furniture prefab not found.
Sổ nội thất không hợp lệ.|Invalid furniture ledger.
Mua bàn bảo trì và dụng cụ kỹ thuật trong Furniture Shop.|Buy a maintenance desk and tools in the Furniture Shop.
Lắp ráp PC mở khóa từ cấp 3; chưa triển khai nâng cấp trong checkpoint này.|PC assembly unlocks at level 3; store upgrades are not available yet.
Thiếu tiến trình chiến dịch.|Missing campaign progress.
Số liệu kinh doanh không hợp lệ.|Invalid business figures.
Thiếu dữ liệu chiến dịch.|Missing campaign data.
Thùng hàng thiếu dữ liệu.|Missing delivery box data.
Vị trí thùng không hợp lệ.|Invalid box position.
Thiếu quyền sở hữu nội thất.|Missing furniture ownership.
Sổ nội thất bị lỗi.|Invalid furniture ledger.
Thiếu dữ liệu nội thất.|Missing furniture data.
Trạng thái nội thất bị lỗi.|Invalid furniture state.
Vị trí nội thất bị lỗi.|Invalid furniture position.
Thương hiệu cửa hàng nhỏ|Startup store brand
Cửa hàng khởi nghiệp|Startup store
Thu ngân|Checkout sign
Mở đóng|Open close sign
Khu nhận hàng|Receiving area
Nhãn kệ |Shelf label 
Bàn làm việc|Work Table
Bề mặt làm việc|Work surface
Ghế văn phòng|Office Chair
Nội thất văn phòng|Office furniture
Kệ dự trữ|Storage Shelf
+2 sức chứa kệ bán; tối đa +8|+2 shelf capacity; maximum +8
Tủ kính|Glass Cabinet
+2 sức chứa; cửa kính|+2 capacity; glass doors
Quầy thanh toán|Checkout Counter
E kích hoạt quầy khi đóng cửa|Press E to activate while the store is closed
Máy tính quản lý|Management Computer
Mở quản lý và cửa hàng trực tuyến|Open management and online shop
Bàn bảo trì|Maintenance Desk
Sửa hao mòn máy tính / quầy|Repair computer and checkout wear
Xe dụng cụ kỹ thuật|Tool Cart
Giảm 50% phí và thời gian bảo trì|Reduce maintenance cost and time by 50%
Đèn LED đứng|Standing LED Lamp
Chiếu sáng trung tính|Neutral lighting
Cây nội thất|Indoor Plant
+1 hài lòng, có giới hạn|+1 comfort, capped
Tượng trang trí|Decorative Statue
Tủ trưng bày cao cấp|Premium Display Cabinet
+2 sức chứa, +2 hài lòng|+2 capacity, +2 comfort
Cham E vao san pham de mua.|Press E on a product to buy.
Gia mua phai lon hon 0!|Purchase price must be greater than zero!
Khong du tien!|Insufficient funds!
Da dat gioi han so luot mua!|Purchase count limit reached!
Mua thanh cong!|Purchase successful!
Du lieu khoi phuc khong hop le!|Invalid restore data!
Da khoi phuc tien va so luot mua.|Money and purchase count restored.
Dich vu ban hang chua san sang.|Sales service is not ready.
Khong the mua: kiem tra tien, gia va ton kho.|Cannot buy: check money, price and stock.
Khong the nhap hang.|Cannot order stock.
Da nhap them 1 san pham.|Ordered one product.
Tien: |Money: 
 VND | Da mua: | VND | Purchased: 
Ban phim|Keyboard
Nhan E de xem/mua |Press E to view/buy 
Khach |Customer 
Khong co NavMesh tai cua vao.|No NavMesh at the entrance.
Khong the dat NPC len NavMesh.|Cannot place NPC on the NavMesh.
Khong tim duoc duong den |Cannot find a path to 
Duong bi chan hoac NPC khong the tiep tuc: |Path blocked or NPC cannot continue: 
Khong co san pham con hang va co duong tiep can.|No stocked products with an accessible path.
 khong mua duoc: | could not buy: 
 thanh cong: | successfully: 
 mua | bought 
Thieu cau hinh, kho hoac metadata linh kien.|Missing configuration, inventory or component metadata.
Ngan sach khong hop le.|Invalid budget.
Thieu linh kien: |Missing component: 
Trung ID linh kien: |Duplicate component ID: 
Het hang: |Out of stock: 
Gia khong hop le: |Invalid price: 
Sai loai hoac thieu metadata: |Wrong type or missing metadata: 
Tong gia vuot gioi han.|Total price exceeds the limit.
Vuot ngan sach.|Over budget.
Thieu du lieu socket.|Missing socket data.
Lech socket CPU/Mainboard.|CPU and motherboard sockets do not match.
Thieu cau hinh hoac danh muc.|Missing configuration or catalog.
Chua lap bat ky linh kien nao vao thung may.|No components installed in the case.
Linh kien khong hop le.|Invalid component.
Qua so luong linh kien: |Too many components: 
Thieu don hang.|Missing order.
Thieu Vo may (Case).|Missing case.
Thieu Bo mach chu (Motherboard).|Missing motherboard.
Thieu Vi xu ly (CPU).|Missing CPU.
Thieu Bo nho trong (RAM).|Missing RAM.
Thieu Card do hoa (GPU).|Missing GPU.
Thieu O cung (Storage).|Missing storage.
Thieu Bo nguon (PSU).|Missing power supply.
Lech Socket: CPU ({cpu.cpuSocket}) khong lap vua Mainboard ({mobo.cpuSocket}).|Socket mismatch: CPU ({cpu.cpuSocket}) does not fit motherboard ({mobo.cpuSocket}).
Sai chuan RAM: Thanh {ram.componentName} ({ram.ramType}) khong tuong thich Mainboard ({mobo.ramType}).|RAM mismatch: {ram.componentName} ({ram.ramType}) is incompatible with motherboard ({mobo.ramType}).
Thong so vuot gioi han.|Specifications exceed the limit.
Qua tai nguon: He thong tieu thu {result.totalPowerDraw}W nhung PSU chi dap ung {result.psuCapacity}W.|Power overload: system needs {result.totalPowerDraw}W but PSU supplies {result.psuCapacity}W.
Vuot ngan sach: Tong chi phi ${result.totalPrice} vuot muc toi da ${order.budget} cua khach.|Over budget: total ${result.totalPrice} exceeds the customer limit of ${order.budget}.
Chua dat hieu nang: Diem cau hinh ({result.totalPerformance}) thap hon yeu cau ({order.requiredPerformanceScore}).|Insufficient performance: build score ({result.totalPerformance}) is below the requirement ({order.requiredPerformanceScore}).
Thieu dung luong RAM: Hien co {totalRamGB}GB, khach yeu cau toi thieu {order.requiredRamGB}GB.|Insufficient RAM: installed {totalRamGB}GB, customer requires at least {order.requiredRamGB}GB.
So luong mua phai lon hon 0.|Quantity must be greater than zero.
Khong tim thay san pham.|Product not found.
Gia san pham khong hop le.|Invalid product price.
San pham da het hang.|Product is out of stock.
Tong tien vuot gioi han.|Total exceeds the limit.
Khach khong du ngan sach.|Customer has insufficient funds.
Khong the cap nhat ton kho.|Cannot update stock.
Khong the ghi nhan doanh thu.|Cannot record revenue.
Giao dich thanh cong.|Transaction completed.
Thieu hoac sai kieu du lieu.|Missing or invalid data type.
Vi tri khong hop le.|Invalid position.
Danh muc khong hop le.|Invalid catalog.
Thieu hoac sai gia tri |Missing or invalid value: 
Du lieu game khong hop le.|Invalid game data.
Cau hinh hop le! Tong gia: |Valid build! Total price: 
Cau hinh chua hop le:|Invalid build:
 | Ton: | | On Shelf: 
INVENTORY - I de dong|INVENTORY - I to close
Nhap +1|Order +1
Gia +10,000|Price +10,000
Gia -10,000|Price -10,000
Lap rap PC (Esc de dong)|PC Assembly (Esc to close)
Don thanh cong: |Completed orders: 
Dung video 4K, hieu nang cao va tuong thich 100%|4K video editing, high performance and full compatibility
Khach hang (|Customer (
Ngan sach toi da:|Maximum budget:
Hieu nang toi thieu:|Minimum performance:
Dung luong RAM:|RAM capacity:
Ghi chu:|Notes:
Tong chi phi:|Total cost:
Hieu nang:|Performance:
HOAN THANH DON HANG|ORDER COMPLETED
Linh kien tuong thich day du, dat hieu nang va nam trong ngan sach.|Components are compatible, meet performance requirements and fit the budget.
LOI CAU HINH - {res.errors.Count} VAN DE|BUILD ERROR - {res.errors.Count} ISSUES
HE THONG LAP RAP PC THEO YEU CAU|CUSTOM PC ASSEMBLY
CHON LINH KIEN|SELECT COMPONENTS
YEU CAU DON HANG KHACH|CUSTOMER REQUIREMENTS
DOI DON KHACH >>|NEXT ORDER >>
Da nap don khach hang moi. Hay chon linh kien va bam|New customer order loaded. Select components and press
Chon linh kien ben trai va bam|Select components on the left and press
KIEM TRA & HOAN THANH DON|VALIDATE & COMPLETE ORDER
DEMO 1: CAU HINH HOP LE|DEMO 1: VALID BUILD
DEMO 2: CAU HINH LOI|DEMO 2: INVALID BUILD
Doi >>|Change >>
Sinh vien|Student
Can may hoc tap va choi game nhe duoi $900|Study and casual gaming PC under $900
PC Gaming 2K muot ma|Smooth 1440p gaming PC
Vo Case |Case 
'''
# Split on last separator? Most pairs contain UI pipes; these are explicit below.
mapping={}
for line in pairs.strip().splitlines():
 if line.startswith(' VND |') or line.startswith(' | Ton:'): continue
 a,b=line.split('|',1);mapping[a]=b
mapping[' VND | Da mua: ']=' VND | Purchased: '
mapping[' | Ton: ']=' | On Shelf: '

changed=[]
for p in Path('Assets').rglob('*'):
 if p.suffix not in ('.cs','.unity','.prefab','.asset') or 'TextMesh Pro' in str(p): continue
 try:s=p.read_text(encoding='utf-8-sig',errors='strict')
 except UnicodeDecodeError:continue # Binary Unity assets contain no serialized UI strings.
 old=s
 if p.suffix=='.cs':
  # Translation is limited to literals to avoid changing identifiers and comments.
  def translate(m):
   v=m.group()
   for a,b in sorted(mapping.items(),key=lambda x:-len(x[0])):v=v.replace(a,b)
   return v
  s=re.sub(r'"(?:[^"\\]|\\.)*"',translate,s)
 else:
  # Unity YAML encodes Vietnamese using both \u and \x, sometimes over multiple lines.
  def yaml_string(m):
   v=m.group()
   decoded=re.sub(r'\\u([0-9a-fA-F]{4})|\\x([0-9a-fA-F]{2})',lambda x:chr(int(x[1] or x[2],16)),v)
   if decoded==v and not any(a in v for a in mapping):return v
   translated=decoded
   for a,b in sorted(mapping.items(),key=lambda x:-len(x[0])):translated=translated.replace(a,b)
   return translated if translated!=decoded else v
  s=re.sub(r'"(?:[^"\\]|\\.)*"',yaml_string,s)
 if s!=old:p.write_text(s,encoding='utf-8');changed.append(str(p))
Path('Docs/StockingFix/translated-files.json').write_text(json.dumps(changed,indent=2),encoding='utf-8')
print('Translated',len(changed),'files')
