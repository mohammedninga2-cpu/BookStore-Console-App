using ConsoleApp1.Models;

// =====================================
// قائمة لتخزين الكتب داخل البرنامج
// =====================================
List<Book> books = new List<Book>();

// =====================================
// متغير للتحكم في تشغيل البرنامج
// =====================================
bool isRunning = true;

// =====================================
// لوب تفضل شغالة لحد ما المستخدم يختار Exit
// =====================================
// =====================================
// قائمة لتخزين العملاء
// =====================================
List<Customer> customers = new List<Customer>();
// =====================================
// قائمة لتخزين عمليات الشراء
// =====================================
List<Purchase> purchases = new List<Purchase>();
while (isRunning)
{
    Console.WriteLine("\n===== Book Store Menu =====");
    Console.WriteLine("1- Add Book");
    Console.WriteLine("2- List Books");
    Console.WriteLine("3- Search Book");
    Console.WriteLine("4- Remove Book");
    Console.WriteLine("5- Add Customer");
    Console.WriteLine("6- List Customers");
    Console.WriteLine("7- Create Purchase");
    Console.WriteLine("8- Total Revenue");
    Console.WriteLine("10- Best Selling Book");
    Console.WriteLine("11- Top Customer");
    Console.WriteLine("13- Filter By Category");
Console.WriteLine("14- Filter By Author");
Console.WriteLine("15- Filter By Price Range");
Console.WriteLine("16- Exit");

    Console.Write("Choose Option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":

            
            // إضافة كتاب جديد
            

            int id;
           Console.Write("Enter Book ID: ");

            // التأكد أن المستخدم أدخل رقم صحيح
            while (!int.TryParse(Console.ReadLine(), out id))
            {
                Console.WriteLine("Invalid ID, Please Enter Number");
                Console.Write("Enter Book ID: ");
            }

            // قراءة اسم الكتاب
            Console.Write("Enter Book Title: ");
            string? title = Console.ReadLine();

            // قراءة اسم المؤلف
            Console.Write("Enter Author Name: ");
            string? author = Console.ReadLine();

            // قراءة التصنيف
            Console.Write("Enter Category: ");
            string? category = Console.ReadLine();

            decimal price;

            Console.Write("Enter Price: ");

            // التأكد أن السعر رقم صحيح
            while (!decimal.TryParse(Console.ReadLine(), out price))
            {
                Console.WriteLine("Invalid Price");
                Console.Write("Enter Price: ");
            }

            int stock;

            Console.Write("Enter Stock: ");

            // التأكد أن المخزون رقم صحيح
            while (!int.TryParse(Console.ReadLine(), out stock))
            {
                Console.WriteLine("Invalid Stock");
                Console.Write("Enter Stock: ");
            }

            // إنشاء كائن جديد من Book
            Book book = new Book()
            {
                Id = id,
                Title = title,
                Author = author,
                Category = category,
                Price = price,
                Stock = stock
            };

            // إضافة الكتاب داخل القائمة
            books.Add(book);

            Console.WriteLine("Book Added Successfully");

            break;

        case "2":

    
            // عرض جميع الكتب
            

            if (books.Count == 0)
            {
                Console.WriteLine("No Books Found");
            }
            else
            {
                foreach (Book b in books)
                {
                    Console.WriteLine(
                        $"ID: {b.Id} | " +
                        $"Title: {b.Title} | " +
                        $"Author: {b.Author} | " +
                        $"Category: {b.Category} | " +
                        $"Price: {b.Price} | " +
                        $"Stock: {b.Stock}");
                }
            }

            break;

        case "3":

            
            // البحث عن كتاب بالاسم
            

            Console.Write("Enter Book Title To Search: ");

            string? searchTitle = Console.ReadLine();

            Book? foundBook = books.FirstOrDefault
            (
                b => b.Title.Equals(searchTitle,
                StringComparison.OrdinalIgnoreCase)
            );

            if (foundBook != null)
            {
                Console.WriteLine(
                    $"Found -> {foundBook.Title} | {foundBook.Author} | {foundBook.Price}");
            }
            else
            {
                Console.WriteLine("Book Not Found");
            }

            break;

        case "4":

            
            // حذف كتاب باستخدام الـ ID

            int removeId;

            Console.Write("Enter Book ID To Remove: ");

            while (!int.TryParse(Console.ReadLine(), out removeId))
            {
                Console.WriteLine("Invalid ID");
                Console.Write("Enter Book ID To Remove: ");
            }

            Book? bookToRemove =
                books.FirstOrDefault(b => b.Id == removeId);

            if (bookToRemove != null)
            {
                books.Remove(bookToRemove);

                Console.WriteLine("Book Removed Successfully");
            }
            else
            {
                Console.WriteLine("Book Not Found");
            }

            break;




case "5":

    
    // إضافة عميل جديد

    int customerId;

    Console.Write("Enter Customer ID: ");

    while (!int.TryParse(Console.ReadLine(), out customerId))
    {
        Console.WriteLine("Invalid ID");

        Console.Write("Enter Customer ID: ");
    }

    Console.Write("Enter Customer Name: ");
    string? customerName = Console.ReadLine();

    Console.Write("Enter Customer Email: ");
    string? customerEmail = Console.ReadLine();

    // إنشاء عميل جديد
    Customer customer = new Customer()
    {
        Id = customerId,
        Name = customerName,
        Email = customerEmail
    };

    // إضافة العميل للقائمة
    customers.Add(customer);

    Console.WriteLine("Customer Added Successfully");

    break;

case "6":

    // =====================================
    // عرض جميع العملاء
    // =====================================

    if (customers.Count == 0)
    {
        Console.WriteLine("No Customers Found");
    }
    else
    {
        foreach (Customer c in customers)
        {
            Console.WriteLine(
                $"ID: {c.Id} | " +
                $"Name: {c.Name} | " +
                $"Email: {c.Email}");
        }
    }

    break;

case "7":

    // =====================================
    // إنشاء عملية شراء
    // =====================================

    Console.Write("Enter Customer ID: ");

   int purchaseCustomerId;

    while (!int.TryParse(Console.ReadLine(), out purchaseCustomerId))
    {
        Console.WriteLine("Invalid ID");
    }

    // البحث عن العميل
   Customer? selectedCustomer =
    customers.FirstOrDefault(c => c.Id == purchaseCustomerId);

   if (selectedCustomer == null)
    {
        Console.WriteLine("Customer Not Found");
        break;
    }

    // إنشاء فاتورة جديدة
    Purchase purchase = new Purchase()
    {
        Id = purchases.Count + 1,
       Customer = selectedCustomer
    };

    bool addMoreBooks = true;

    while (addMoreBooks)
    {
        Console.Write("Enter Book ID: ");

        int bookId;

        while (!int.TryParse(Console.ReadLine(), out bookId))
        {
            Console.WriteLine("Invalid Book ID");
        }

        // البحث عن الكتاب
        Book? selectedBook =
            books.FirstOrDefault(b => b.Id == bookId);

        if (selectedBook == null)
        {
            Console.WriteLine("Book Not Found");
        }
        else if (selectedBook.Stock <= 0)
        {
            Console.WriteLine("Book Out Of Stock");
        }
        else
        {
            // إضافة الكتاب للفاتورة
            purchase.Books.Add(selectedBook);

            // تقليل المخزون
            selectedBook.Stock--;

            Console.WriteLine("Book Added To Purchase");
        }

        Console.Write("Add Another Book? (y/n): ");

        string? answer = Console.ReadLine();

        if (answer?.ToLower() != "y")
        {
            addMoreBooks = false;
        }
    }

    purchases.Add(purchase);

    Console.WriteLine("Purchase Created Successfully");

    break;
   
case "8":

    // =====================================
    // حساب إجمالي الإيرادات
    // =====================================

    decimal totalRevenue = 0;

    foreach (Purchase p in purchases)
    {
        foreach (Book b in p.Books)
        {
            totalRevenue += b.Price;
        }
    }

    Console.WriteLine($"Total Revenue = {totalRevenue}");

    break;
 
case "10":

    // =====================================
    // أكثر كتاب مبيعاً
    // =====================================

    if (purchases.Count == 0)
    {
        Console.WriteLine("No Purchases Found");
        break;
    }

    var bestSellingBook =
        purchases
        .SelectMany(p => p.Books)
        .GroupBy(b => b.Title)
        .OrderByDescending(g => g.Count())
        .FirstOrDefault();

    if (bestSellingBook != null)
    {
        Console.WriteLine(
            $"Best Selling Book = {bestSellingBook.Key}");
    }

    break;

case "11":

    // =====================================
    // أفضل عميل
    // =====================================

    if (purchases.Count == 0)
    {
        Console.WriteLine("No Purchases Found");
        break;
    }

    var topCustomer =
        purchases
        .GroupBy(p => p.Customer.Name)
        .OrderByDescending(g => g.Count())
        .FirstOrDefault();

    if (topCustomer != null)
    {
        Console.WriteLine(
            $"Top Customer = {topCustomer.Key}");
    }

    break;
case "13":

    // =====================================
    // البحث حسب التصنيف
    // =====================================

    Console.Write("Enter Category: ");

    string? categoryFilter = Console.ReadLine();

    var categoryBooks =
        books.Where(b =>
            b.Category != null &&
            b.Category.Equals(categoryFilter,
            StringComparison.OrdinalIgnoreCase));

    foreach (Book b in categoryBooks)
    {
        Console.WriteLine($"{b.Title} - {b.Category}");
    }

    break;

case "14":

    // =====================================
    // البحث حسب المؤلف
    // =====================================

    Console.Write("Enter Author Name: ");

    string? authorFilter = Console.ReadLine();

    var authorBooks =
        books.Where(b =>
            b.Author != null &&
            b.Author.Equals(authorFilter,
            StringComparison.OrdinalIgnoreCase));

    foreach (Book b in authorBooks)
    {
        Console.WriteLine($"{b.Title} - {b.Author}");
    }

    break;

case "15":

    // =====================================
    // البحث حسب نطاق السعر
    // =====================================

    Console.Write("Enter Min Price: ");

    decimal minPrice =
        decimal.Parse(Console.ReadLine()!);

    Console.Write("Enter Max Price: ");

    decimal maxPrice =
        decimal.Parse(Console.ReadLine()!);

    var priceBooks =
        books.Where(b =>
            b.Price >= minPrice &&
            b.Price <= maxPrice);

    foreach (Book b in priceBooks)
    {
        Console.WriteLine(
            $"{b.Title} - {b.Price}");
    }

    break;


    case "16":

    // =====================================
    // الخروج من البرنامج
    // =====================================

    isRunning = false;

    Console.WriteLine("Good Bye");

    break;

        default:

         
            // اختيار غير صحيح
           

            Console.WriteLine("Invalid Choice");

            break;
    }
}