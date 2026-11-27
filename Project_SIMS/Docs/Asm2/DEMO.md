# Kịch bản demo 5 phút

Chuẩn bị: SQL Server chạy được, chuỗi kết nối đúng trong `SIMS.Web/appsettings.json`. Để demo dữ liệu lớn, đặt `Seed:LargeDataset:Enabled` thành `true`
và chạy ứng dụng một lần (khoảng vài chục giây) rồi chạy lại bình thường.

| Phút | Việc làm | Điều cần chỉ ra |
|---|---|---|
| 0:00 | Đăng nhập `admin@sims.com` / `Admin@123` | Menu theo vai trò, giao diện dùng được trên điện thoại (thu nhỏ cửa sổ) |
| 0:45 | **Sinh viên**: gõ `LD0100` vào ô tìm kiếm, bấm Lọc, đổi sắp xếp, sang trang 2 | Phân trang, tìm kiếm, sắp xếp chạy trong cơ sở dữ liệu; dòng "Hiển thị x–y trong tổng số N" |
| 1:45 | **Sinh viên → Nhập từ CSV**, chọn `Docs/Asm2/sample-data/students-100.csv`; sau đó tải lại cùng tệp | Lần 1: đã nhập 100. Lần 2: 0 nhập, 100 dòng bị bỏ qua kèm lý do "already exists" |
| 2:30 | **Báo cáo điểm → Xếp hạng theo học kỳ**, chọn "Spring 2026", đổi thang điểm | Thống kê, top sinh viên, hạng đồng điểm dùng chung số hạng |
| 3:15 | Đăng xuất, đăng nhập `faculty@sims.com` / `Faculty@123`, mở **Môn phụ trách → Nhập điểm**, thử nhập CSV `StudentId,Grade` có một dòng điểm 11 | Dòng lỗi được báo, dòng hợp lệ vẫn lưu; AuditLog ghi một dòng cho lần nhập |
| 4:00 | Thử mở địa chỉ báo cáo của môn do giảng viên khác phụ trách | Bị chuyển tới trang từ chối truy cập (kiểm tra quyền sở hữu môn) |
| 4:30 | Chạy `python scripts/run_tests_with_evidence.py` | Tổng số test, pass/fail, coverage, bảng test case trong `Docs/Asm2/evidence/` |
