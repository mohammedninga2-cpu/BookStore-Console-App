// اسم الـ Namespace الخاص بالموديلز
namespace ConsoleApp1.Models;

// كلاس يمثل الكتاب
public class Book
{
    // رقم الكتاب
    public int Id { get; set; }

    // اسم الكتاب
    public string Title { get; set; }

    // اسم المؤلف
    public string Author { get; set; }

    // تصنيف الكتاب
    public string Category { get; set; }

    // سعر الكتاب
    public decimal Price { get; set; }

    // عدد النسخ المتاحة
    public int Stock { get; set; }
}
