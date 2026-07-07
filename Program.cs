using EFCoreBasics.Data;
using EFCoreBasics.Repositories;
using EFCoreBasics.Services;
using EFCoreBasics.Models;
var context = new AppDbContext();
IProductRepository repository = new ProductRepository(context);
ProductService service = new ProductService(repository);
ICategoryRepository categoryRepository = new CategoryRepository(context);
CategoryService categoryService = new CategoryService(categoryRepository);
while (true)
{
    Console.WriteLine("\n===== PRODUCT MANAGEMENT =====");
    Console.WriteLine("1. Thêm sản phẩm");
    Console.WriteLine("2. Hiển thị danh sách");
    Console.WriteLine("3. Tìm sản phẩm theo ID");
    Console.WriteLine("4. Cập nhật sản phẩm");
    Console.WriteLine("5. Xóa sản phẩm");
    Console.WriteLine("6. Hiển thị danh sách có phân trang");
    Console.WriteLine("7. Thêm dữ liệu mẫu");
    Console.WriteLine("8. Hiển thị sản phẩm kèm Category");

    Console.WriteLine("\n===== CATEGORY MANAGEMENT =====");
    Console.WriteLine("9. Thêm Category");
    Console.WriteLine("10. Hiển thị Category");
    Console.WriteLine("11. Cập nhật Category");
    Console.WriteLine("12. Xóa Category");

    Console.WriteLine("0. Thoát");

    Console.Write("Chọn: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
        {
                Console.Write("Tên sản phẩm: ");
                string? name = Console.ReadLine();

                Console.Write("Giá: ");
                decimal price = decimal.Parse(Console.ReadLine()!);

                Console.Write("Số lượng: ");
                int stock = int.Parse(Console.ReadLine()!);

                await service.AddProductAsync(new Product
                {
                    Name = name!,
                    Price = price,
                    Stock = stock,
                    CreatedAt = DateTime.UtcNow
                });

                Console.WriteLine("Thêm thành công.");
            break;
        }
        case "2":
        {
                var products = await service.GetAllProductsAsync();

                foreach (var product in products)
                {
                    Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {product.Stock}");
                }
            break;
        }
        case "3":
        {
                Console.Write("Nhập ID: ");

                int id = int.Parse(Console.ReadLine()!);

                var product = await service.GetProductByIdAsync(id);

                if (product == null)
                {
                    Console.WriteLine("Không tìm thấy sản phẩm.");
                }
                else
                {
                    Console.WriteLine($"Tên: {product.Name}");
                    Console.WriteLine($"Giá: {product.Price}");
                    Console.WriteLine($"Tồn kho: {product.Stock}");
                }
            break;
        }
        case "4":
        {
                Console.Write("Nhập ID cần sửa: ");

                int id = int.Parse(Console.ReadLine()!);

                var product = await service.GetProductByIdAsync(id);

                if (product == null)
                {
                    Console.WriteLine("Không tìm thấy sản phẩm.");
                    break;
                }

                Console.Write("Tên mới: ");
                product.Name = Console.ReadLine()!;

                Console.Write("Giá mới: ");
                product.Price = decimal.Parse(Console.ReadLine()!);

                Console.Write("Số lượng mới: ");
                product.Stock = int.Parse(Console.ReadLine()!);

                await service.UpdateProductAsync(product);

                Console.WriteLine("Cập nhật thành công.");
            break;
        }
        case "5":
        {
                 Console.Write("Nhập ID cần xóa: ");

                int id = int.Parse(Console.ReadLine()!);

                var product = await service.GetProductByIdAsync(id);

                if (product == null)
                {
                    Console.WriteLine("Không tìm thấy sản phẩm.");
                    break;
                }

                await service.DeleteProductAsync(product);

                Console.WriteLine("Xóa thành công.");
            break;
        }
        case "6":
        {
                Console.Write("Nhập từ khóa tìm kiếm (bỏ trống nếu không tìm kiếm): ");
                string? search = Console.ReadLine();

                Console.Write("Nhập số trang: ");
                int page = int.Parse(Console.ReadLine()!);

                Console.Write("Nhập số lượng sản phẩm trên mỗi trang: ");
                int pageSize = int.Parse(Console.ReadLine()!);

                Console.Write("Sắp xếp theo (Name, Price, Stock) hoặc bỏ trống: ");
                string? sortBy = Console.ReadLine();

                var pagedProducts = await service.GetPagedProductsAsync(search, page, pageSize, sortBy);

                if (pagedProducts.Count == 0)
                {
                    Console.WriteLine("Không có sản phẩm nào.");
                }
                else
                {
                    foreach (var product in pagedProducts)
                    {
                        Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} - {product.Stock}");
                    }
                }
            break;
        }
        case "7":
        {
            var products = new List<Product>
            {
                new Product { Name = "iPhone 15", Price = 25000000, Stock = 10, CreatedAt = DateTime.UtcNow },
                new Product { Name = "iPhone 14", Price = 20000000, Stock = 8, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Samsung Galaxy S24", Price = 22000000, Stock = 12, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Samsung Galaxy A55", Price = 9000000, Stock = 20, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Xiaomi 14", Price = 17000000, Stock = 15, CreatedAt = DateTime.UtcNow },
                new Product { Name = "OPPO Reno 12", Price = 11000000, Stock = 18, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Vivo V30", Price = 10500000, Stock = 14, CreatedAt = DateTime.UtcNow },
                new Product { Name = "MacBook Air M3", Price = 32000000, Stock = 6, CreatedAt = DateTime.UtcNow },
                new Product { Name = "MacBook Pro M4", Price = 48000000, Stock = 4, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Dell XPS 13", Price = 35000000, Stock = 7, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Asus ROG Strix", Price = 38000000, Stock = 5, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Lenovo Legion 5", Price = 29000000, Stock = 9, CreatedAt = DateTime.UtcNow },
                new Product { Name = "iPad Air", Price = 18000000, Stock = 11, CreatedAt = DateTime.UtcNow },
                new Product { Name = "Apple Watch Series 10", Price = 12000000, Stock = 16, CreatedAt = DateTime.UtcNow },
                new Product { Name = "AirPods Pro 2", Price = 6000000, Stock = 25, CreatedAt = DateTime.UtcNow }
            };

            foreach (var product in products)
            {
                await service.AddProductAsync(product);
            }

            Console.WriteLine("Đã thêm 15 sản phẩm mẫu.");
            break;
        }
        case "8":
        {
            var products = await service.GetProductsIncludeCategoryAsync();

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"{product.Id} - {product.Name} - " +
                    $"Category: {product.Category?.Name ?? "Chưa có"}"
                );
            }

            break;
        }
        case "9":
        {
            Console.Write("Tên Category: ");
            string name = Console.ReadLine()!;

            await categoryService.AddAsync(new Category
            {
                Name = name
            });

            Console.WriteLine("Thêm Category thành công.");
            break;
        }

        case "10":
        {
            var categories = await categoryService.GetAllAsync();

            foreach (var category in categories)
            {
                Console.WriteLine(
                    $"{category.Id} - {category.Name} - Số sản phẩm: {category.Products.Count}"
                );
            }

            break;
        }

        case "11":
        {
            Console.Write("Nhập Category ID cần sửa: ");
            int id = int.Parse(Console.ReadLine()!);

            var category = await categoryService.GetByIdAsync(id);

            if (category == null)
            {
                Console.WriteLine("Không tìm thấy Category.");
                break;
            }

            Console.Write("Tên mới: ");
            category.Name = Console.ReadLine()!;

            await categoryService.UpdateAsync(category);

            Console.WriteLine("Cập nhật Category thành công.");
            break;
        }

        case "12":
        {
            Console.Write("Nhập Category ID cần xóa: ");
            int id = int.Parse(Console.ReadLine()!);

            var category = await categoryService.GetByIdAsync(id);

            if (category == null)
            {
                Console.WriteLine("Không tìm thấy Category.");
                break;
            }

            try
            {
                await categoryService.DeleteAsync(category);

                Console.WriteLine("Xóa Category thành công.");
            }
            catch (Exception)
            {
                Console.WriteLine(
                    "Không thể xóa Category vì Category này đang có Product."
                );
            }

            break;
        }
        case "0":
            return;

        default:
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
    }
}