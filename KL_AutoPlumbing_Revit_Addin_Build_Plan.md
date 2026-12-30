# KL AutoPlumbing | Kế hoạch lập trình add-in Revit

**Đích triển khai** — Revit 2024 trên Windows, C#, WPF tiếng Việt, .NET Framework 4.8. Đây là kế hoạch giao việc. Các ô chưa đánh dấu là công việc chưa nghiệm thu.

**Căn cứ** — Kế hoạch KL AutoPlumbing 3.0, trang 5–12. Giữ nguyên bảy mốc và mười tình huống kiểm thử. Mã việc, phân bổ theo ngày và cấu trúc mã nguồn dưới đây là đề xuất triển khai.

## 1. Sản phẩm cần có

Sau khi chọn nguồn, điểm xả, vùng đi ống và bộ quy tắc đã duyệt, kỹ sư có thể chạy từng lệnh hoặc chạy toàn bộ. Trình tự dựng hình là trục đứng → trục nhánh → đấu thiết bị → kiểm tra → trình bày bản vẽ. Việc kiểm tra cao độ và va chạm diễn ra ngay trong lúc chọn tuyến và lặp lại sau khi tạo phụ kiện.

**Mốc sử dụng đầu tiên V1.0.** Tại một cụm WC có lavabo, bồn cầu và phễu thu, kỹ sư chọn vị trí trục và hướng nhánh. Add-in tạo ống thật, nối các đầu bắt buộc theo hệ, lắp phụ kiện, hiển thị đầu lỗi và cho phép hoàn tác. Tuyến vướng vật cản đã nhận diện phải dừng để xử lý. Tự tìm đường vòng thuộc V1.5.

**Mốc V3.0.** Từ các vùng và đầu mối được duyệt, add-in tự chọn vị trí trục, phân cụm, phân nhánh, tìm đường, đấu nối, kiểm tra và tạo hồ sơ. Đầu không giải được phải có lý do, vị trí và phương án xem xét. Không cam kết mọi mô hình đều có nghiệm.

### Tiến độ và điều kiện bàn giao

| Bản | Công sức lập trình | Tuần hoàn thành dự kiến, tính từ khi bắt đầu | Kết quả trình diễn |
| --- | ---: | ---: | --- |
| V0.1 | 5–10 ngày | 1–2 | Nạp add-in, quét đầu nối và thử chạc trên ống dốc |
| V0.3 | 10 ngày | 3–4 | Dựng trục qua hai tầng, quản lý điểm đấu và phát hiện trùng |
| V0.5 | 10–15 ngày | 5–7 | Dựng nhánh theo hướng chọn, tính ngược cao độ và loại tuyến thiếu độ hạ |
| V1.0 | 15–20 ngày | 8–11 | Nối một cụm WC, kiểm tra kết nối vật lý và hoàn tác khi lỗi |
| V1.5 | 15–25 ngày | 11–16 | Giải lại tuyến khi vướng dầm hoặc mạng MEP trong mô hình chính và liên kết |
| V2.0 | 10–20 ngày | 13–20 | Chạy nhiều tầng, giữ phần sửa tay, tạo bộ tờ mẫu |
| V3.0 | 20–30 ngày | 17–26 | Tự chọn trục và nhánh, chạy toàn nhà và cập nhật hồ sơ |

Dự toán 85–130 ngày làm việc cho một lập trình viên, 5 ngày mỗi tuần. Kỹ sư MEP duyệt ví dụ và quy tắc song song, có sẵn tệp RVT, family và khung tên. Chốt lại tiến độ sau phép thử chạc và sau V1.0. Chưa tính thời gian xây thư viện từ đầu, phát triển bộ tính thủy lực hay hỗ trợ nhiều phiên bản Revit.

## 2. Đợt đầu tiên có thể giao ngay

