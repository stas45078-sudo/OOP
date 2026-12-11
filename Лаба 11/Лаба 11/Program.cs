using System;
using System.Globalization;
using System.Text;
using ProductionNamespace;

public class Program
{
    public static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        string choice;
        do
        {
            Console.WriteLine(@"Лабораторная работа №11 (Вариант 9). Коллекции
1. Задание 1. Необобщённая коллекция Queue
2. Задание 2. Обобщённая коллекция Stack<T>
3. Задание 3. Сравнение времени поиска (Queue<T>, Dictionary<K,T>)
4. Выход");
            Console.Write("Выберите пункт: ");
            choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    QueueDemo.Run();
                    break;
                case "2":
                    StackDemo.Run();
                    break;
                case "3":
                    TestCollectionsDemo.Run();
                    break;
                case "4":
                    Console.WriteLine("Выход из программы");
                    break;
                default:
                    Console.WriteLine("Неверный ввод");
                    Console.WriteLine();
                    break;
            }
        } while (choice != "4");
    }
}
