using System;

namespace AdapterTask
{
    public interface IMessageSender
    {
        void Send(string message, string recipient);
    }

    public class EmailSender : IMessageSender
    {
        public void Send(string message, string recipient)
        {
            Console.WriteLine($"[Email] Відправлено: '{message}' | Одержувач: {recipient}");
        }
    }

    public class SmsSender
    {
        public void SendSms(string text, string phoneNumber)
        {
            Console.WriteLine($"[SMS] Відправлено: '{text}' | Номер: {phoneNumber}");
        }
    }

    public class TelegramSender
    {
        public void SendTelegram(string text, string username)
        {
            Console.WriteLine($"[Telegram] Відправлено: '{text}' | Користувач: @{username}");
        }
    }

    public class SmsAdapter : IMessageSender
    {
        private readonly SmsSender _smsSender;

        public SmsAdapter(SmsSender smsSender)
        {
            _smsSender = smsSender;
        }

        public void Send(string message, string recipient)
        {
            _smsSender.SendSms(message, recipient);
        }
    }

    public class TelegramAdapter : IMessageSender
    {
        private readonly TelegramSender _telegramSender;

        public TelegramAdapter(TelegramSender telegramSender)
        {
            _telegramSender = telegramSender;
        }

        public void Send(string message, string recipient)
        {
            _telegramSender.SendTelegram(message, recipient);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Робота стандартного відправника ===");

            IMessageSender sender1 = new EmailSender();
            sender1.Send("Привіт, це звичайний лист!", "ivan@example.com");

            Console.WriteLine("\n=== Використання Адаптерів ===");

            SmsSender adapteeSms = new SmsSender();
            IMessageSender sender2 = new SmsAdapter(adapteeSms);
            sender2.Send("Ваше замовлення відправлено.", "+380991234567");

            TelegramSender adapteeTelegram = new TelegramSender();
            IMessageSender sender3 = new TelegramAdapter(adapteeTelegram);
            sender3.Send("Зустріч переноситься на 15:00.", "ivan_ivanov");

            Console.ReadKey();
        }
    }
}