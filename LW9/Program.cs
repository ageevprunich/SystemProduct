using System;

namespace ChainOfResponsibilityTask
{

    public class SupportTicket
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public int DifficultyLevel { get; set; }

        public SupportTicket(int id, string description, int difficultyLevel)
        {
            Id = id;
            Description = description;
            DifficultyLevel = difficultyLevel;
        }
    }

    abstract class SupportHandler
    {
        protected SupportHandler successor;

        public void SetSuccessor(SupportHandler successor)
        {
            this.successor = successor;
        }

        public abstract void HandleRequest(SupportTicket ticket);
    }

    class BasicSupport : SupportHandler
    {
        public override void HandleRequest(SupportTicket ticket)
        {
            if (ticket.DifficultyLevel <= 3)
            {
                Console.WriteLine($"[Базовий спеціаліст] вирішив запит #{ticket.Id}: \"{ticket.Description}\"");
            }
            else if (successor != null)
            {
                Console.WriteLine($"[Базовий спеціаліст] Заскладно. Передаю запит #{ticket.Id} на середній рівень...");
                successor.HandleRequest(ticket);
            }
        }
    }

    class MidLevelSupport : SupportHandler
    {
        public override void HandleRequest(SupportTicket ticket)
        {
            if (ticket.DifficultyLevel > 3 && ticket.DifficultyLevel <= 6)
            {
                Console.WriteLine($"[Середній спеціаліст] вирішив запит #{ticket.Id}: \"{ticket.Description}\"");
            }
            else if (successor != null)
            {
                Console.WriteLine($"[Середній спеціаліст] Заскладно. Передаю запит #{ticket.Id} на старший рівень...");
                successor.HandleRequest(ticket);
            }
        }
    }

    class SeniorSupport : SupportHandler
    {
        public override void HandleRequest(SupportTicket ticket)
        {
            if (ticket.DifficultyLevel > 6)
            {
                Console.WriteLine($"[Старший спеціаліст] вирішив запит #{ticket.Id}: \"{ticket.Description}\"");
            }
            else if (successor != null)
            {
                successor.HandleRequest(ticket);
            }
            else
            {
                Console.WriteLine($"[Система] Запит #{ticket.Id} не може бути оброблений жодним спеціалістом.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SupportHandler basicSupport = new BasicSupport();
            SupportHandler midSupport = new MidLevelSupport();
            SupportHandler seniorSupport = new SeniorSupport();

            basicSupport.SetSuccessor(midSupport);
            midSupport.SetSuccessor(seniorSupport);

            SupportTicket[] tickets = {
                new SupportTicket(1, "Забув пароль", 1),
                new SupportTicket(2, "Програма зависає при формуванні звіту", 5),
                new SupportTicket(3, "Впав головний сервер бази даних", 10),
                new SupportTicket(4, "Як змінити аватарку?", 2),
                new SupportTicket(5, "Помилка синхронізації API", 7)
            };

            Console.WriteLine("=== Робота служби технічної підтримки ===\n");

            foreach (var ticket in tickets)
            {
                Console.WriteLine($"--- Отримано новий запит: Складність {ticket.DifficultyLevel} ---");
                basicSupport.HandleRequest(ticket);
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}