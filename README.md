# EF Core Basics - Day 03

## Mục tiêu

- Tìm hiểu cách sử dụng LINQ với Entity Framework Core.
- Thực hiện tìm kiếm dữ liệu theo từ khóa.
- Sắp xếp dữ liệu theo nhiều tiêu chí.
- Thực hiện phân trang (Pagination).
- Hiểu cách sử dụng IQueryable, CountAsync() và ToListAsync().

---

## Kiến thức áp dụng

- LINQ
- Where()
- OrderBy()
- Skip()
- Take()
- CountAsync()
- ToListAsync()
- IQueryable
- Search không phân biệt chữ hoa/thường
- Pagination

---

## Chức năng

- Hiển thị danh sách sản phẩm.
- Thêm sản phẩm.
- Tìm kiếm sản phẩm theo tên.
- Sắp xếp theo:
  - Name
  - Price
  - Stock
- Phân trang bằng Page và PageSize.
- Kết hợp Search + Sort + Pagination.

---

## Cấu trúc xử lý

```
Products
    ↓
IQueryable
    ↓
Search (Where)
    ↓
Sort (OrderBy)
    ↓
Pagination (Skip, Take)
    ↓
ToListAsync()
    ↓
Hiển thị kết quả
```

---

## Cách chạy

```bash
dotnet restore
dotnet ef database update
dotnet run
```

---

## Menu chương trình

```text
1. Hiển thị tất cả sản phẩm
2. Thêm sản phẩm
3. Cập nhật sản phẩm
4. Xóa sản phẩm
5. Tìm sản phẩm theo Id
6. Search + Pagination
7. Thêm dữ liệu mẫu
0. Thoát
```

---

## Dữ liệu mẫu

Case 7 sẽ tự thêm 15 sản phẩm để dễ kiểm thử các chức năng Search, Sort và Pagination.

Ví dụ:

- iPhone 15
- Samsung Galaxy S24
- MacBook Air M3
- Dell XPS 13
- AirPods Pro 2
- Apple Watch Series 10
- ...

---

# Test Cases



| STT | Chức năng                    | Input                                             | Kết quả mong đợi                                                | Kết quả |
| --- | ------------------------------ | ------------------------------------------------- | ------------------------------------------------------------------- | --------- |
| 1   | Hiển thị tất cả sản phẩm | Search: rỗng, Page: 1, PageSize: 15, Sort: rỗng | Hiển thị toàn bộ 15 sản phẩm, sắp xếp theo Name mặc định | Pass      |
| 2   | Tìm kiếm sản phẩm          | Search:`iphone`, Page: 1, PageSize: 10          | Hiển thị iPhone 15 và iPhone 14                                  | Pass      |
| 3   | Sắp xếp theo Name            | Sort:`name`                                     | Danh sách sắp xếp theo tên A → Z                               | Pass      |
| 4   | Sắp xếp theo Price           | Sort:`price`                                    | Danh sách sắp xếp theo giá tăng dần                           | Pass      |
| 5   | Sắp xếp theo Stock           | Sort:`stock`                                    | Danh sách sắp xếp theo số lượng tồn kho tăng dần           | Pass      |
| 6   | Phân trang                    | Page: 2, PageSize: 5                              | Hiển thị đúng 5 sản phẩm của trang thứ 2                    | Pass      |
| 7   | Search + Pagination            | Search:`samsung`, Page: 1, PageSize: 1          | Hiển thị 1 sản phẩm Samsung ở trang đầu                      | Pass      |
| 8   | Không tìm thấy dữ liệu    | Search:`nokia`, Page: 1, PageSize: 5            | Hiển thị thông báo "Không có sản phẩm nào."                | Pass      |
| 9   | Trang không tồn tại         | Page: 100, PageSize: 5                            | Không trả về dữ liệu                                           | Pass      |

## Repository

```
EFCoreBasics
│
├── Data
├── Models
├── Repositories
│   ├── IProductRepository.cs
│   └── ProductRepository.cs
├── Services
│   └── ProductService.cs
├── Program.cs
└── README.md
```