| Ngày dự kiến | Người phụ trách | Việc thực hiện | Bằng chứng cuối ngày |
| --- | --- | --- | --- |
| 1 | Lập trình viên | Tạo solution, manifest, nút Quét và ghi nhật ký | Bản thử nạp được trong Revit 2024 hoặc danh sách phụ thuộc còn thiếu |
| 1–2 | Kỹ sư MEP | Chuẩn bị một tệp mẫu có ống chuẩn và bản sao bỏ ống, giữ nguyên thiết bị | Bảng ánh xạ đầu thiết bị → hệ → nhánh → trục → nguồn hoặc điểm xả |
| 2–3 | Lập trình viên | Đọc đầu nối, trạng thái kết nối, tọa độ, hướng và loại hệ | CSV đối chiếu từng đầu với bảng mẫu |
| 4–5 | Lập trình viên và MEP | Thử một chạc được duyệt và một cỡ cố ý thiếu trên ống dốc | Ảnh mặt cắt, dốc trước và sau, mã family, kết quả hoàn tác |
| 6–8 nếu cần | Lập trình viên | Xử lý các tổ hợp DN, góc, hướng bị lỗi và bổ sung kiểm tra đầu vào | Ma trận kết quả cho từng tổ hợp, nêu rõ giới hạn |
| 9–10 nếu cần | Cả nhóm | Chạy lại trên bản sao sạch, kiểm tra cài và gỡ | Gói V0.1, nhật ký chạy, danh sách trường hợp chưa hỗ trợ |

**Điểm quyết định.** Nếu Revit tạo sai kiểu chạc hoặc làm đổi dốc ngoài phạm vi cho phép, giới hạn thư viện thử ở các tổ hợp đã xác minh và sửa bộ đặt phụ kiện. Có thể tiếp tục phần trục độc lập. Chưa nghiệm thu tự đấu nhánh cho tổ hợp bị lỗi.

## 3. Danh sách việc theo thứ tự phụ thuộc

Mỗi ô đại diện cho một đầu việc có thể giao riêng. Mã trong ngoặc thể hiện công việc cần hoàn tất trước. Lập trình viên phụ trách cài đặt, kỹ sư MEP duyệt dữ liệu đầu vào và kết quả hình học.

### V0.1 · Nền tảng và thử nghiệm phụ kiện

- [ ] **A01** — Tạo dự án, cấu hình đường dẫn bộ thư viện Revit 2024, manifest và lệnh chẩn đoán. Khi thiếu thư viện, báo đường dẫn cần cấu hình.
- [ ] **A02** — Chuẩn bị tệp chuẩn hai tầng, hai cụm WC, nguồn, điểm xả, bảng DN và dốc, bản sao sạch, bộ thử thiếu family. Ghi rõ đầu nào phải nối và đầu nào được để chờ.
- [ ] **A03** (A01, A02) — Quét đầu nối theo từng thiết bị, nhận diện đầu đã nối, đầu thiếu và thiết bị từ tệp liên kết. Kết quả quét phải khớp số đầu được duyệt, kể cả đầu thiếu trong family.
- [ ] **A04** (A03) — Kiểm tra Pipe Type, Routing Preferences, DN, co, tê, chạc Y và côn. Xuất bảng gồm hệ, cỡ chính, cỡ nhánh, góc, family mong đợi và trạng thái.
- [ ] **A05** (A04) — Dựng thử một nhánh thoát dốc, chèn chạc, đọc lại đầu nối, chiều nhập dòng và dốc. Thử thiếu chạc và xác nhận không còn phần tử thừa.

### V0.3 · Trục đứng

- [ ] **B01** (A03) — Tạo lệnh chọn XY, tầng dưới, tầng trên, cốt đầu cuối, hệ, loại ống và DN. Xem trước mã trục và cốt mỗi tầng, chặn cốt đảo hoặc trùng vị trí.
- [ ] **B02** (B01) — Dựng trục cấp và thoát, giữ nguyên đoạn qua tầng không có nút đấu. Chỉ cho phép xuyên sàn tại vùng đã được duyệt.
- [ ] **B03** (B02) — Lưu mã quản lý, quan hệ tầng và dấu vết hình học. Chạy hai lần phải tạo thêm 0 trục. Nếu trục đã sửa tay, giữ nguyên và báo khác biệt.

### V0.5 · Nhánh và độ dốc

