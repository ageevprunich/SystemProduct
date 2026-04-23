using System;
using System.Collections.Generic;
using System.Threading;

namespace ProxyTask
{
    public interface IWebDownloader
    {
        string GetPage(string url);
    }

    public class RealWebServer : IWebDownloader
    {
        public string GetPage(string url)
        {
            Console.WriteLine($"[RealWebServer]: З'єднання з сервером... Завантаження сторінки {url}. Зачекайте.");

            Thread.Sleep(2000);

            return $"<html>Вміст веб-сторінки {url}</html>";
        }
    }

    public class ProxyCacheServer : IWebDownloader
    {
        private RealWebServer _realServer;

        private readonly Dictionary<string, string> _cache;

        public ProxyCacheServer()
        {
            _cache = new Dictionary<string, string>();
        }

        public string GetPage(string url)
        {
            if (_cache.ContainsKey(url))
            {
                Console.WriteLine($"[ProxyServer]: Сторінку {url} знайдено в кеші! Миттєва видача.");
                return _cache[url];
            }

            if (_realServer == null)
            {
                _realServer = new RealWebServer();
            }

            string pageContent = _realServer.GetPage(url);

            _cache[url] = pageContent;

            return pageContent;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IWebDownloader proxy = new ProxyCacheServer();

            Console.WriteLine("=== 1. Перший запит (Кеш порожній) ===");
            string page1 = proxy.GetPage("www.university.edu.ua");
            Console.WriteLine($"Результат: {page1}\n");

            Console.WriteLine("=== 2. Другий запит ТІЄЇ Ж сторінки (Працює кеш) ===");
            string page2 = proxy.GetPage("www.university.edu.ua");
            Console.WriteLine($"Результат: {page2}\n");

            Console.WriteLine("=== 3. Запит НОВОЇ сторінки (Кеш порожній для цього URL) ===");
            string page3 = proxy.GetPage("www.wikipedia.org");
            Console.WriteLine($"Результат: {page3}\n");

            Console.ReadKey();
        }
    }
}