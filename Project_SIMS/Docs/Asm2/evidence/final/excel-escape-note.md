# Chống formula injection khi xuất file

- **CSV** (`CsvExporter.EscapeCell`): có escape. Ô bắt đầu bằng `= + - @` được thêm dấu `'` phía trước. Ảnh: `excel-export-csv-escaped.png`.
- **XLSX** (`ExcelExporter`): **không có** bước escape. Giá trị được ghi dạng chuỗi nên Excel hiển thị nguyên văn, không tính công thức (cả 4 ô có `HasFormula = False`). Ảnh: `excel-export-xlsx-text.png`.

Cách chụp: bản sao tạm của `SIMSDb_Evidence`, đổi tên 4 sinh viên thành `=1+1`, `+SUM(A1:A2)`, `-2+3`, `@SUM(1,1)`; xuất bằng chính chức năng Export của ứng dụng; mở bằng Microsoft Excel, lọc cột Họ tên để hiện 4 dòng; cắt ảnh giữ thanh công thức và bảng. Bản sao DB đã xóa.
