using ConsoleApp1.Models;

namespace ConsoleApp1.Models;

// كلاس يمثل عملية شراء
public class Purchase
{
    // رقم عملية الشراء
    public int Id { get; set; }

    // العميل الذي قام بالشراء
    public Customer Customer { get; set; }

    // قائمة الكتب التي تم شراؤها
    public List<Book> Books { get; set; }
        = new List<Book>();
}