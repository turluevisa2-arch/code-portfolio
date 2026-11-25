using System;
class Program
{
    static void Main()
    {
        Book book = new Book("Мастер и Маргарита", "Михаил Булгаков", 6000);

        book.Read(490);
    }
}
class Book
{
   
    public string Title { get; set; }
    public string Author { get; set; }
    public int Pages { get; set; }

    
    private int pagesRead;

    
    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
        pagesRead = 0;
    }

   
    public void Read(int pages)
    {
        if (pagesRead + pages > Pages)
        {
            Console.WriteLine("Нельзя прочитать больше, чем доступно!");
            return;
        }

        pagesRead += pages;
        Console.WriteLine($"Вы прочитали {pages} страниц из {Pages}.");
    }
}

