## Mục tiêu

Xây dựng một bộ addin MEP thống nhất trên Revit 2024, có thể mở rộng từ chức năng cấp nước hiện có sang các công cụ cho piping, duct/HVAC và electrical, với kiến trúc chung, báo cáo, hoàn tác và kiểm thử nhất quán.

## Hiện trạng cần kế thừa

- Addin hiện chỉ có một lệnh cấp nước chính, nhưng đã có lõi route 3D, planner, kiểm tra va chạm host/link, catalogue phụ kiện và chuỗi kiểm thử Revit.
- Có hai manifest/DLL/lớp Application phân tách: bản PlumbingPro thử nghiệm và bản SupplyRouter đã phát triển.
- Bộ code chính chạy .NET Framework 4.8, Revit 2024, đơn vị mm; thư viện parametric Bình Minh là dependency bắt buộc.
- Cơ chế nạp family, tạo phần tử trong transaction group, rollback và sinh báo cáo JSON cần trở thành nền tảng chung thay vì sao chép cho từng subsystem.

## Kiến trúc đề xuất

1. Gom ribbon thành tab `KMep` duy nhất, các panel: `General`, `Plumbing`, `Piping`, `HVAC`, `Electrical`, `Validation`, `Reports`.
2. Tách runtime thành các project/namespace rõ ràng:
   - `KMep.Core`: UI, transaction, selection, geometry, report, logging, link checks.
   - `KMep.Plumbing`: supply, sanitary, drain, vent.
   - `KMep.HVAC`: duct, air terminal, flex duct, duct fittings.
   - `KMep.Electrical`: cable tray, conduit, electrical equipment/fixtures.
   - `KMep.Catalogue`: quản lý catalogue, family, kích thước và phụ kiện.
3. Chuẩn hóa một pipeline chung: chọn đối tượng -> đọc hệ/kích thước/connector -> validate -> lập tuyến -> va chạm -> preview -> transaction group -> kiểm tra sau tạo -> báo cáo.
4. Giữ cấu trúc dữ liệu route/report độc lập khỏi Revit API để planner và validator có thể chạy unit test.
5. Mỗi lệnh phải hỗ trợ: xem trước, hủy an toàn, hoàn tác một lần, thông điệp lỗi cụ thể, lưu report JSON và chọn nhanh phần tử vừa tạo.

## Giai đoạn triển khai

### Giai đoạn 1 - Nền tảng addin

- Hợp nhất hai bản Application/manifest hiện có thành một entry point duy nhất.
- Chuẩn hóa ribbon, settings, logging, report folder, transaction helpers và load/missing dependency handling.
- Thêm command health check để kiểm tra Revit 2024, thư viện Bình Minh, catalogue và manifest.
- Giữ lệnh supply hiện tại là tính năng backward-compatible đầu tiên.

### Giai đoạn 2 - Plumbing/Piping mở rộng

- Hoàn thiện cấp nước: đa hệ, điểm dẫn, phụ kiện, pipe type và kiểm tra catalogue.
- Thêm đấu nối thoát: sanitary, vent, storm/drain trong giới hạn vật liệu và family đã chứng thực.
- Thêm công cụ slope/pitch, kiểm tra continuity, pipe-to-pipe/pipe-to-fixture và phát hiện đoạn lệch hệ.
- Chưa thực hiện hydraulic sizing hoặc ký duyệt TCVN làm tính năng mặc định; chỉ thêm như module opt-in sau khi có nguồn tiêu chuẩn và công thức được kiểm chứng.

### Giai đoạn 3 - HVAC

- Tạo duct route 3D dựa trên duct type/size/connector.
- Hỗ trợ rectangular/round duct, duct fittings, air terminal và nhánh/tee/reducer theo catalogue.
- Tính clearance, tránh host/link obstacles, corner/offset/45° elbow và kiểm tra liên tục connector.
- Thêm tự chọn level/offset và kiểm tra hệ Supply/Return/Exhaust.

### Giai đoạn 4 - Electrical

- Hỗ trợ route cable tray/conduit từ equipment/fixture đến network/endpoint.
- Thêm lựa chọn tray/conduit type, kích thước, offset, bend/elbow/fittings và bend radius tối thiểu.
- Kiểm tra filled area/cable capacity chỉ ở phạm vi cảnh báo nếu dữ liệu load/cable chưa đầy đủ.
- Hợp nhất route preview và clash/report với pipeline chung.

### Giai đoạn 5 - Công cụ chung MEP

- Clash review nâng cao cho host và linked models, report phần tử theo ElementId.
- Model audit: kiểm tra connector trống, hệ sai, kích thước không có trong catalogue, pipe/duct/tray không liên tục.
- Bulk route/connection có thao tác xác nhận từng bước, đặt giới hạn batch và rollback toàn batch khi lỗi.
- Xuất báo cáo CSV/JSON cho route, fittings, kích thước, va chạm và hệ thống.

## Kiểm thử

- Unit test planner/geometry cho mọi hệ, không phụ thuộc Revit model.
- Integration test trên tài liệu thử riêng cho supply, drain, duct, tray/conduit và link xoay.
- Test rollback: số phần tử trước/sau mỗi ca phải giữ nguyên khi route thất bại.
- Test catalogue: material, system, size, fitting và family type.
- Test giao diện: Ribbon, manifest, nút addin, settings, preview, selection, cancellation.
- Tạo bộ mẫu smoke test cho Revit 2024 và lưu kết quả JSON/CSV theo từng build.

## Điều kiện hoàn thành

- Một DLL/manifest chính, không còn đăng ký trùng lệnh.
- Mỗi công cụ MEP đi qua cùng pipeline validate/preview/transaction/report.
- Build sạch trên Revit 2024/.NET 4.8.
- Không có route mơ hồ: kết quả chỉ báo PASS khi connector, continuity, system và clash đều đạt.
- Tài liệu cài đặt, danh mục công cụ, giới hạn/unsupported cases và quy trình rollback được cập nhật.

## Trạng thái thực thi hiện tại

- **Đã triển khai:** nền tảng ribbon thống nhất, panel General/Plumbing/Validation/HVAC/Electrical, command health check và audit connector cấp nước.
- **Đã kế thừa:** router cấp nước 3D với 124/124 integration cases đã có báo cáo.
- **Đã xác minh độc lập:** planner đạt 1.022 assertions trong 81 scenarios.
- **Chưa kích hoạt:** HVAC và Electrical sẽ chỉ mở khi có catalogue, family và integration tests riêng; build hiện giữ nút trạng thái để tránh cung cấp route chưa chứng thực.
- **Chưa triển khai:** sanitary/drain/vent, sizing/thủy lực TCVN và bulk routing; các module này cần thiết kế, catalogue và kiểm thử riêng.
