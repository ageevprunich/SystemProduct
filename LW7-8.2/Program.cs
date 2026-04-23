using System;

namespace DecoratorTask
{
    public abstract class IceCream
    {
        public abstract string GetDescription();
        public abstract double GetCost();
    }

    public class PlainIceCream : IceCream
    {
        public override string GetDescription()
        {
            return "Вершкове морозиво";
        }

        public override double GetCost()
        {
            return 50.0; // Базова ціна морозива
        }
    }

    public abstract class IceCreamDecorator : IceCream
    {
        protected IceCream _iceCream;

        public IceCreamDecorator(IceCream iceCream)
        {
            _iceCream = iceCream;
        }

        public override string GetDescription()
        {
            return _iceCream.GetDescription();
        }

        public override double GetCost()
        {
            return _iceCream.GetCost();
        }
    }


    public class ChocolateSyrup : IceCreamDecorator
    {
        public ChocolateSyrup(IceCream iceCream) : base(iceCream) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", з шоколадним сиропом";
        }

        public override double GetCost()
        {
            return base.GetCost() + 15.0; // Додаємо 15 грн за шоколад
        }
    }

    public class Sprinkles : IceCreamDecorator
    {
        public Sprinkles(IceCream iceCream) : base(iceCream) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", з кольоровою посипкою";
        }

        public override double GetCost()
        {
            return base.GetCost() + 10.0; // Додаємо 10 грн за посипку
        }
    }

    public class FreshFruit : IceCreamDecorator
    {
        public FreshFruit(IceCream iceCream) : base(iceCream) { }

        public override string GetDescription()
        {
            return base.GetDescription() + ", зі свіжими фруктами";
        }

        public override double GetCost()
        {
            return base.GetCost() + 25.0; // Додаємо 25 грн за фрукти
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Конструктор морозива (Decorator) ===\n");

            IceCream myIceCream = new PlainIceCream();
            Console.WriteLine("Замовлення 1:");
            Console.WriteLine($"Склад: {myIceCream.GetDescription()}");
            Console.WriteLine($"Ціна:  {myIceCream.GetCost()} грн\n");

            myIceCream = new ChocolateSyrup(myIceCream);

            myIceCream = new Sprinkles(myIceCream);

            Console.WriteLine("Замовлення 2 (Після додавання інгредієнтів):");
            Console.WriteLine($"Склад: {myIceCream.GetDescription()}");
            Console.WriteLine($"Ціна:  {myIceCream.GetCost()} грн\n");

            IceCream megaIceCream = new FreshFruit(new ChocolateSyrup(new Sprinkles(new PlainIceCream())));
            Console.WriteLine("Замовлення 3 (Мега-морозиво):");
            Console.WriteLine($"Склад: {megaIceCream.GetDescription()}");
            Console.WriteLine($"Ціна:  {megaIceCream.GetCost()} грн\n");

            Console.ReadKey();
        }
    }
}