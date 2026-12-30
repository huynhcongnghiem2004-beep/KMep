# KL AutoPlumbing · Kế hoạch vẽ cấp thoát nước và phát triển add-in Revit

Bản đề xuất kỹ thuật · Phiên bản mục tiêu 3.0 · Chưa triển khai hoặc thử nghiệm trong Revit.

## 01. Tự động vẽ ống cấp thoát nước

Kế hoạch dựng hình trên Revit và phát triển add-in từ một cụm vệ sinh đến toàn công trình, bao gồm kiểm tra và trình bày bản vẽ.

*Hai tầng cùng dùng trục cấp C-01 và trục thoát T-01. Nước cấp đi từ nguồn qua nhánh tới thiết bị. Nước thải chảy từ thiết bị theo nhánh dốc về trục thoát rồi tới điểm xả.*

### Thứ tự dựng mô hình

| Bước | Công việc | Điều kiện chuyển bước |
| --- | --- | --- |
| 01   Trục đứng | Chốt vị trí hộp kỹ thuật, nguồn, điểm xả và cao độ qua từng tầng. | Có điểm đấu khả thi cho từng hệ. |
| 02   Trục nhánh | Vạch tuyến chính từng tầng và nhánh từng cụm thiết bị. | Đủ cao độ, đủ chỗ cho phụ kiện. |
| 03   Đấu thiết bị | Ghép từng đầu nối vào nhánh, thử phụ kiện và tìm đường tránh. | Đúng hệ, liên thông, đúng dốc. |
| 04   Kiểm tra | Rà lại toàn mạng sau khi Revit tạo hình thực tế. | Mỗi lỗi có vị trí và lý do. |
| 05   Hồ sơ | Tạo mặt bằng, mặt cắt, sơ đồ trục, thống kê và tờ bản vẽ. | Đối chiếu mô hình và bản in. |

> **Mốc thử đầu tiên**  
> Chọn nhà hai tầng có một hộp kỹ thuật, hai cụm vệ sinh, một dầm chắn và một trường hợp cố ý thiếu cao độ. Kiểm tra cả khả năng nối đúng và khả năng từ chối tuyến sai.

## 02. Chuẩn bị mô hình và quy tắc

Người thiết kế chốt đầu vào kỹ thuật. Người dựng mô hình dùng cùng bộ dữ liệu cho thao tác thủ công và chạy add-in.

### 01   Chuẩn hóa dữ liệu đầu vào

| Nhóm | Thông tin cần chốt trước khi vẽ |
| --- | --- |
| Nền công trình | Liên kết kiến trúc, kết cấu và MEP. Đối chiếu trục, Level, cốt sàn hoàn thiện, chiều cao trần, phạm vi tầng và trạng thái nạp tệp. |
| Điểm đầu cuối | Đặt mốc nguồn nước, đầu cấp nóng, điểm xả và cao độ đáy trong tại điểm nhận. Gán mã và đánh dấu mốc được phép dịch chuyển. |
| Không gian đặt ống | Khoanh hộp kỹ thuật, vùng cho phép đi ống, khoảng bảo trì, cửa thăm và vị trí xuyên đã duyệt. Đánh dấu dầm, móng, vùng cấm. |
| Thư viện ống | Chọn Pipe Type, vật liệu, DN, đường kính ngoài và trong, bảo ôn. Kiểm tra Routing Preferences cho từng cỡ ống, góc và tổ hợp giảm cỡ. |
| Thiết bị | Kiểm tra từng connector về hệ, vị trí XYZ, hướng, kích thước, trạng thái nối và quan hệ với bẫy nước. Phân biệt thiết bị thật với ký hiệu 2D. |

### 02   Phân hệ và giới hạn tự động hóa

| Hệ đề xuất | Chiều kiểm tra | Quy tắc đầu vào |
| --- | --- | --- |
| Cấp lạnh / nóng | Nguồn tới thiết bị | Tách riêng hai mạng. Nhập DN, vùng áp, vị trí van và yêu cầu cách nhiệt. |
| Thoát tự chảy | Thiết bị tới điểm xả | Tách nước đen, nước xám nếu thiết kế yêu cầu. Khai báo nơi được nhập dòng, dốc theo DN và kiểu đấu. |
| Thông hơi | Theo sơ đồ đã duyệt | Chốt vị trí lấy hơi, cao độ và điểm kết thúc. Dùng bộ quy tắc riêng. |
| Mưa / thoát bơm | Theo thiết kế riêng | Phát triển sau khi đã kiểm thử hệ cơ bản. Không áp quy tắc thoát tự chảy cho ống đẩy. |

> **Giới hạn thiết kế**  
> DN, lưu lượng, áp lực, độ dốc và các khoảng hở phải có nguồn phê duyệt. Nếu thiếu, đánh dấu chờ bổ sung. Tự vẽ hình học chưa đủ để kết luận mạng đạt yêu cầu thủy lực.

## 03. Vẽ trục đứng và trục nhánh

Dựng trục trước để cố định đường đi. Với thoát tự chảy, tính cao độ ngược từ điểm nhận rồi kiểm tra theo chiều nước chảy.

### 03   Dựng trục đứng theo hộp kỹ thuật

Mở đồng thời mặt bằng và mặt cắt qua hộp kỹ thuật. Trong Systems → Pipe, chọn hệ, Pipe Type, DN và Level. Đặt tim XY, khai báo cao độ dưới và trên, dựng đoạn đứng rồi kiểm tra lại trong 3D.

