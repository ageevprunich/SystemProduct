using System;
using System.Collections.Generic;

namespace CompositeTask
{

    public interface IShape
    {
        void Draw(int depth);
    }

    public class Circle : IShape
    {
        private string _name;
        public Circle(string name) => _name = name;

        public void Draw(int depth)
        {
            Console.WriteLine(new String('-', depth) + $" Малюємо коло: {_name}");
        }
    }

    public class Rectangle : IShape
    {
        private string _name;
        public Rectangle(string name) => _name = name;

        public void Draw(int depth)
        {
            Console.WriteLine(new String('-', depth) + $" Малюємо прямокутник: {_name}");
        }
    }

    public class Line : IShape
    {
        private string _name;
        public Line(string name) => _name = name;

        public void Draw(int depth)
        {
            Console.WriteLine(new String('-', depth) + $" Малюємо лінію: {_name}");
        }
    }

    public class CompositeShape : IShape
    {
        private string _name;

        private List<IShape> _children = new List<IShape>();

        public CompositeShape(string name) => _name = name;

        public void Add(IShape shape)
        {
            _children.Add(shape);
        }

        public void Remove(IShape shape)
        {
            _children.Remove(shape);
        }

        public void Draw(int depth)
        {
            Console.WriteLine(new String('-', depth) + $" + Група фігур [{_name}]:");

            foreach (IShape shape in _children)
            {
                shape.Draw(depth + 2);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== Графічний редактор (Composite Pattern) ===\n");

            IShape circle1 = new Circle("Сонце");
            IShape rect1 = new Rectangle("Будинок");
            IShape line1 = new Line("Горизонт");

            CompositeShape treeGroup = new CompositeShape("Дерево");
            treeGroup.Add(new Circle("Крона дерева"));
            treeGroup.Add(new Line("Стовбур"));

            CompositeShape mainPicture = new CompositeShape("Головний малюнок");
            mainPicture.Add(circle1);
            mainPicture.Add(rect1);
            mainPicture.Add(line1);
            mainPicture.Add(treeGroup); 

            mainPicture.Draw(0);

            Console.ReadKey();
        }
    }
}