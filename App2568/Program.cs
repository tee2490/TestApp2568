using App2568.Services;

var ps = new ProductService();

while (true)
{
    Console.Clear();

    Console.WriteLine("===== PRODUCT MANAGEMENT =====");
    Console.WriteLine("1. Generate Products");
    Console.WriteLine("2. Add Product");
    Console.WriteLine("3. Edit Product");
    Console.WriteLine("4. Delete Product");
    Console.WriteLine("5. Shopping Cart");
    Console.WriteLine("6. Inventory Report");
    Console.WriteLine("7. Summary Report");
    Console.WriteLine("8. Display");
    Console.WriteLine("0. Exit");
    Console.WriteLine("==============================");

    Console.Write("Select menu: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            // สุ่มข้อมูลสินค้า
            ps.Mock();
            ps.Display();
            break;

        case "2":
            // เพิ่มสินค้า
            ps.Create();
            break;

        case "3":
            // แก้ไขสินค้า
            ps.Edit();
            break;

        case "4":
            // ลบสินค้า
            ps.Delete();
            break;

        case "5":
            // เลือกสินค้าเข้าตะกร้า
            ps.ShoppingCart();
            break;


        case "6":
            // รายงานสินค้าคงคลัง
            ps.Report();
            break;


        case "7":
            // สรุปข้อมูล
            ps.SummaryReport();
            break;

        case "8":
            ps.Display(); break;

        case "0":
            return;

        default:
            Console.WriteLine("Invalid menu");
            break;
    }

    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}