- [ ] **C01** (B03) — Cho chọn trục, tầng, cụm thiết bị và đường dẫn. Tạo nhánh cấp theo cao độ cho phép và nhánh thoát theo điểm nhận.
- [ ] **C02** (C01) — Tính dải cao độ từ điểm nhận tới đầu xa. Tại từng nút nhập, tính Z trên tim nhánh thực và trừ phần không gian lắp phụ kiện đã chiếm.
- [ ] **C03** (C02, A05) — Đặt nút rẽ trên trục, tạo nhánh, đo lại dốc từng đoạn. Kiểm tra đầu nguồn, đầu nhận và hai phía của trục vừa tách.
- [ ] **C04** (C03) — Hiển thị chiều dòng, dốc, độ hạ có sẵn, cần thiết và còn thiếu. Kiểm thử tuyến thiếu 14 mm và một tuyến tổng độ hạ đủ nhưng có đoạn ngược.

### V1.0 · Tự đấu thiết bị

- [ ] **D01** (C04) — Phân nhóm đầu theo tầng, hệ và vùng phục vụ. Tách nóng, lạnh, nước đen và nước xám theo cấu hình. Nối đầu thoát ít dư cao độ trước.
- [ ] **D02** (D01) — Sinh nhiều điểm nhập trên nhánh, loại điểm sai hướng, không đủ chiều dài lắp hoặc cắt vật cản đã biết. Chọn tuyến đơn giản hợp lệ.
- [ ] **D03** (D02, A05) — Tách ống đúng điểm 3D, lấy lại các đầu nối, đặt co, tê, chạc, côn theo thư viện. Kiểm tra đúng loại phụ kiện và không nhân đôi bẫy nước.
- [ ] **D04** (D03) — Duyệt đường kết nối vật lý về đúng nguồn hoặc điểm nhận. Bắt lỗi đầu hở, sai mạng, lắp ngược hoặc chỉ trùng tim. Đầu chờ hợp lệ phải nằm trong danh sách cho phép.
- [ ] **D05** (D04) — Thêm Xem trước, Áp dụng, Hủy và Chọn phần tử lỗi. Nếu lắp lỗi, hoàn tác cụm và bảo toàn mạng cũ. Chạy lại trên đầu vào không đổi phải tạo thêm 0 ống và 0 phụ kiện.

### V1.5 · Tự động tìm đường tránh

- [ ] **E01** (D05) — Lập chỉ mục vật cản theo từng instance liên kết và mô hình chính. Thử tệp xoay, dịch, dỡ nạp. Thiếu tệp bắt buộc phải báo chưa kiểm tra.
- [ ] **E02** (E01) — Lọc thô bằng hộp bao rồi kiểm tra khối ống, co, chạc, bảo ôn và khoảng bảo trì. Chỉ miễn tiếp xúc chủ đích tại nút nối hoặc lỗ mở đã duyệt.
- [ ] **E03** (E02) — Thử dịch nút, vòng trái hoặc phải, đổi hành lang, đổi nhánh. Với cấp, xét đổi cốt theo quy tắc. Với thoát, bắt buộc có đường hạ liên tục.
- [ ] **E04** (E03) — Tìm đường A* cục bộ khi đường đơn giản thất bại. Trạng thái giữ vị trí, dải Z, hướng đến và đoạn thẳng cần cho phụ kiện. Giới hạn thời gian và số lần thử.
- [ ] **E05** (E04) — Xếp hạng theo số đầu phục vụ, độ dự phòng, số co, chiều dài và số phần tử phải sửa. Dựng thử, kiểm tra lại và thử phương án kế nếu cần. Ghi riêng lỗi hết thời gian và lỗi thiếu cốt.

### V2.0 · Nhiều tầng và hồ sơ cơ bản

- [ ] **F01** (E05) — Chạy theo vùng hoặc tầng, báo tiến độ, cho dừng giữa các cụm. Cập nhật vật cản sau mỗi cụm. Không áp nguyên xi một tuyến cho tầng khác.
- [ ] **F02** (F01) — So sánh với lần chạy trước. Khi dời lavabo, chỉ giải lại phần phụ thuộc. Bảo toàn ống sửa tay, phần bị khóa và phần ngoài phạm vi.
- [ ] **F03** (F02) — Tạo mặt bằng cấp, thoát và mặt cắt một cụm, áp mẫu hiển thị, đặt nhãn DN, hướng chảy, cốt và dốc. Gắn mã định danh cho view, nhãn và tờ.
- [ ] **F04** (F03) — Tạo tờ chi tiết P-301 và thống kê mẫu. Kiểm tra tràn khung, nhãn chồng nhau, số lượng và chiều dài. Chạy lần hai chỉ cập nhật phần đã quản lý.