Đặt mã C-01, N-01, T-01 và TH-01 cho cấp lạnh, cấp nóng, thoát và thông hơi. Mỗi trục có bảng ghi tầng phục vụ, cốt đấu, phía rẽ, vùng đặt phụ kiện và vị trí van hoặc cửa thăm theo thiết kế.

Kiểm tra điểm chân trục thoát đến đầu nhận, khoảng trống cho cụm chuyển hướng và các lỗ mở qua sàn. Chỉ tách trục nơi cần đấu nối hoặc chuyển cỡ. Giữ nguyên đoạn liên tục tại các tầng đi xuyên.

### 04   Vẽ tuyến ngang từng tầng

| Thứ tự | Thao tác trên Revit |
| --- | --- |
| Gom thiết bị | Gom theo tầng, phòng, hệ và hộp kỹ thuật. Xác định đầu xa hoặc đầu có ít chênh cao nhất. Giữ vị trí đấu cho các nhánh phụ. |
| Thoát trước | Chọn điểm đấu trên trục. Vẽ từ trục ra xa bằng Slope Up hoặc từ thiết bị về trục bằng Slope Down. Đo lại Z hai đầu theo chiều dòng chảy. |
| Tách nhánh | Tại từng điểm nhập dòng, suy ra Z từ đoạn chính. Chừa chiều dài lắp chạc, côn và đoạn thẳng. Kiểm tra hướng nhập dòng trên mặt bằng và mặt cắt. |
| Cấp sau | Bám trục kỹ thuật hoặc hành lang, tách nóng và lạnh. Chọn cốt theo vùng cho phép, bố trí van dễ thao tác và chừa khoảng bảo ôn. |
| Đối chiếu | Dùng Slope Editor khi cần. Kiểm tra cả nhánh đã nối sau khi đổi dốc, đặc biệt ở vị trí chuyển cỡ hoặc đi qua tầng. |

Ví dụ ghi trục trong bảng quản lý  ·  T-01 / tầng 02 / WC-02 / nhánh TN-02 / hướng rẽ theo trục lưới B. Ghi thêm cốt tim, cốt đáy trong và mã chạc sau khi đo trên mô hình.

> **Điều kiện khóa tuyến**  
> Chốt tuyến khi có thể đấu mọi đầu bắt buộc trong cụm, hoặc đã ghi rõ đầu nào chưa giải quyết được. Không khóa nhánh chỉ vì đường tim nhìn đúng trên mặt bằng.

## 04. Đấu thiết bị và phụ kiện

Mỗi thiết bị có thể cần nhiều đường ống. Theo dõi từng đầu nối bắt buộc để tránh coi một lavabo đã nối nước lạnh là đã hoàn thành.

### 05   Lập bảng đấu nối mẫu

| Thiết bị | Các đầu cần xét | Điểm kiểm tra |
| --- | --- | --- |
| Lavabo | Lạnh, nóng nếu có, thoát | Đúng phía van, cao độ đầu ra và bẫy nước. Tránh tạo trùng bẫy trong family. |
| Bồn cầu | Cấp theo cấu hình, thoát phân | Phân biệt xả sàn và xả ngang. Giữ hướng xả, hệ tiếp nhận và khoảng lắp chạc. |
| Phễu thu sàn | Thoát theo thiết kế | Đọc cốt ra thực, chiều sâu thân phễu, bẫy nước và khoảng trống dưới sàn. |
| Chậu bếp | Cấp và thoát theo thiết kế | Theo dõi tuyến qua thiết bị xử lý mỡ nếu hồ sơ yêu cầu. Không tự nhập sai hệ. |
| Bình nước nóng | Lạnh vào, nóng ra, đầu phụ | Phân biệt nguồn và tải. Đối chiếu sơ đồ van, đường xả an toàn và điểm nhận đã duyệt. |

### 06   Nối từng đầu vào nhánh

Lọc nhánh cùng hệ, cùng vùng phục vụ và có đủ khoảng lắp. Xét nhiều điểm trên nhánh, loại điểm quá gần co hoặc nút rẽ hiện hữu. Ưu tiên đầu thoát có ít khoảng chênh cao trước.

Bắt đầu từ connector thực, giữ hướng đoạn ra theo thiết bị. Với cấp, chọn tê hoặc kiểu lấy nhánh được phép. Với thoát, dùng chạc và tổ hợp co đúng góc, chiều nhập dòng và thư viện đã duyệt. Kiểm tra nhu cầu giảm cỡ.

Khi đường nối gặp vật cản, thử dời điểm đấu hoặc đi vòng. Sau mỗi thay đổi, đọc lại cốt, độ dốc và hướng phụ kiện. Kiểm tra trong mặt cắt và 3D trước khi hoàn tất cụm.

Bảng theo dõi mỗi đầu gồm mã thiết bị, vai trò, nhánh đích, mã nút đấu, phụ kiện và kết quả. Chẳng hạn, một lavabo có nóng và lạnh chỉ đạt khi cả ba đầu cấp lạnh, cấp nóng và thoát đều nối đúng.

> **Phép thử liên thông**  
> Lần theo từng đầu cấp đến nguồn và từng đầu thoát đến điểm nhận. Đầu hở chỉ hợp lệ khi có mã điểm chờ hoặc điểm kết thúc được khai báo. Hai đầu ống chạm hình học chưa chứng minh đã kết nối.

## 05. Đi vòng có còn đủ độ dốc?

