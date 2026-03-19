using System;

namespace FactoryMethodLab
{
    // Product
    abstract class CustomFile
    {
        public abstract void Open();
    }

    // ConcreteProductA 
    class TextFile : CustomFile
    {
        public override void Open()
        {
            Console.WriteLine("Відкрито текстовий файл (.txt). Можна редагувати текст.");
        }
    }

    // ConcreteProductB
    class GraphicFile : CustomFile
    {
        public override void Open()
        {
            Console.WriteLine("Відкрито графічний файл (.png). Можна переглядати зображення.");
        }
    }

    // Creator
    abstract class FileCreator
    {
        public abstract CustomFile FactoryMethod();
    }

    // ConcreteCreatorA 
    class TextFileCreator : FileCreator
    {
        public override CustomFile FactoryMethod()
        {
            return new TextFile();
        }
    }

    // ConcreteCreatorB
    class GraphicFileCreator : FileCreator
    {
        public override CustomFile FactoryMethod()
        {
            return new GraphicFile();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 

            Console.WriteLine("=== Програма створення файлів (Factory Method) ===");
            Console.WriteLine("Виберіть тип файлу для створення:");
            Console.WriteLine("1 - Текстовий файл");
            Console.WriteLine("2 - Графічний файл");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            FileCreator creator = null;

            switch (choice)
            {
                case "1":
                    creator = new TextFileCreator();
                    break;
                case "2":
                    creator = new GraphicFileCreator();
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Завершення роботи.");
                    return;
            }

            CustomFile file = creator.FactoryMethod();

            Console.WriteLine($"\nУспішно створено об'єкт класу: {file.GetType().Name}");

            file.Open();

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}