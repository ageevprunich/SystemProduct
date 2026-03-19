using System;

namespace MailMessageBuilderTask
{
    // Product
    public class MailMessage
    {
        public string From { get; set; }
        public string To { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }

        public void Print()
        {
            Console.WriteLine("=== Електронний лист ===");
            Console.WriteLine($"Від:   {From}");
            Console.WriteLine($"Кому:  {To}");
            Console.WriteLine($"Тема:  {Subject}");
            Console.WriteLine($"Вміст: {Body}");
            Console.WriteLine("========================\n");
        }
    }

    // Interface
    public interface IMailMessageBuilder
    {
        IMailMessageBuilder SetFrom(string from);
        IMailMessageBuilder SetTo(string to);
        IMailMessageBuilder SetSubject(string subject);
        IMailMessageBuilder SetBody(string body);
        MailMessage Build();
    }

    // ConcreteBuilder
    public class MailMessageBuilder : IMailMessageBuilder
    {
        private MailMessage _mailMessage;

        public MailMessageBuilder()
        {
            Reset();
        }

        private void Reset()
        {
            _mailMessage = new MailMessage();
        }

        public IMailMessageBuilder SetFrom(string from)
        {
            _mailMessage.From = from;
            return this;
        }

        public IMailMessageBuilder SetTo(string to)
        {
            _mailMessage.To = to;
            return this;
        }

        public IMailMessageBuilder SetSubject(string subject)
        {
            _mailMessage.Subject = subject;
            return this;
        }

        public IMailMessageBuilder SetBody(string body)
        {
            _mailMessage.Body = body;
            return this;
        }


        public MailMessage Build()
        {
            MailMessage result = _mailMessage;
            Reset();
            return result;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            IMailMessageBuilder builder = new MailMessageBuilder();

            MailMessage email1 = builder
                .SetFrom("director@company.com")
                .SetTo("employee@company.com")
                .SetSubject("Нове завдання")
                .SetBody("Будь ласка, перевірте звіт до кінця дня.")
                .Build();

            email1.Print();

            MailMessage email2 = builder
                .SetTo("support@service.com")
                .SetBody("Допоможіть, у мене зник інтернет")
                .SetFrom("user123@gmail.com")
                .Build();

            email2.Print();

            Console.ReadKey();
        }
    }
}