Ví dụ kiểm thử dùng dốc tối thiểu giả định 2% và chênh cao khả dụng 110 mm. Các số này chỉ phục vụ minh họa thuật toán.

*Tuyến thẳng dài 5,0 m vướng dầm. Vòng xa 6,2 m cần hạ 124 mm, vượt 110 mm cho phép. Dời điểm đấu để tuyến mới dài 5,5 m, cần đúng 110 mm. Các chiều dài là tổng hình chiếu ngang giả định.*

### Tính từ chiều dài thực của phương án

Theo chiều nước chảy, i = (Z đầu − Z cuối) / Lxy. Với tuyến có nhiều đoạn, độ hạ tối thiểu bằng tổng (i tối thiểu × Lxy) từng đoạn, cộng phần hạ bắt buộc tại các đoạn đứng và phụ kiện chưa tính trong Lxy.

Lxy là tổng chiều dài hình chiếu bằng dọc tuyến, gồm cả đoạn xiên trên mặt bằng. Không dùng khoảng cách chim bay hoặc chiều dài ống trong không gian. Đoạn đứng được xét riêng.

| Phương án | Lxy | Độ hạ tối thiểu | Quyết định |
| --- | --- | --- | --- |
| A   Đi thẳng | 5.000 mm | 100 mm | Loại do vướng dầm. |
| B   Vòng xa | 6.200 mm | 124 mm | Loại do thiếu 14 mm. |
| C   Đổi điểm đấu | 5.500 mm | 110 mm | Đạt sơ bộ, dư 0 mm. |

Kiểm tra nhanh phương án B với cốt tim đầu ra +2.800 mm và điểm nhận +2.690 mm. Đi 6.200 mm ở dốc 2% sẽ tới cốt +2.676 mm, thấp hơn điểm nhận 14 mm. Muốn nối lại sẽ phải đi ngược dốc.

> **Điều kiện kiểm tra cuối**  
> Ví dụ giả định các điểm nhận có cùng cao độ, ống cùng cỡ, không có phần hạ bổ sung. Nếu dời điểm đấu trên nhánh dốc, phải tính lại Z tại điểm mới. Phương án C sẽ bị loại nếu cần thêm độ hạ hoặc dự phòng.

## 06. Các lệnh và kiến trúc phần mềm

Đề xuất khởi đầu bằng C# và WPF trên Revit 2024, .NET Framework 4.8. Nếu hỗ trợ Revit 2025, tạo bản biên dịch và bộ kiểm thử riêng cho .NET 8.

### Thanh công cụ tiếng Việt

| Lệnh | Người dùng chọn | Kết quả cần có |
| --- | --- | --- |
| Thiết lập / Quét | Tầng, hệ, tệp liên kết, bộ quy tắc | Danh sách đầu nối, lỗi dữ liệu và vật cản. |
| Vẽ trục đứng | Điểm XY hoặc vùng hộp kỹ thuật, tầng đầu và cuối | Trục, mã trục và cốt dự kiến tại các tầng. |
| Vẽ trục nhánh | Trục đích, cụm thiết bị, đường dẫn tùy chọn | Tuyến theo tầng kèm dải cao độ khả thi. |
| Nối thiết bị | Thiết bị hoặc toàn cụm | Ống, phụ kiện và trạng thái từng đầu nối. |
| Tìm đường tránh | Va chạm, phần được phép sửa | Các lựa chọn so sánh chiều dài, co và độ hạ. |
| Chạy tự động | Tầng, vùng hoặc toàn nhà | Xem trước, ghi theo cụm, báo cáo đầu còn thiếu. |
| Kiểm tra / Lập hồ sơ | Hệ, mẫu view, khung tên, mẫu nhãn | Vị trí lỗi, bản vẽ và thống kê có thể cập nhật. |

### Tách phần tính toán khỏi Revit

Bộ đọc mô hình lấy dữ liệu qua Revit API trong ngữ cảnh hợp lệ. Chuyển sang dữ liệu thuần với đơn vị mm, quy đổi bằng UnitUtils, quy về cùng hệ tọa độ. Giao diện modeless gửi yêu cầu qua ExternalEvent.

Bộ giải tuyến chỉ làm việc với dữ liệu đã tách. Bộ ghi nhận phương án đã kiểm tra, tạo phần tử Revit và trả lại hình học sau khi dựng. Bộ kiểm tra độc lập đọc mô hình đã tạo để xác nhận.

> **Giữ quyền kiểm soát**  
> Ba chế độ dùng chung một bộ giải. Vẽ có hỗ trợ theo điểm chọn, bán tự động theo vùng và tự động theo bộ quy tắc. Cho phép khóa phần đã duyệt, xem trước phần thay đổi và hoàn tác theo cụm.

## 07. Tìm tuyến và tránh va chạm

Tách việc chọn trục, chọn nhánh và chọn đường đi. Một đầu nối có thể ở gần trục hơn nhưng không có lối đi hoặc không đủ cao độ.

### 01   Xây dựng mạng và vùng khả thi

Mỗi nút biểu diễn nguồn, điểm xả, đầu nối, điểm rẽ hoặc điểm đổi hướng. Mỗi cạnh mang mã hệ, DN, dải dốc, chiều dòng, chiều dài và trạng thái khóa. Gom thiết bị theo tầng, hệ và vùng phục vụ.

Tạo các phương án trục từ những hộp kỹ thuật liên tục qua tầng. Loại vị trí cắt vùng cấm. So sánh số đầu có thể phục vụ, chiều dài nhánh và chênh cao còn lại trước khi chọn trục.