### V3.0 · Tự động toàn công trình

- [ ] **G01** (F02) — Tạo phương án trục trong hộp kỹ thuật liên tục qua tầng. Loại vị trí không đủ chỗ hoặc thiếu điểm xả. So sánh số đầu có thể phục vụ và tổng chiều dài nhánh.
- [ ] **G02** (G01) — Tự phân cụm, sinh nhánh, giải theo thứ tự ưu tiên và thử lại liên cụm khi tuyến trước cản tuyến sau. Giới hạn phạm vi được phép dựng lại.
- [ ] **G03** (G02) — Bổ sung quy tắc thông hơi, vị trí bẫy, cửa thăm và van theo sơ đồ đã duyệt. Nếu chưa đủ quy tắc, ghi rõ phạm vi chưa xác minh.
- [ ] **G04** (G03, F04) — Tạo P-001, P-1xx, P-2xx, P-3xx, P-4xx, P-5xx. Sinh sơ đồ trục theo kết nối thực. Đối chiếu số lượng, kiểm tra bản in, xuất PDF và DWG theo cấu hình.
- [ ] **G05** (G04) — Chạy bộ hồi quy trên ba mô hình khác nhau. Bàn giao mã nguồn, bản cài, hướng dẫn cài/gỡ, cấu hình mẫu, báo cáo kiểm thử và giới hạn đã biết.

## 4. Cấu trúc mã nguồn đề xuất

| Dự án | Trách nhiệm | Kiểm tra độc lập |
| --- | --- | --- |
| KL.Plumbing.Core | Đơn vị, tọa độ, hệ, đồ thị, quy tắc và tính dốc | Kiểm thử số học không cần mở Revit |
| KL.Plumbing.Routing | Chọn trục, sinh nhánh, kiểm tra không gian, A* và xếp hạng | Cùng dữ liệu và thứ tự ưu tiên cho cùng kết quả |
| KL.Plumbing.Revit2024 | Đọc mô hình, tạo ống, đặt phụ kiện, kiểm tra kết nối và hoàn tác | Tệp RVT mẫu, có và không có liên kết |
| KL.Plumbing.UI | Ribbon, WPF, xem trước và danh sách lỗi | Chọn phạm vi, hủy, đổi tài liệu, nhảy tới lỗi |
| KL.Plumbing.Docs | View, tag, sơ đồ, sheet, thống kê và xuất bản | Chạy hai lần, đối chiếu bản in với mô hình |
| KL.Plumbing.Tests | Dữ liệu giả lập, ca biên và báo cáo | Tách rõ bài thử độc lập với bài thử trong Revit |

**Dòng dữ liệu.** Bộ đọc chuyển hình học về tọa độ mô hình chính và đơn vị mm. Bộ giải dùng dữ liệu thuần, không giữ đối tượng API trong luồng nền. Cửa sổ WPF gửi yêu cầu qua ExternalEvent. Trước khi ghi, so lại tài liệu, phần tử và quyền chỉnh sửa. Nếu đầu vào đã thay đổi, yêu cầu quét lại.

**Dữ liệu tối thiểu.** Mỗi đầu nối có mã tài liệu, định danh thiết bị, vai trò, hệ, XYZ, hướng, cỡ, trạng thái và điều kiện bắt buộc. Mỗi tuyến có đỉnh XYZ, mã hệ, DN, chênh cao, phụ kiện, đối tượng bị ảnh hưởng và lý do loại. Mỗi lần chạy lưu phiên bản quy tắc và danh sách phần tử đã tạo, đã giữ, đã sửa hoặc chưa xử lý.

**Ghi vào mô hình.** Mỗi cụm dùng một TransactionGroup. Thử từng phương án trong giao dịch có thể hủy. Tạo ống, tách nhánh, lắp phụ kiện, cập nhật mô hình, đọc lại và kiểm tra. Nếu hỏng, hủy thay đổi rồi lấy lại dữ liệu. Khi giao dịch còn chờ Revit xử lý lỗi, không tiếp tục ghi. Chỉ chốt nhóm khi kiểm tra cuối đạt. Không mở giao dịch trong lúc chờ người dùng xem trước.

