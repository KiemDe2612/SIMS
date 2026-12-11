# Vì sao có 106.744 enrolment thay vì 100.010

Nguồn: truy vấn `SIMSDb_Evidence` ngày 10/12/2026 và mã `DbInitializer.cs`, `LargeDatasetSeeder.cs`.
`Enrollment.csv` (chế độ CSV) là bản sao của bảng này. Chênh lệch không phải do CSV: chính DB hiện có 106.744 dòng.

| Nguồn | Môn | Sinh viên | Số dòng | CreatedAt (UTC) |
|---|---|---|---:|---|
| LargeDatasetSeeder (10.000 SV × 10) | LC001–LC500 | LD | 100.000 | 04/12 20:45–20:46 |
| DbInitializer, dữ liệu mẫu | PRN211, PRJ301 | 5 SV SE mẫu | 10 | 04/12 20:45 |
| DbInitializer, lần khởi động sau | PRN211, PRJ301 | 3.333 SV `LD` khoa SE | 6.666 | 04/12 20:57 |
| DbInitializer, sau khi import CSV | PRN211, PRJ301 | 34 SV SE được import | 68 | 05/12 09:06 |
| **Tổng** | | | **106.744** | |

- 100.010 = 100.000 + 10 là con số ngay sau khi seed lần đầu.
- 6.734 dòng thêm = 6.666 + 68, đều ở PRN211 và PRJ301.
- Không có dòng trùng (StudentId, CourseId, SemesterId) và không có dòng soft-delete.

**Nguyên nhân:** mỗi lần ứng dụng khởi động, `DbInitializer.SeedUsersAndRolesAsync` ghi danh **mọi** sinh viên khoa SE vào PRN211 và PRJ301 nếu chưa có (PRJ301 kèm điểm ngẫu nhiên). Nó áp dụng cả cho sinh viên sinh ra hoặc import sau đó, không chỉ 5 sinh viên mẫu.

Đây là hành vi của code sản phẩm, nên xem như một lỗi cần ghi nhận. Chưa sửa.