### 02   Tìm đường từ đơn giản đến phức tạp

| Bước | Cách thực hiện |
| --- | --- |
| Lọc vật cản | Đưa hình học từ từng instance liên kết về tọa độ host. Dùng hộp bao để lọc nhanh, sau đó kiểm tra khối thực của ống, bảo ôn, phụ kiện và vùng thao tác. |
| Thử đường ngắn | Thử nối thẳng, một hoặc nhiều lần đổi hướng theo góc có trong thư viện. Thử trượt điểm nhập dọc nhánh trước khi thay toàn tuyến. |
| Tìm đường A* | Dùng nút tại góc vùng cấm và hành lang, hoặc lưới cục bộ. Trạng thái gồm XY, Z khả thi, hướng vào và chiều dài thẳng còn cần để đặt co. |
| Loại tuyến sai | Loại hướng sai hệ, dốc ngược, thiếu cốt, thiếu phụ kiện, đoạn quá ngắn, lấn vùng khóa hoặc xuyên kết cấu chưa duyệt ngay khi phát hiện. |
| Xếp hạng | Ưu tiên số đầu phục vụ được. Sau đó xét chiều dài, số co, số lần đổi cốt, dự phòng cao độ, khả năng bảo trì và mức sửa mô hình. |
| Thử lại có giới hạn | Nếu tắc, thử nhánh khác hoặc giải lại nhóm gần nhất chưa khóa. Giới hạn số phương án và thời gian. Phân biệt hết thời gian với vô nghiệm. |

> **Quy tắc khi gặp dầm**  
> Ống cấp có thể đổi cốt khi bộ quy tắc cho phép. Ống thoát chỉ được đi theo chiều hạ hợp lệ. Nếu không có lối, báo vị trí và phần cao độ thiếu. Không tự khoét dầm hoặc giảm dốc để ép nối.

## 08. Tạo ống và kiểm tra sau khi nối

Đường tim tìm được là phương án sơ bộ. Revit có thể thay đổi chiều dài hữu dụng khi đặt co, côn hoặc chạc nên phải đo lại mô hình thực.

### Quy trình ghi một cụm vào Revit

| Giai đoạn | Hành vi cần lập trình |
| --- | --- |
| Kiểm tra trước | Đối chiếu phiên bản mô hình, quyền sửa, phần tử đã khóa và thay đổi tại đầu nối. Đọc RoutingPreferenceManager và tra bảng kích thước thực của family. |
| Dựng thử | Mở TransactionGroup cho cụm. Tạo từng phương án trong Transaction có thể hủy. Dùng Pipe.Create với đúng hệ, loại, Level và tọa độ đã quy đổi. Gán DN trước khi đặt phụ kiện. |
| Tạo nút rẽ | Khi cần, tách ống bằng PlumbingUtils.BreakCurve tại điểm thuộc tim 3D. Lấy lại đầu nối hai đoạn và nhánh. Xác định hai đầu chạy chính trước khi tạo tê. |
| Lắp phụ kiện | Thử NewElbowFitting, NewTeeFitting, NewTransitionFitting hoặc NewTakeoffFitting theo cấu hình. Với chạc Y, thử đúng family, góc và chiều lắp trên tệp mẫu. Từ chối nếu Revit chọn sai loại. |
| Đọc lại | Sau Regenerate, kiểm tra connector vật lý, Z và dốc từng đoạn, hướng nhập, DN, khe hở và phụ kiện. Kiểm tra cả hai phía của đoạn bị tách và các nhánh cũ bị ảnh hưởng. |
| Chốt hoặc hủy | Nếu lỗi, RollBack phương án, đọc lại dữ liệu và thử tuyến kế. Kiểm tra trạng thái Commit. Chỉ Assimilate nhóm sau khi kiểm tra toàn cụm đạt. Hủy nhóm nếu có lỗi sau Commit. |

### Chạy lại mà không nhân đôi mô hình

Gắn mã quản lý gồm mã cụm, hệ, trục, định danh thiết bị và vai trò đầu nối. Lưu phiên bản quy tắc, dấu vết hình học và danh sách phần tử do add-in tạo. Khi quét lại, đối chiếu vị trí, hướng và trạng thái thật.

> **Bảo vệ phần đã sửa tay**  
> Nếu người dùng di chuyển thiết bị, chỉ giải lại phần phụ thuộc. Nếu ống có chỉnh sửa thủ công, mặc định giữ và báo xung đột. Chạy hai lần trên cùng đầu vào phải tạo thêm 0 ống và 0 phụ kiện.

## 09. Từ một cụm WC đến toàn công trình

Ước lượng sơ bộ cho một lập trình viên Revit API và một kỹ sư MEP tham gia duyệt mẫu. Mỗi mốc chỉ hoàn thành khi qua bài thử trên tệp RVT.

