# KL AutoPlumbing V0.1 — trạng thái thực thi

Ngày 30/12/2026. Tài liệu này đối chiếu A01–A05 trong [Build Plan](./KL_AutoPlumbing_Revit_Addin_Build_Plan.md); không phải biên bản nghiệm thu Revit.

| Việc | Hiện trạng | Bằng chứng / việc còn thiếu |
| --- | --- | --- |
| A01 · nền tảng, manifest, chẩn đoán | Đã build, chưa kiểm tra sau restart Revit | `KMep.sln` build Release; manifest trỏ hotloader tại `D:\SDK_HD\kmep`. Lệnh health kiểm tra thư viện và catalogue. |
| A02 · mô hình chuẩn hai tầng và bảng quy tắc | Chưa có | RVT thử hai tầng, bản sao bỏ ống, bảng DN/dốc/đầu bắt buộc và vùng được phép cần được kỹ sư MEP duyệt. Các RVT test cũ không còn trong checkout hiện tại. |
| A03 · quét đầu nối | Đã build, chưa đối chiếu mẫu | Lệnh Quét đầu nối xuất CSV connector, tình trạng nối, hệ, cỡ, tọa độ/hướng; Revit Link đã nạp được quy về host. Chưa thể suy ra đầu bắt buộc nếu không có bảng A02. |
| A04 · catalogue và Routing Preferences | Đã build, chưa chạy trên RVT mẫu | Lệnh Kiểm tra catalogue xuất CSV fitting/types và quy tắc Pipe Type. Catalogue hiện có 131 tổ hợp PVC/PPR cấp nước; chưa có tổ hợp chạc Y/thoát được khai báo. Hai family `BMP_PVC_ConTho_D60.rfa` và `BMP_PVC_ConTho_D90.rfa` có trên máy nhưng chưa được xác nhận trong catalogue. |
| A05 · nhánh thoát dốc và chạc Y | Chưa chạy | Không tạo ống/chạc trong dự án thật đang mở. Cần RVT thử, Pipe Type và chạc đúng cỡ/góc đã duyệt, phép thử thiếu phụ kiện và kết quả rollback. |

## Kiểm thử độc lập đã chạy

- `dotnet msbuild KMep.sln /t:Rebuild /p:Configuration=Release /v:minimal`: thành công với host, Water và core .NET Framework 4.8.
- `KLPlumbingCore/DrainSlopeTests.cs`: 5/5 kịch bản, gồm ví dụ thiếu 14 mm, thiếu thêm 5 mm ở phụ kiện và đoạn dốc ngược. Dốc 2% chỉ là đầu vào kiểm thử, không phải mặc định thiết kế.
- DLL host và Water đã cài có SHA-256 trùng bản build. Điều này **không** chứng minh lệnh đã chạy đúng trong Revit.

## Điều kiện để tiếp tục nghiệm thu

1. Tệp RVT thử được phép sửa, bản sao sạch và bảng ánh xạ thiết bị → hệ → nhánh → trục → nguồn/điểm xả.
2. Bảng quy tắc được duyệt: DN, dốc, chiều nhập dòng, family chạc Y, góc và chiều dài lắp.
3. Chạy lệnh quét, kiểm tra catalogue, chèn thử chạc và thiếu chạc trong bản sao RVT; lưu kết quả, ảnh mặt cắt, số phần tử trước/sau rollback.

Chưa đánh dấu A01–A05 là nghiệm thu xong. Các mốc B–G phụ thuộc vào dữ liệu và kiểm thử này; không suy diễn các tính năng chưa chạy từ kết quả tính dốc độc lập.
