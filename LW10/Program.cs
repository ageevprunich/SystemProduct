using System;
using System.Collections.Generic;

namespace CommandTask
{
 
    public class TextDocument
    {
        public string Content { get; set; } = "";
        public string Clipboard { get; set; } = "";

        public void Insert(int index, string text)
        {
            if (index < 0 || index > Content.Length) index = Content.Length;
            Content = Content.Insert(index, text);
            Console.WriteLine($"[Документ]: Вставлено '{text}'. Поточний текст: \"{Content}\"");
        }

        public string Delete(int index, int length)
        {
            if (index < 0 || index >= Content.Length) return "";
            if (index + length > Content.Length) length = Content.Length - index;

            string deletedText = Content.Substring(index, length);
            Content = Content.Remove(index, length);
            Console.WriteLine($"[Документ]: Видалено '{deletedText}'. Поточний текст: \"{Content}\"");
            return deletedText;
        }

        public void Copy(int index, int length)
        {
            if (index < 0 || index >= Content.Length) return;
            if (index + length > Content.Length) length = Content.Length - index;

            Clipboard = Content.Substring(index, length);
            Console.WriteLine($"[Документ]: Скопійовано '{Clipboard}' в буфер обміну.");
        }
    }

    public interface ICommand
    {
        void Execute();
        void UnExecute();
    }

    public class InsertCommand : ICommand
    {
        private readonly TextDocument _document;
        private readonly int _index;
        private readonly string _text;

        public InsertCommand(TextDocument doc, int index, string text)
        {
            _document = doc;
            _index = index;
            _text = text;
        }

        public void Execute() => _document.Insert(_index, _text);

        public void UnExecute() => _document.Delete(_index, _text.Length);
    }

    public class DeleteCommand : ICommand
    {
        private readonly TextDocument _document;
        private readonly int _index;
        private readonly int _length;
        private string _deletedText;

        public DeleteCommand(TextDocument doc, int index, int length)
        {
            _document = doc;
            _index = index;
            _length = length;
        }

        public void Execute()
        {
            _deletedText = _document.Delete(_index, _length);
        }

        public void UnExecute()
        {
            _document.Insert(_index, _deletedText);
        }
    }

    public class CopyCommand : ICommand
    {
        private readonly TextDocument _document;
        private readonly int _index;
        private readonly int _length;
        private string _previousClipboard;

        public CopyCommand(TextDocument doc, int index, int length)
        {
            _document = doc;
            _index = index;
            _length = length;
        }

        public void Execute()
        {
            _previousClipboard = _document.Clipboard;
            _document.Copy(_index, _length);
        }

        public void UnExecute()
        {
            _document.Clipboard = _previousClipboard;
            Console.WriteLine($"[Документ]: Буфер обміну відновлено до '{_previousClipboard}'.");
        }
    }

    public class EditorApp
    {
        public TextDocument Document { get; } = new TextDocument();

        private readonly Stack<ICommand> _undoStack = new Stack<ICommand>();
        private readonly Stack<ICommand> _redoStack = new Stack<ICommand>();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear();
        }

        public void Undo()
        {
            if (_undoStack.Count > 0)
            {
                Console.WriteLine("\n--- Скасування дії (Undo) ---");
                ICommand cmd = _undoStack.Pop();
                cmd.UnExecute();
                _redoStack.Push(cmd);
            }
            else
            {
                Console.WriteLine("Немає дій для скасування.");
            }
        }

        public void Redo()
        {
            if (_redoStack.Count > 0)
            {
                Console.WriteLine("\n--- Повтор дії (Redo) ---");
                ICommand cmd = _redoStack.Pop();
                cmd.Execute();
                _undoStack.Push(cmd);
            }
            else
            {
                Console.WriteLine("Немає дій для повтору.");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            EditorApp app = new EditorApp();
            Console.WriteLine("=== Текстовий редактор ===\n");

            app.ExecuteCommand(new InsertCommand(app.Document, 0, "Привіт"));
            app.ExecuteCommand(new InsertCommand(app.Document, 6, " Світ!"));

            app.ExecuteCommand(new CopyCommand(app.Document, 7, 4));

            app.ExecuteCommand(new DeleteCommand(app.Document, 6, 6));

            app.Undo(); // Відновлює " Світ!"
            app.Undo(); // Відновлює стан буфера обміну до порожнього
            app.Undo(); // Видаляє " Світ!" (скасовує другу вставку)

            app.Redo(); // Знову вставляє " Світ!"

            Console.ReadKey();
        }
    }
}