| Mốc dự kiến | Chức năng bàn giao | Bài thử để chuyển mốc |
| --- | --- | --- |
| V0.1 · 1–2 tuần | Tạo project, ribbon, nhật ký, bộ đọc thiết bị, liên kết và cấu hình. Thử chạc Y trên ống dốc ngay từ đầu. | Báo đúng connector lỗi, cỡ thiếu và tổ hợp fitting không tạo được. |
| V0.3 · 2 tuần | Vẽ trục bằng điểm chọn, bảng cốt từng tầng, mã trục và phát hiện trùng. | Hai tầng, hai hệ, đổi cốt và chạy lại vẫn giữ đúng trục. |
| V0.5 · 2–3 tuần | Vẽ nhánh theo đường dẫn, tính cốt ngược, kiểm tra cốt xa nhất và dự phòng nút đấu. | Nhánh qua nhiều điểm rẽ đạt dốc. Trường hợp thiếu độ hạ bị từ chối. |
| V1.0 · 3–4 tuần | Nối tự động lavabo, bồn cầu, phễu với nhánh cấp và thoát. Lắp phụ kiện, xem trước và hoàn tác. | Một cụm WC liên thông. Lỗi lắp chạc không để lại ống rác. |
| V1.5 · 3–5 tuần | Phát hiện va chạm host và link, tìm đường thay thế, tính lại dốc và chọn phương án. | Qua ca thử dầm, trần thấp, giao với ống khác và tắc hoàn toàn. |
| V2.0 · 2–4 tuần | Gom cụm toàn tầng, chạy nhiều tầng, mẫu lặp, cập nhật thay đổi và tạo hồ sơ cơ bản. | Hai tầng cùng mẫu nhưng có dầm khác nhau được giải riêng. |
| V3.0 · 4–6 tuần | Tự đề xuất trục trong vùng cho phép, chia nhánh, tối ưu liên cụm, chạy toàn nhà, lập hồ sơ và báo ngoại lệ. | Chạy trên ba tệp khác nhau, giữ phần khóa và liệt kê đủ đầu chưa nối. |

Các mốc V0.1 đến V1.0 cần một tệp thử nhỏ và bảng phụ kiện chuẩn. Từ V1.5, bổ sung tệp có kết cấu liên kết. Trước V3.0, thử thêm nhà nhiều tầng với nhiều hộp kỹ thuật và tuyến thủ công phải bảo toàn.

> **Ước lượng và phạm vi**  
> Tổng cộng 17–26 tuần nếu làm tuần tự. V1.0 dự kiến sau 8–11 tuần. Ước lượng giả định có sẵn thư viện và tệp thử. Chưa gồm phát triển bộ tính thủy lực, nhiều phiên bản Revit hoặc thiết kế chuyên biệt.

## 10. Trình bày bản vẽ trong Revit

Tạo hồ sơ từ mô hình đã kiểm tra. Mã tờ, tỷ lệ và bố cục dưới đây là đề xuất ban đầu để điều chỉnh theo khung tên dự án.

*Ví dụ bố trí tờ P-301 gồm mặt bằng chi tiết cụm WC, mặt cắt qua trục, bảng thông số và khung tên. Đây là sơ đồ dàn trang, không phải bản vẽ thi công.*

| Mã tờ | Nội dung | Yêu cầu thể hiện |
| --- | --- | --- |
| P-001 | Ghi chú và ký hiệu | Quy ước hệ, nét vẽ, cao độ, ký hiệu đứng lên và xuống, đơn vị và chỉ dẫn. |
| P-1xx | Mặt bằng cấp từng tầng | Tỷ lệ 1/50 hoặc 1/100. Phân biệt nóng, lạnh, DN, van, cốt tim và vị trí thiết bị. |
| P-2xx | Mặt bằng thoát từng tầng | Tỷ lệ 1/50 hoặc 1/100. Ghi hệ, DN, dốc, mũi tên, cốt đáy trong, cửa thăm và điểm xả. |
| P-3xx | Chi tiết WC, hộp kỹ thuật | Tỷ lệ 1/20 hoặc 1/25. Mặt bằng và mặt cắt ghi kích thước tới trục, khoảng trống và lỗ chờ. |
| P-4xx | Sơ đồ nguyên lý và trục | Theo tầng, mã trục, nguồn, xả, nút rẽ, van và thông hơi. Phân biệt sơ đồ quy ước với hình 3D. |
| P-5xx | Bảng thống kê | Chiều dài theo hệ, tầng, vật liệu và DN. Đếm phụ kiện, van và thiết bị theo loại. |

Dùng ViewSheet.Create cho tờ, Viewport.Create cho hình chiếu và ScheduleSheetInstance.Create cho bảng. Sơ đồ nguyên lý có thể dựng từ đồ thị kết nối trong Drafting View. Liên kết ký hiệu với mã trục để cập nhật khi mô hình thay đổi.

> **Tự động dàn tờ**  
> Áp View Template và crop theo vùng. Tạo nhãn, đặt viewport và bảng thống kê, đo khung chiếm chỗ rồi dịch nhãn hoặc tách tờ khi tràn. Kiểm tra bản in đơn sắc, tỷ lệ và số tờ trước khi xuất PDF hoặc DWG.

## 11. Bộ kiểm thử trước khi phát hành

Đánh giá trên từng đầu nối và từng đường dẫn đến nguồn hoặc điểm xả. Các tiêu chí sau là mục tiêu kiểm thử, chưa phải kết quả chạy add-in.

