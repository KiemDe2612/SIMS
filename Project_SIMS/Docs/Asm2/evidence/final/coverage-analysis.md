# Coverage: dòng chưa chạy (commit 441d33f, coverlet.runsettings của lần chạy 317)

Nguồn: `coverage.cobertura.xml` của lần chạy 410 test (410 đạt) lúc 13:11 ngày 11/12/2026 (2918/3551 dòng, 1329/1916 nhánh), commit 441d33f cộng bản sửa DEF-002, DEF-003 và 5 file test chưa commit.

## 1. 16 dòng đã kiểm chứng ở bản cũ: vẫn CHƯA chạy (hits = 0)

| File | Dòng | Vì sao |
|---|---|---|
| `PdfExporter.cs` | 91–94, 96–104 (13 dòng) | Vòng ghi từng môn vào bảng PDF. Các test xuất bảng điểm đều cho danh sách enrolment rỗng nên vòng lặp không chạy. |
| `IEnrollmentObserver.cs` | 5, 7 (2 dòng) | Thuộc tính `StudentId`, `CourseId` của record `EnrollmentCreatedEvent`: không observer nào đọc. |
| `ImportDtos.cs` | 11 (1 dòng) | Thuộc tính `RowNumber` của record `StudentImportRow`: giá trị được gán nhưng không nơi nào đọc lại qua thuộc tính này. |

`PdfExporter.cs` còn thêm dòng 7 chưa chạy (tổng 14 dòng trong file).

Ba dòng cuối là thuộc tính record không được đọc, không phải nhánh nghiệp vụ.

## 2. Các file còn nhiều dòng chưa chạy

`RepositoryListQueryServices.cs` (100 dòng, trước đây không dòng nào chạy) nay đã chạy đủ 100/100 nhờ `PagingQueryServiceCsvTests`.

| File | Dòng chưa chạy / tổng | Vì sao chưa test | Test nên thêm |
|---|---|---|---|
| `ExportService.cs` | 243 / 393 | Không test nào gọi `ExportCoursesAsync`, `ExportEnrollmentsBySemesterAsync`, `ExportCourseGradesAsync` (0 dòng chạy). | Unit test cho 3 phương thức này, có dữ liệu thật trong mock và cả CSV, Excel, PDF. |
| `StudentsController.cs` | 72 / 134 | Integration test gọi danh sách, Export, Import và tạo sinh viên hợp lệ; `Edit`, `Delete` chưa được gọi. | Integration test Admin sửa, xóa sinh viên và tạo không hợp lệ. |
| `CoursesController.cs` | 82 / 101 | Integration test chỉ mở `/Courses`; `Edit`, `Delete` và 3 action export chưa chạy. | Integration test CRUD môn học và 3 endpoint export. |
| `StudentPortalController.cs` | 41 / 67 | Integration test chỉ mở `Profile`; `Enroll`, `Drop` và 2 action export chưa chạy. | Integration test sinh viên đăng ký, hủy môn và tải bảng điểm. |
| `FacultyController.cs` | 37 / 90 | `ExportGrades` chưa được gọi qua HTTP; `SaveGrades` và các nhánh kiểm tra file upload mới chạy một phần. | Integration test lưu điểm, xuất bảng điểm, upload sai định dạng hoặc file rỗng. |
| `ExcelExporter.cs` | 15 / 51 | `ExportIntegrityTests` đi qua phần ghi dữ liệu, nhưng danh sách sinh viên chỉ có giá trị chuỗi: các nhánh null, int, double, decimal, DateTime (dòng 32–50) chưa chạy. | Unit test `ExcelExporter.ExportAsync` với các kiểu int, double, decimal, DateTime, null. |
