using System;
using System.Collections;
using System.Linq;

namespace ProductionNamespace
{
    public static class QueueDemo
    {
        private static Queue items = new Queue();

        public static void Run()
        {
            string choice;
            do
            {
                Console.WriteLine(@"Задание 1. Коллекция Queue (System.Collections)
1. Создать очередь (ДСЧ)
2. Перебор элементов очереди (foreach)
3. Добавить объект в очередь (Enqueue)
4. Удалить объект из очереди (Dequeue)
5. Запрос 1: количество и сумма работников по виду
6. Запрос 2: цеха заданной фабрики
7. Запрос 3: фабрики, основанные не ранее заданного года
8. Клонирование очереди
9. Сортировка очереди
10. Поиск элемента
11. Назад");
                Console.Write("Выберите пункт: ");
                choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        CreateItems();
                        break;
                    case "2":
                        if (CheckItems())
                            PrintItems("Содержимое очереди (от начала к концу):");
                        break;
                    case "3":
                        AddItem();
                        break;
                    case "4":
                        RemoveItem();
                        break;
                    case "5":
                        if (CheckItems())
                            ProductionQueries.PrintCountByKind(items.Cast<Production>());
                        break;
                    case "6":
                        if (CheckItems())
                            ProductionQueries.PrintShopsOfFactory(items.Cast<Production>());
                        break;
                    case "7":
                        if (CheckItems())
                            ProductionQueries.PrintFactoriesByYear(items.Cast<Production>());
                        break;
                    case "8":
                        if (CheckItems())
                            RunCloneDemo();
                        break;
                    case "9":
                        if (CheckItems())
                            SortItems();
                        break;
                    case "10":
                        if (CheckItems())
                            RunSearchMenu();
                        break;
                    case "11":
                        break;
                    default:
                        Console.WriteLine("Неверный ввод");
                        break;
                }
                Console.WriteLine();
            } while (choice != "11");
        }

        private static bool CheckItems()
        {
            if (items.Count == 0)
            {
                Console.WriteLine("Очередь пуста. Сначала создайте очередь или добавьте объекты");
                return false;
            }
            return true;
        }

        private static void CreateItems()
        {
            var count = ProductionFactory.ReadItemsCount();
            if (count == 0)
                return;
            items = new Queue();
            foreach (var item in ProductionFactory.GenerateItems(count))
            {
                items.Enqueue(item);
            }
            Console.WriteLine("Очередь создана (объекты сформированы датчиком случайных чисел)");
            PrintItems("Содержимое очереди (от начала к концу):");
        }

        private static void PrintItems(string title)
        {
            Console.WriteLine(title);
            var index = 0;
            foreach (Production item in items)
            {
                Console.Write(index + ". ");
                item.Show();
                index++;
            }
        }

        private static void AddItem()
        {
            var item = ProductionFactory.CreateFromMenu();
            if (item == null)
                return;
            items.Enqueue(item);
            Console.WriteLine("Объект добавлен в конец очереди. Элементов в очереди: " + items.Count);
        }

        private static void RemoveItem()
        {
            if (!CheckItems())
                return;
            var item = (Production)items.Dequeue();
            Console.WriteLine("Из начала очереди удалён объект:");
            item.Show();
            Console.WriteLine("Элементов в очереди: " + items.Count);
        }

        private static void RunCloneDemo()
        {
            var shallowClone = (Queue)items.Clone();
            var deepClone = new Queue();
            foreach (Production item in items)
            {
                deepClone.Enqueue(item.Clone());
            }
            var head = (Production)items.Peek();
            var oldName = head.Name;
            head.Name = oldName + " (изменено)";
            Console.WriteLine("Первый элемент после изменения его названия в исходной очереди:");
            Console.Write("Исходная очередь:           ");
            ((Production)items.Peek()).Show();
            Console.Write("Поверхностная копия (Clone): ");
            ((Production)shallowClone.Peek()).Show();
            Console.Write("Глубокая копия:              ");
            ((Production)deepClone.Peek()).Show();
            head.Name = oldName;
            Console.WriteLine("Количество элементов: исходная очередь - " + items.Count
                + ", поверхностная копия - " + shallowClone.Count
                + ", глубокая копия - " + deepClone.Count);
            Console.WriteLine("Метод Queue.Clone() копирует только ссылки, поэтому изменение объекта видно в обеих очередях");
        }

        private static void SortItems()
        {
            var mode = ProductionTools.ReadSortMode();
            if (mode == 0)
                return;
            var array = new Production[items.Count];
            items.CopyTo(array, 0);
            ProductionTools.SortItems(array, mode);
            items = new Queue(array);
            PrintItems("Очередь, отсортированная по " + ProductionTools.GetSortTitle(mode) + ":");
        }

        private static void RunSearchMenu()
        {
            Console.WriteLine(@"Поиск элемента:
1. По названию (сортировка и Array.BinarySearch)
2. Копии существующего элемента (Queue.Contains)");
            ConsoleInput.ReadIntSafely("Ваш выбор: ", out var mode);
            if (mode == 1)
            {
                SearchByName();
                return;
            }
            if (mode == 2)
            {
                SearchByContains();
                return;
            }
            Console.WriteLine("Ошибка: неверный пункт");
        }

        private static void SearchByName()
        {
            var array = new Production[items.Count];
            items.CopyTo(array, 0);
            Array.Sort(array);
            Console.WriteLine("Пример названия: " + array[0].Name);
            ConsoleInput.ReadStringSafely("Введите название для поиска (регистр важен): ", out var name);
            var index = ProductionTools.BinarySearchByName(array, name);
            if (index < 0)
            {
                Console.WriteLine("Объект с таким названием не найден");
                return;
            }
            Console.WriteLine("Найден объект (индекс в отсортированной копии очереди - " + index + "):");
            array[index].Show();
        }

        private static void SearchByContains()
        {
            ConsoleInput.ReadIntSafely("Введите индекс элемента очереди (с 0): ", out var index);
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Ошибка: недопустимый индекс");
                return;
            }
            var source = items.Cast<Production>().ElementAt(index);
            var copy = (Production)source.Clone();
            Console.WriteLine("Ищем копию объекта (другая ссылка, то же содержимое):");
            copy.Show();
            Console.WriteLine(ReferenceEquals(copy, source) ? "Ссылки совпадают" : "Ссылки различаются");
            Console.WriteLine(items.Contains(copy)
                ? "Contains: элемент найден (сравнение по содержимому через Equals)"
                : "Contains: элемент не найден");
            var other = ProductionFactory.CreateByType(index % 4 + 1);
            other.RandomInit();
            Console.WriteLine("Ищем случайно созданный объект:");
            other.Show();
            Console.WriteLine(items.Contains(other)
                ? "Contains: элемент найден"
                : "Contains: элемент не найден");
        }
    }
}