| Mã | Tình huống thử | Kết quả bắt buộc |
| --- | --- | --- |
| T01 | Hai tầng, mỗi tầng có lavabo, bồn cầu và phễu | Nối đúng mọi đầu bắt buộc, đúng hệ. Truy vết tới nguồn hoặc điểm nhận hợp lệ. |
| T02 | Thiết bị thiếu connector, sai hướng hoặc chỉ nằm trong link | Liệt kê lỗi riêng. Thiết bị link cần đầu nối đại diện đã duyệt trong host để ghi kết nối vật lý. |
| T03 | Ống thoát vướng dầm | Loại A và B trong ví dụ. Chỉ nhận C sau khi kiểm tra dốc, cốt và khối phụ kiện thực. |
| T04 | Thiếu 14 mm độ hạ, không còn đường thay thế | Báo số mm thiếu, vị trí cố định và tuyến đã thử. Không tạo đoạn dốc ngược. |
| T05 | Hai nút quá gần hoặc thiếu chạc đúng cỡ | Thử vị trí khác hoặc hủy. Hai đầu ống chính vẫn nguyên kết nối sau khi hủy. |
| T06 | Link xoay, dịch hoặc bị dỡ nạp | Phát hiện dầm đúng vị trí. Khi thiếu link bắt buộc, đánh dấu chưa kiểm tra, chặn duyệt. |
| T07 | Ống không chạm nhưng co hoặc lớp bảo ôn va chạm | Báo đúng phần tử và vùng xung đột. Không bỏ qua va chạm do chỉ kiểm tra tim ống. |
| T08 | Chạy lại, dời lavabo, giữ nhánh đã khóa | Lần chạy lại không sinh trùng. Chỉ cập nhật phần phụ thuộc và giữ phần khóa. |
| T09 | Ống đúng tim nhưng đầu nối hở hoặc nhập sai mạng | Không đánh dấu hoàn thành. Chọn lỗi để zoom vào đầu hở và hiện đường dẫn bị đứt. |
| T10 | Xuất bản vẽ lần hai | Không trùng tờ, nhãn hoặc thống kê. Số lượng và DN trùng với mô hình đã kiểm tra. |

> **Điều kiện phát hành**  
> Tất cả đầu bắt buộc phải được thống kê. Một cụm chỉ đạt khi không còn đầu hở trái phép, sai hệ, sai dốc, va chạm cấm hoặc lỗi chưa xác minh. Cụm chưa đạt phải hiện rõ trên báo cáo và bản nháp.

## 12. Khởi động dự án và tài liệu đối chiếu

Bắt đầu bằng một tệp chuẩn do kỹ sư MEP dựng tay và một bản sao đã bỏ ống. Dùng cùng hai tệp này để so sánh qua các phiên bản.

### Công việc trong đợt phát triển đầu tiên

| Người phụ trách | Sản phẩm cần bàn giao |
| --- | --- |
| Kỹ sư MEP | Tệp hai tầng có điểm cấp, điểm xả, hệ, trục, bảng DN và dốc. Đánh dấu đầu bắt buộc, đầu chờ, vùng cấm và đường nối mong đợi. |
| BIM / Thư viện | Bộ family thử nghiệm gồm thiết bị, co, tê, chạc, côn, van, tag. Lập bảng các tổ hợp DN, góc và chiều dài lắp đã xác minh. |
| Lập trình viên | Bản cài thử có lệnh quét, xuất danh sách connector, kiểm tra thư viện và tạo thử một nhánh dốc có chạc. Ghi lỗi cho từng tổ hợp. |
| Kiểm thử | Lưu tệp trước và sau, ảnh mặt cắt, kết quả T01–T10, phiên bản Revit, bộ quy tắc, thời gian chạy và thao tác hoàn tác. |

### Chỉ số báo cáo sau mỗi lần chạy

Ghi tổng số đầu bắt buộc, số nối tự động đạt kiểm tra, số nối sẵn, số cần xử lý và số chưa đủ dữ liệu. Tỷ lệ tự nối = số đầu mới nối tự động đạt kiểm tra / tổng đầu bắt buộc cần nối lúc bắt đầu. Nếu mẫu số bằng 0, ghi “không áp dụng”.

Ví dụ lỗi minh họa  ·  WC-02 / phễu F01 / T-01  ·  Thiếu 14 mm độ hạ. Đã thử vòng qua dầm. Đề nghị xem lại điểm đấu hoặc tuyến nhánh. Giữ nguyên phần đã duyệt.

### Tài liệu tra cứu trực tiếp

