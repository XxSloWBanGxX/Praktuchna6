using System;
using System.Collections;
using System.Collections.Generic;

namespace FileSystemCompositeIterator
{
    // Базовий компонент
    abstract class FileSystemComponent
    {
        public string Name { get; set; }

        protected FileSystemComponent(string name)
        {
            Name = name;
        }

        public abstract void Print(string indent);
        public abstract int GetSize();

        public virtual void Add(FileSystemComponent component)
        {
            throw new NotSupportedException("Неможливо додати компонент до файлу.");
        }

        public virtual void Remove(FileSystemComponent component)
        {
            throw new NotSupportedException("Неможливо видалити компонент з файлу.");
        }
    }

    // Листок — файл
    class MyFile : FileSystemComponent
    {
        private int size;

        public MyFile(string name, int size) : base(name)
        {
            this.size = size;
        }

        public override void Print(string indent)
        {
            Console.WriteLine($"{indent}Файл: {Name} ({size} КБ)");
        }

        public override int GetSize()
        {
            return size;
        }
    }

    // Композит — папка
    class Directory : FileSystemComponent, IEnumerable<FileSystemComponent>
    {
        private List<FileSystemComponent> components = new List<FileSystemComponent>();

        public Directory(string name) : base(name)
        {
        }

        public override void Add(FileSystemComponent component)
        {
            components.Add(component);
        }

        public override void Remove(FileSystemComponent component)
        {
            components.Remove(component);
        }

        public override void Print(string indent)
        {
            Console.WriteLine($"{indent}Папка: {Name} (Розмір: {GetSize()} КБ)");

            foreach (var component in components)
            {
                component.Print(indent + "   ");
            }
        }

        public override int GetSize()
        {
            int totalSize = 0;

            foreach (var component in components)
            {
                totalSize += component.GetSize();
            }

            return totalSize;
        }

        // Ітератор для прямого обходу елементів папки
        public IEnumerator<FileSystemComponent> GetEnumerator()
        {
            foreach (var component in components)
            {
                yield return component;

                if (component is Directory dir)
                {
                    foreach (var nested in dir)
                    {
                        yield return nested;
                    }
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Створення файлової системи
            Directory root = new Directory("Root");

            MyFile readme = new MyFile("readme.txt", 1);
            MyFile config = new MyFile("config.sys", 2);

            Directory apps = new Directory("Apps");
            apps.Add(new MyFile("game.exe", 500));
            apps.Add(new MyFile("editor.exe", 300));

            Directory music = new Directory("Music");
            music.Add(new MyFile("song.mp3", 5));

            root.Add(readme);
            root.Add(apps);
            root.Add(music);
            root.Add(config);

            // Вивід дерева
            Console.WriteLine("ДЕРЕВО ФАЙЛОВОЇ СИСТЕМИ:");
            root.Print("");

            // Загальний розмір
            Console.WriteLine();
            Console.WriteLine($"Загальний розмір папки Root: {root.GetSize()} КБ");

            // Обхід через ітератор
            Console.WriteLine();
            Console.WriteLine("ОБХІД ЕЛЕМЕНТІВ ЗА ДОПОМОГОЮ ІТЕРАТОРА:");
            foreach (var component in root)
            {
                Console.WriteLine($"{component.Name} - {component.GetSize()} КБ");
            }
        }
    }
}