## 5. Kiểm thử quyết định có được ghi tuyến hay không

Với tuyến thoát, tính dốc từng đoạn theo chiều dòng bằng (Z đầu − Z cuối) / chiều dài chiếu bằng. Đoạn đứng xét riêng. Không trộn cốt tim và cốt đáy trong. Khi đổi điểm đấu trên nhánh dốc, tính lại Z tại điểm mới. Nếu hai đầu cố định, kiểm tra khép kín cao độ kể cả phần hạ do phụ kiện và đoạn đứng, tránh tính hai lần.

**Dữ liệu thử từ trang 5** — Dốc tối thiểu giả định 2%, chênh cao 110 mm, cùng cốt nhận, chưa có phần hạ bổ sung. Không dùng 2% làm mặc định cho công trình.

| Tuyến | Chiều dài chiếu bằng | Độ hạ cần | Kết quả phải trả |
| --- | ---: | ---: | --- |
| A | 5.000 mm | 100 mm | Loại do vướng dầm |
| B | 6.200 mm | 124 mm | Loại do thiếu 14 mm |
| C | 5.500 mm | 110 mm | Chỉ đạt sơ bộ. Nếu phụ kiện cần hạ thêm 5 mm thì loại và báo thiếu 5 mm |

### Ma trận nghiệm thu kế thừa từ trang 11

| Mã | Thử tại | Kết quả cần chứng minh |
| --- | --- | --- |
| T01 | D04, F01 | Hai tầng đều truy vết được mọi đầu bắt buộc đến nguồn hoặc điểm xả |
| T02 | A03 | Phân biệt đầu thiếu, sai hướng và thiết bị nằm trong liên kết. Chỉ nối vật lý qua đầu đại diện hợp lệ trong mô hình chính |
| T03 | E05 | Phân biệt đúng A, B, C và kiểm tra lại sau khi lắp |
| T04 | C04 | Không tạo tuyến ngược khi thiếu 14 mm |
| T05 | A05, D05 | Thiếu chạc hoặc thiếu khoảng lắp không làm mất kết nối cũ |
| T06 | E01 | Vật cản đúng tọa độ khi xoay hoặc dịch liên kết. Không báo đạt khi thiếu liên kết bắt buộc |
| T07 | E02 | Phát hiện va chạm ở phụ kiện hoặc bảo ôn dù tim ống không giao |
| T08 | B03, D05, F02 | Không nhân bản, giữ phần khóa, cập nhật đúng phạm vi |
| T09 | D04 | Phát hiện đầu hở hoặc sai hệ dù hình học trùng khít |
| T10 | F04, G04 | Không trùng tờ, nhãn, bảng. Khối lượng khớp mô hình |

Mỗi lần chạy ghi rõ bản Revit, tệp thử, mã ca, mong đợi, kết quả thực tế, ảnh hoặc nhật ký và trạng thái đạt, lỗi hoặc chưa chạy. Không tính ca chưa chạy là đạt. Chỉ phát hành hồ sơ cuối khi phạm vi liên quan đã được kiểm tra và kỹ sư duyệt. Phần chưa xử lý phải hiện trong báo cáo.

## 6. Lệnh giao cho AI Agent bắt đầu

> Phát triển KL AutoPlumbing cho Revit 2024 theo kế hoạch này. Trước tiên kiểm tra mã nguồn hiện có, tệp .addin, thư viện API, family và dữ liệu thử. Ghi rõ thứ gì có sẵn, thứ gì thiếu. Thực hiện A01–A05 theo thứ tự phụ thuộc. Ưu tiên một phép thử tạo ống dốc và chạc Y có thể hoàn tác. Nếu thiếu Revit, vẫn xây phần Core và kiểm thử độc lập bằng dữ liệu mẫu, đồng thời đánh dấu các phép thử RVT là chưa chạy. Bàn giao danh sách tệp thay đổi, hướng dẫn build, kết quả thực tế và lỗi còn mở. Không mô tả mô hình giả lập là bằng chứng đã chạy trong Revit. Sau mỗi mốc, tiếp tục các việc đủ điều kiện và giữ nguyên các phần người dùng đã sửa tay.