- VSQI · [TCVN 4513:1988 · Cấp nước bên trong](https://tieuchuan.vsqi.gov.vn/tieuchuan/view?sohieu=TCVN+4513%3A1988)
- VSQI · [TCVN 4474:1987 · Thoát nước bên trong](https://tieuchuan.vsqi.gov.vn/tieuchuan/view?sohieu=TCVN+4474%3A1987)
- VSQI · [TCVN 5673:2026 · Bản vẽ thi công cấp và thoát nước bên trong](https://tieuchuan.vsqi.gov.vn/tieuchuan/view?sohieu=TCVN+5673%3A2026)
- Autodesk · [Revit 2024 · Create a Sanitary System](https://help.autodesk.com/cloudhelp/2024/ENU/Revit-MEPEng/files/GUID-D83C2675-3045-48FF-99B0-526B297242A7.htm)
- Autodesk · [Revit 2024 · Draw Sloped Pipes và cách chọn chiều dốc](https://help.autodesk.com/cloudhelp/2024/ENU/Revit-MEPEng/files/GUID-23F109EE-7230-4CB5-B0DC-C03AF2FF1A49.htm)
- Autodesk · [API 2024 · MEP Element Creation](https://help.autodesk.com/cloudhelp/2024/ENU/Revit-API/files/Revit_API_Developers_Guide/Discipline_Specific_Functionality/MEP_Engineering/Revit_API_Revit_API_Developers_Guide_Discipline_Specific_Functionality_MEP_Engineering_MEP_Element_Creation_html.html)
- Autodesk · [API 2025 · Routing Preferences](https://help.autodesk.com/cloudhelp/2025/ENU/Revit-API/files/Revit_API_Developers_Guide/Discipline_Specific_Functionality/MEP_Engineering/Revit_API_Revit_API_Developers_Guide_Discipline_Specific_Functionality_MEP_Engineering_Routing_Preferences_html.html)
- Autodesk · [API 2024 · Transaction Classes](https://help.autodesk.com/cloudhelp/2024/ENU/Revit-API/files/Revit_API_Developers_Guide/Basic_Interaction_with_Revit_Elements/Transactions/Revit_API_Revit_API_Developers_Guide_Basic_Interaction_with_Revit_Elements_Transactions_Transaction_Classes_html.html)
- Autodesk · [API 2024 · ViewSheet, Viewport và ScheduleSheetInstance](https://help.autodesk.com/cloudhelp/2024/CHS/Revit-API/files/Revit_API_Developers_Guide/Basic_Interaction_with_Revit_Elements/Views/View_Types/Revit_API_Revit_API_Developers_Guide_Basic_Interaction_with_Revit_Elements_Views_View_Types_ViewSheet_html.html)
- Autodesk · [API 2024 · Development Requirements](https://help.autodesk.com/cloudhelp/2024/ENU/Revit-API/files/Revit_API_Developers_Guide/Introduction/Getting_Started/Welcome_to_the_Revit_Platform_API/Revit_API_Revit_API_Developers_Guide_Introduction_Getting_Started_Welcome_to_the_Revit_Platform_API_Development_Requirements_html.html)

Các liên kết VSQI dùng để tra cứu phạm vi tiêu chuẩn. Kỹ sư phụ trách cần đối chiếu bản đầy đủ, phiên bản áp dụng và yêu cầu dự án trước khi khóa bộ quy tắc.

## Phụ lục dành cho nhóm phát triển

### A. Cấu trúc đề xuất

| Thành phần | Trách nhiệm | Điều kiện kiểm thử |
| --- | --- | --- |
| Core | Hình học, đồ thị, đơn vị, kiểm tra độ dốc, quy tắc | Chạy unit test độc lập với Revit |
| Revit2024 | Đọc host, link, connector, ghi ống, fitting, transaction | Chạy trên đúng build Revit 2024 |
| Routing | Tạo phương án, giải cao độ, kiểm tra vật cản và xếp hạng | Giữ cùng kết quả khi cùng đầu vào và cách sắp thứ tự |
| UI | Ribbon, WPF, ExternalEvent, danh sách lỗi và chọn đối tượng | Không gọi Revit API trực tiếp trên luồng nền |
| Documentation | View, tag, sheet, bảng thống kê, báo cáo | Chạy lại không trùng tờ hoặc nhãn |
| Tests | Bộ dữ liệu và mô hình hồi quy | Không lưu mã dự án thật hoặc đường dẫn cá nhân vào mã nguồn |

### B. Hợp đồng dữ liệu tối thiểu

- **ProjectRules** gồm phiên bản, người duyệt, hệ, vật liệu, dải DN, dốc tối thiểu/mục tiêu/tối đa, khoảng hở từng cặp bộ môn, góc nối, giới hạn tìm kiếm và sai số số học. Dùng tỷ số thập phân trong bộ giải. UI hiển thị phần trăm.
- **Port** gồm mã tài liệu, UniqueId chủ sở hữu, vai trò connector, tọa độ mm, hướng đơn vị, loại hệ, cỡ, bắt buộc, đã nối, được khóa. Xác minh lại connector khi chủ sở hữu bị thay đổi.
- **Anchor** gồm mã trục, tầng, loại mốc, XY, khoảng Z, loại cao độ (tim, đáy trong hoặc đáy ngoài), trạng thái cố định, giới hạn di chuyển.
- **Obstacle** gồm UniqueId, instance link, hệ tọa độ, hộp bao, hình học chi tiết, vùng cấm, lỗ mở được duyệt, quy tắc khoảng hở. Báo thiếu hình học thay vì mặc định vùng trống.
- **RoutePlan** gồm danh sách đỉnh XYZ theo chiều dòng, phân đoạn, hệ, DN, điểm rẽ, mã fitting dự kiến, diện tích cần bảo trì, độ hạ còn lại, chi phí và lý do loại từng phương án.
- **RunReport** gồm mã lần chạy, phiên bản, mã cụm, đầu nối, phương án, phần tử tạo/sửa/giữ, lỗi, mức độ, tọa độ, ID vật cản, dốc thực và đề xuất xử lý.

### C. Mã giả của vòng chạy chính

```text
snapshot = read_in_revit_context(scope, host, links, rules)
issues = validate(snapshot)
for cluster in sort_by_constraints(snapshot):
    if blocking_issue(cluster):
        report_and_skip(cluster)
        continue
    anchors = choose_or_reuse_locked_risers(cluster)
    branches = solve_branch_elevations(anchors, cluster)
    candidates = rank(valid_paths(branches, cluster, obstacles))
    for candidate in candidates.within_budget():
        check_snapshot_is_current_or_rescan()
        start_group_and_transaction()
        create_or_reuse_riser_then_branch_then_device_paths()
        insert_fittings_and_regenerate()
        if precommit_checks_fail():
            rollback_and_refresh()
            continue
        if commit_status_is_not_final():
            await_revit_failure_handling_before_more_writes()
        if commit_failed_or_network_checks_fail():
            rollback_group_and_refresh()
            continue
        assimilate_group_and_refresh_obstacle_index()
        record_success()
        break
    else:
        record_unresolved_with_evidence()
audit_whole_network_including_existing_connections()
update_draft_views_sheets_schedules_and_issue_report()
```

Các lời gọi trong mã giả mô tả trách nhiệm, không phải tên phương thức API. Không giữ transaction mở trong lúc chờ người dùng duyệt. Nếu thay đổi mô hình giữa lúc xem trước và lúc ghi, hủy kế hoạch cũ và quét lại. Xử lý riêng ngoại lệ Regenerate thất bại, hủy giao dịch lỗi trước khi đọc lại tài liệu.

### D. Điều kiện hình học và quy tắc chọn tuyến

1. Mốc cốt phải cùng hệ quy chiếu. Với ống tròn nằm ngang đồng tâm, Z đáy trong = Z tim − đường kính trong / 2. Không thay đường kính trong bằng DN. Với ống nghiêng, chuyển cỡ lệch tâm và fitting, xác nhận theo hình học, connector và quy ước đo của dự án.
2. Nếu điểm nhập trên nhánh thẳng dốc đều, dùng Z(s) = Z0 + (Z1 − Z0) × s / Lxy với s đo từ đầu 0 dọc hình chiếu ngang. Đoạn thẳng đứng dùng cốt đấu được phép, không chia cho 0.
3. Từ điểm nhận có khoảng cao độ [a,b], khoảng cao độ đầu trên của một đoạn dốc là [a + i_min × Lxy, b + i_max × Lxy] nếu cả hai giới hạn được quy định. Cộng thêm chênh cao do phụ kiện ngoài đoạn tính. Giao với vùng Z cho phép và điều kiện tại từng nút. Khoảng rỗng nghĩa là loại phương án này. Nếu không quy định i_max, giữ ràng buộc không gian và giới hạn của cấu kiện, không tự đặt chuẩn mới.
4. Với các đầu cố định, phải khép kín chênh cao toàn đường đi. Dư độ hạ tối thiểu vẫn phải thử dốc cho phép và các đoạn chuyển cốt hợp lệ. Không cho phép dốc ngược cục bộ dù tổng độ hạ đạt.
5. Chỉ miễn kiểm tra va chạm ở mặt tiếp xúc chủ đích của các phần tử nối trực tiếp và vùng xuyên đã duyệt. Kiểm tra khoảng hở theo đường kính ngoài, bảo ôn và hình học fitting. Không tính trùng bảo ôn khi đã có khối bao thực.
6. Thử nhiều điểm nhập trên cùng nhánh. Nếu bế tắc do một tuyến đã dựng, cho phép giải lại phần tự tạo chưa khóa trong phạm vi đã chọn. Khi di chuyển nút chung, đánh giá lại toàn bộ các đường dẫn phụ thuộc.
7. Tách trường hợp không đủ dữ liệu, không tìm được đường trong ngân sách tìm kiếm và phương án đã chứng minh vi phạm. Giữ danh sách lý do cho cả ba trường hợp.

### E. Mã lỗi đề xuất

| Mã | Nội dung | Hành động |
| --- | --- | --- |
| DATA-01 | Thiếu quy tắc hệ, DN hoặc cao độ | Chặn cụm và chỉ rõ trường thiếu |
| PORT-01 | Đầu nối không tương thích | Chọn family và tô sáng đầu lỗi |
| LINK-01 | Thiếu liên kết bắt buộc hoặc biến đổi chưa xác minh | Dừng xác nhận khu vực ảnh hưởng |
| FALL-01 | Không đủ độ hạ | Ghi độ hạ cần, có và còn thiếu |
| FALL-02 | Phát hiện dốc ngược hoặc vượt giới hạn | Đánh dấu riêng từng đoạn |
| FIT-01 | Không lắp được phụ kiện | Ghi tổ hợp DN, góc, khoảng thẳng, family đã thử |
| CLASH-01 | Còn xung đột | Ghi mã ống, vật cản và vị trí |
| LIMIT-01 | Hết ngân sách tìm đường | Cho phép mở rộng phạm vi tìm kiếm |
| LOCK-01 | Tuyến bị khóa hoặc sửa tay | Giữ nguyên và yêu cầu xem xét |
| DOC-01 | Nhãn, viewport hoặc bảng bị tràn | Dịch vị trí, tách tờ hoặc báo cần chỉnh |

### F. Kịch bản nghiệm thu một lát cắt chức năng

- Dựng một trục thoát T-01 cho hai tầng, một nhánh dẫn và một lavabo có đầu thoát chuẩn. Đo cốt hai đầu trước và sau khi lắp chạc.
- Thêm dầm trong tệp kết cấu liên kết. Chạy lại từ cùng dữ liệu ban đầu, kiểm tra giải pháp đi vòng và từ chối phương án thiếu độ hạ.
- Thay chạc hợp lệ bằng thư viện thiếu cỡ. Sau khi hủy giao dịch, số lượng và kết nối của các phần tử có sẵn phải giữ nguyên.
- Khôi phục thư viện rồi thêm cấp lạnh, nóng, bồn cầu và phễu. Kiểm tra đủ đầu, giữ thủ công, hoàn tác, chạy lần hai và tạo một tờ P-301.
- Bàn giao mã nguồn, tệp .addin, DLL theo phiên bản, mẫu cấu hình, tệp kiểm thử được phép chia sẻ, hướng dẫn cài/gỡ và nhật ký kiểm thử. Đánh dấu rõ chức năng chưa chạy trong Revit.
