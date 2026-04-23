using System;
using System.Collections.Generic;

namespace InterpreterTask
{

    class Context
    {
        Dictionary<string, int> variables;

        public Context()
        {
            variables = new Dictionary<string, int>();
        }

        public int GetVariable(string name)
        {
            return variables[name];
        }

        public void SetVariable(string name, int value)
        {
            if (variables.ContainsKey(name))
                variables[name] = value;
            else
                variables.Add(name, value);
        }
    }

    interface IExpression
    {
        int Interpret(Context context);
    }

    class NumberExpression : IExpression
    {
        string name;

        public NumberExpression(string variableName)
        {
            name = variableName;
        }

        public int Interpret(Context context)
        {
            return context.GetVariable(name);
        }
    }

    class MultiplyExpression : IExpression
    {
        IExpression leftExpression;
        IExpression rightExpression;

        public MultiplyExpression(IExpression left, IExpression right)
        {
            leftExpression = left;
            rightExpression = right;
        }

        public int Interpret(Context context)
        {
            return leftExpression.Interpret(context) * rightExpression.Interpret(context);
        }
    }

    class DivideExpression : IExpression
    {
        IExpression leftExpression;
        IExpression rightExpression;

        public DivideExpression(IExpression left, IExpression right)
        {
            leftExpression = left;
            rightExpression = right;
        }

        public int Interpret(Context context)
        {
            int rightValue = rightExpression.Interpret(context);

            if (rightValue == 0)
            {
                throw new DivideByZeroException("Помилка: Ділення на нуль!");
            }

            return leftExpression.Interpret(context) / rightValue;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Context context = new Context();

            int x = 10;
            int y = 4;
            int z = 2;

            context.SetVariable("x", x);
            context.SetVariable("y", y);
            context.SetVariable("z", z);

            Console.WriteLine("=== Інтерпретатор математичних виразів ===");
            Console.WriteLine("Значення змінних: x = 10, y = 4, z = 2");
            Console.WriteLine("Обчислюємо вираз: (x * y) / z\n");

           
            IExpression multiplyExpr = new MultiplyExpression(new NumberExpression("x"), new NumberExpression("y"));

            IExpression divideExpr = new DivideExpression(multiplyExpr, new NumberExpression("z"));

            int result = divideExpr.Interpret(context);

            Console.WriteLine($"Результат: {result}");

            Console.ReadKey();
        }
    }
}