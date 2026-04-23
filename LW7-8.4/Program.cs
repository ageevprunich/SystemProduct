using System;
using System.Collections.Generic;

namespace FlyweightTask
{
    public class BookFlyweight
    {
        public string Title { get; }
        public string Author { get; }

        public BookFlyweight(string title, string author)
        {
            Title = title;
            Author = author;
            Console.WriteLine($"[Фабрика]: Створено новий еталон для книги '{Title}'.");
        }

        public void Display(int articleNumber, int shelfNumber)
        {
            Console.WriteLine($"Артикул: {articleNumber:D5} | Полиця: {shelfNumber} | Книга: '{Title}', Автор: {Author}");
        }
    }

    public class BookFactory
    {
        private Dictionary<string, BookFlyweight> _flyweights = new Dictionary<string, BookFlyweight>();

        public BookFlyweight GetBookFlyweight(string title, string author)
        {
            string key = $"{title}_{author}";

            if (!_flyweights.ContainsKey(key))
            {
                _flyweights[key] = new BookFlyweight(title, author);
            }
            else
            {
                Console.WriteLine($"[Фабрика]: Використано ІСНУЮЧИЙ еталон для книги '{title}'.");
            }

            return _flyweights[key];
        }

        public int GetTotalFlyweightsCount()
        {
            return _flyweights.Count;
        }
    }

    public class Book
    {
        public int ArticleNumber { get; set; }
        public int ShelfNumber { get; set; }

        private BookFlyweight _bookType;

        public Book(int article, int shelf, BookFlyweight bookType)
        {
            ArticleNumber = article;
            ShelfNumber = shelf;
            _bookType = bookType;
        }

        public void ShowBookInfo()
        {
            _bookType.Display(ArticleNumber, ShelfNumber);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Система Книгарні (Шаблон Flyweight) ===\n");

            BookFactory factory = new BookFactory();
            List<Book> storeInventory = new List<Book>();

            void AddBookToStore(string title, string author, int article, int shelf)
            {
                BookFlyweight flyweight = factory.GetBookFlyweight(title, author);

                Book physicalBook = new Book(article, shelf, flyweight);
                storeInventory.Add(physicalBook);
            }

            Console.WriteLine("--- Завезення книг ---");
            AddBookToStore("1984", "Джордж Орвелл", 10001, 5);
            AddBookToStore("1984", "Джордж Орвелл", 10002, 5);
            AddBookToStore("1984", "Джордж Орвелл", 10003, 6);

            AddBookToStore("Володар Перснів", "Дж. Р. Р. Толкін", 20001, 12);
            AddBookToStore("Володар Перснів", "Дж. Р. Р. Толкін", 20002, 12);

            Console.WriteLine("\n--- Інвентаризація (Вміст полиць) ---");
            foreach (var book in storeInventory)
            {
                book.ShowBookInfo();
            }

            Console.WriteLine("\n--- Статистика пам'яті ---");
            Console.WriteLine($"Кількість фізичних примірників книг у магазині: {storeInventory.Count}");
            Console.WriteLine($"Кількість створених об'єктів у пам'яті (Flyweights): {factory.GetTotalFlyweightsCount()}");
            Console.ReadKey();
        }
    }
}