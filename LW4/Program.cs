using System;
using System.Threading;
using System.Threading.Tasks;

namespace SingletonTask
{
    public sealed class Service
    {
        private static readonly Lazy<Service> _instance = new Lazy<Service>(() => new Service());

        private bool _isWorking = false;

        public static Service Instance
        {
            get { return _instance.Value; }
        }

        private Service()
        {
            Console.WriteLine("[Система]: Екземпляр Service створено.\n");
        }

        public void DoWork(string message)
        {
            _isWorking = true;
            Console.WriteLine($"[Service]: Початок виконання завдання: \"{message}\"");

            Thread.Sleep(5000);

            Console.WriteLine($"[Service]: Завдання \"{message}\" завершено.");
            _isWorking = false;
        }

        public string GetStatus()
        {
            return _isWorking ? "Working" : "Idle";
        }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Демонстрація шаблону Singleton ===");

            Console.WriteLine($"Статус до початку: {Service.Instance.GetStatus()}");

            Task workTask = Task.Run(() => Service.Instance.DoWork("Обробка великого масиву даних"));

            Thread.Sleep(100);

            Console.WriteLine($"Статус під час роботи: {Service.Instance.GetStatus()}");

            await workTask;

            Console.WriteLine($"Статус після завершення: {Service.Instance.GetStatus()}");

            Console.WriteLine("\n--- Перевірка на Singleton ---");
            Service service1 = Service.Instance;
            Service service2 = Service.Instance;

            if (ReferenceEquals(service1, service2))
            {
                Console.WriteLine("service1 та service2 вказують на один і той самий об'єкт у пам'яті. Singleton працює!");
            }
            else
            {
                Console.WriteLine("Помилка! Створено різні об'єкти.");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}