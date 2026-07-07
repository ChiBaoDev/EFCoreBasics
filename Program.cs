using EFCoreBasics.Data;
using EFCoreBasics.Repositories;
using EFCoreBasics.Services;
using EFCoreBasics.Models;
var context = new AppDbContext();
IProductRepository repository = new ProductRepository(context);
ProductService service = new ProductService(repository);

while (true)
{
    Console.WriteLine("\n===== PRODUCT MANAGEMENT =====");
    Console.WriteLine("1. Thêm sản phẩm");
    Console.WriteLine("2. Hiển thị danh sách");
    Console.WriteLine("3. Tìm sản phẩm theo ID");
    Console.WriteLine("4. Cập nhật sản phẩm");
    Console.WriteLine("5. Xóa sản phẩm");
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
        case "0":
            return;

        default:
            Console.WriteLine("Lựa chọn không hợp lệ.");
            break;
    }
}