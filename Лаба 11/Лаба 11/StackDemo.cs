using System;
using System.Collections.Generic;

namespace ProductionNamespace
{
    public static class StackDemo
    {
        private static Stack<Production> items = new Stack<Production>();

        public static void Run()
        {
            string choice;
            do
            {
                Console.WriteLine(@"Задание 2. Обобщённая коллекция Stack<Production>
1. Создать стек (ДСЧ)
2. Перебор элементов стека (foreach)
3. Добавить объект в стек (Push)
4. Удалить объект из стека (Pop)
5. Запрос 1: количество и сумма работников по виду
6. Запрос 2: цеха заданной фабрики
7. Запрос 3: фабрики, основанные не ранее заданного года
8. Клонирование стека
9. Сортировка стека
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
                            PrintItems(items, "Содержимое стека (от вершины к основанию):");
                        break;
                    case "3":
                        AddItem();
                        break;
                    case "4":
                        RemoveItem();
                        break;
                    case "5":
                        if (CheckItems())
                            ProductionQueries.PrintCountByKind(items);
                        break;
                    case "6":
                        if (CheckItems())
                            ProductionQueries.PrintShopsOfFactory(items);
                        break;
                    case "7":
                        if (CheckItems())
                            ProductionQueries.PrintFactoriesByYear(items);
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
                Console.WriteLine("Стек пуст. Сначала создайте стек или добавьте объекты");
                return false;
            }
            return true;
        }

        private static void CreateItems()
        {
            var count = ProductionFactory.ReadItemsCount();
            if (count == 0)
                return;
            items = new Stack<Production>();
            foreach (var item in ProductionFactory.GenerateItems(count))
            {
                items.Push(item);
            }
            Console.WriteLine("Стек создан (объекты сформированы датчиком случайных чисел)");
            PrintItems(items, "Содержимое стека (от вершины к основанию):");
        }

        private static void PrintItems(Stack<Production> source, string title)
        {
            Console.WriteLine(title);
            var index = 0;
            foreach (var item in source)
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
            items.Push(item);
            Console.WriteLine("Объект добавлен на вершину стека. Элементов в стеке: " + items.Count);
        }

        private static void RemoveItem()
        {
            if (!CheckItems())
                return;
            var item = items.Pop();
            Console.WriteLine("С вершины стека удалён объект:");
            item.Show();
            Console.WriteLine("Элементов в стеке: " + items.Count);
        }

        private static Stack<Production> CloneItems(Stack<Production> source, bool isDeep)
        {
            var array = source.ToArray();
            var result = new Stack<Production>();
            for (var i = array.Length - 1; i >= 0; i--)
            {
                result.Push(isDeep ? (Production)array[i].Clone() : array[i]);
            }
            return result;
        }

        private static void RunCloneDemo()
        {
            var shallowClone = CloneItems(items, false);
            var deepClone = CloneItems(items, true);
            var top = items.Peek();
            var oldName = top.Name;
            top.Name = oldName + " (изменено)";
            Console.WriteLine("Верхний элемент после изменения его названия в исходном стеке:");
            Console.Write("Исходный стек:       ");
            items.Peek().Show();
            Console.Write("Поверхностная копия: ");
            shallowClone.Peek().Show();
            Console.Write("Глубокая копия:      ");
            deepClone.Peek().Show();
            top.Name = oldName;
            Console.WriteLine("Количество элементов: исходный стек - " + items.Count
                + ", поверхностная копия - " + shallowClone.Count
                + ", глубокая копия - " + deepClone.Count);
            Console.WriteLine("Конструктор Stack<T>(IEnumerable<T>) переворачивает порядок, поэтому элементы заносились в обратном порядке");
        }

        private static void SortItems()
        {
            var mode = ProductionTools.ReadSortMode();
            if (mode == 0)
                return;
            var array = items.ToArray();
            ProductionTools.SortItems(array, mode);
            items = new Stack<Production>();
            for (var i = array.Length - 1; i >= 0; i--)
            {
                items.Push(array[i]);
            }
            PrintItems(items, "Стек, отсортированный по " + ProductionTools.GetSortTitle(mode)
                + " (на вершине - наименьший элемент):");
        }

        private static void RunSearchMenu()
        {
            Console.WriteLine(@"Поиск элемента:
1. По названию (сортировка и Array.BinarySearch)
2. Копии существующего элемента (Stack<T>.Contains)");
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
            var array = items.ToArray();
            Array.Sort(array);
            Console.WriteLine("Пример названия: " + array[0].Name);
            ConsoleInput.ReadStringSafely("Введите название для поиска (регистр важен): ", out var name);
            var index = ProductionTools.BinarySearchByName(array, name);
            if (index < 0)
            {
                Console.WriteLine("Объект с таким названием не найден");
                return;
            }
            Console.WriteLine("Найден объект (индекс в отсортированной копии стека - " + index + "):");
            array[index].Show();
        }

        private static void SearchByContains()
        {
            ConsoleInput.ReadIntSafely("Введите индекс элемента стека (с 0, от вершины): ", out var index);
            if (index < 0 || index >= items.Count)
            {
                Console.WriteLine("Ошибка: недопустимый индекс");
                return;
            }
            var source = items.ToArray()[index];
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
