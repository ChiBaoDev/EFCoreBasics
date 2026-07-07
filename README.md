# EFCoreBasics - Day 01

## Cấu trúc project

```
EFCoreBasics
│
├── Data
│   └── AppDbContext.cs
│
├── Models
│   └── Student.cs
│
├── Migrations
│
├── Program.cs
│
└── EFCoreBasics.csproj
```

## Cài đặt

Clone project

```bash
git clone <link-repository>
```

Di chuyển vào thư mục project

```bash
cd EFCoreBasics
```

Khôi phục package

```bash
dotnet restore
```

## Tạo Migration

Tạo migration đầu tiên

```bash
dotnet ef migrations add InitialCreate
```

Nếu thay đổi Entity thì tạo migration mới

```bash
dotnet ef migrations add AddCreatedAt
```

## Cập nhật Database

```bash
dotnet ef database update
```

## Chạy chương trình

```bash
dotnet run
```

## Kiến thức học được

- Hiểu ORM và Entity Framework Core.
- Biết tạo Entity.
- Biết tạo DbContext.
- Biết khai báo DbSet.
- Biết cấu hình Connection String.
- Biết tạo Migration.
- Biết cập nhật Database bằng Migration.

## Kết quả

- Tạo project Console thành công.
- Kết nối PostgreSQL bằng EF Core.
- Tạo bảng từ Entity.
- Chạy Migration thành công.
- Thêm trường CreatedAt và cập nhật Database.
