using System;
using System.Collections.Generic;
using System.Globalization;

namespace ProductionNamespace
{
    public static class RandomData
    {
        public static readonly Random Rnd = new Random();
        public static readonly string[] ProductionNames = { "Прогресс", "Сатурн", "Восток", "Импульс", "Вектор", "Мотор", "Ритм", "Юпитер" };
        public static readonly string[] Surnames = { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Попов", "Васильев", "Соколов" };
        public static readonly string[] FactoryNames = { "Заря", "Прогресс", "Восход", "Маяк" };
        public static readonly string[] Specializations = { "Сборочный", "Литейный", "Механический", "Сварочный", "Покрасочный" };
        public static readonly string[] Profiles = { "Столярная", "Слесарная", "Швейная", "Ремонтная", "Токарная" };

        public static string Pick(string[] values)
        {
            return values[Rnd.Next(values.Length)];
        }
    }

    public static class ConsoleInput
    {
        public static void ReadIntSafely(string prompt, out int result)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: ввод не может быть пустым. Попробуйте снова");
                    continue;
                }
                if (int.TryParse(input, out result))
                    return;
                Console.WriteLine("Некорректный ввод. Пожалуйста, введите целое число");
            }
        }

        public static void ReadDoubleSafely(string prompt, out double result)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Ошибка: ввод не может быть пустым. Попробуйте снова");
                    continue;
                }
                if (double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
                    return;
                Console.WriteLine("Некорректный ввод. Пожалуйста, введите число");
            }
        }

        public static void ReadStringSafely(string prompt, out string result)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    result = input.Trim();
                    return;
                }
                Console.WriteLine("Ошибка: ввод не может быть пустым. Попробуйте снова");
            }
        }
    }

    public static class ProductionFactory
    {
        public static Production CreateByType(int type)
        {
            switch (type)
            {
                case 1:
                    return new Production();
                case 2:
                    return new Shop();
                case 3:
                    return new Workroom();
                case 4:
                    return new Factory();
                default:
                    return null;
            }
        }

        public static List<Production> GenerateItems(int count)
        {
            var items = new List<Production>();
            for (var i = 0; i < count; i++)
            {
                var item = CreateByType(i % 4 + 1);
                item.RandomInit();
                items.Add(item);
            }
            for (var i = count - 1; i > 0; i--)
            {
                var j = RandomData.Rnd.Next(i + 1);
                var temp = items[i];
                items[i] = items[j];
                items[j] = temp;
            }
            return items;
        }

        public static int ReadItemsCount()
        {
            ConsoleInput.ReadIntSafely("Введите количество объектов (от 4 до 1000): ", out var count);
            if (count < 4 || count > 1000)
            {
                Console.WriteLine("Ошибка: количество объектов должно быть от 4 до 1000");
                return 0;
            }
            return count;
        }

        public static Production CreateFromMenu()
        {
            Console.WriteLine(@"Выберите тип объекта:
1. Производство
2. Цех
3. Мастерская
4. Фабрика");
            ConsoleInput.ReadIntSafely("Ваш выбор: ", out var type);
            var item = CreateByType(type);
            if (item == null)
            {
                Console.WriteLine("Ошибка: неверный тип объекта");
                return null;
            }
            ConsoleInput.ReadIntSafely("Способ создания (1 - ввод с клавиатуры, 2 - датчик случайных чисел): ", out var method);
            if (method == 1)
            {
                item.Init();
                return item;
            }
            if (method == 2)
            {
                item.RandomInit();
                return item;
            }
            Console.WriteLine("Ошибка: неверный способ создания");
            return null;
        }
    }

    public static class ProductionTools
    {
        public static string GetTypeTitle(Production item)
        {
            if (item is Shop)
                return "Цех";
            if (item is Workroom)
                return "Мастерская";
            if (item is Factory)
                return "Фабрика";
            return "Производство";
        }

        public static int ReadSortMode()
        {
            Console.WriteLine(@"Выберите критерий сортировки:
1. По названию (IComparable)
2. По числу работников (IComparer)
3. По объёму выпуска (IComparer)");
            ConsoleInput.ReadIntSafely("Ваш выбор: ", out var mode);
            if (mode < 1 || mode > 3)
            {
                Console.WriteLine("Ошибка: неверный критерий сортировки");
                return 0;
            }
            return mode;
        }

        public static string GetSortTitle(int mode)
        {
            switch (mode)
            {
                case 1:
                    return "названию";
                case 2:
                    return "числу работников";
                default:
                    return "объёму выпуска";
            }
        }

        public static void SortItems(Production[] items, int mode)
        {
            switch (mode)
            {
                case 1:
                    Array.Sort(items);
                    break;
                case 2:
                    Array.Sort(items, new SortByWorkers());
                    break;
                default:
                    Array.Sort(items, new SortByOutput());
                    break;
            }
        }

        public static int BinarySearchByName(Production[] sortedItems, string name)
        {
            var key = new Production(name, 0, 0.0, null);
            return Array.BinarySearch(sortedItems, key);
        }
    }

    public static class ProductionQueries
    {
        public static void PrintCountByKind(IEnumerable<Production> items)
        {
            Console.WriteLine(@"Выберите вид объектов:
1. Производство (только объекты базового класса)
2. Цех
3. Мастерская
4. Фабрика");
            ConsoleInput.ReadIntSafely("Ваш выбор: ", out var kind);
            if (kind < 1 || kind > 4)
            {
                Console.WriteLine("Ошибка: неверный вид объектов");
                return;
            }
            var count = 0;
            var workers = 0;
            foreach (var item in items)
            {
                if (IsKind(item, kind))
                {
                    count++;
                    workers += item.WorkersCount;
                }
            }
            Console.WriteLine("Количество объектов выбранного вида: " + count);
            Console.WriteLine("Суммарное количество работников: " + workers);
        }

        public static void PrintShopsOfFactory(IEnumerable<Production> items)
        {
            Console.WriteLine("Возможные названия фабрик: " + string.Join(", ", RandomData.FactoryNames));
            ConsoleInput.ReadStringSafely("Введите название фабрики: ", out var factoryName);
            var count = 0;
            Console.WriteLine("Цеха фабрики «" + factoryName + "»:");
            foreach (var item in items)
            {
                var shop = item as Shop;
                if (shop != null && string.Equals(shop.FactoryName, factoryName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(shop.Name + ", работников: " + shop.WorkersCount);
                    count++;
                }
            }
            if (count == 0)
            {
                Console.WriteLine("Цехов этой фабрики не найдено");
                return;
            }
            Console.WriteLine("Всего цехов: " + count);
        }

        public static void PrintFactoriesByYear(IEnumerable<Production> items)
        {
            ConsoleInput.ReadIntSafely("Введите год основания (не ранее): ", out var year);
            var count = 0;
            Console.WriteLine("Фабрики, основанные не ранее " + year + " года:");
            foreach (var item in items)
            {
                var factory = item as Factory;
                if (factory != null && factory.FoundationYear >= year)
                {
                    Console.WriteLine(factory.Name + ", год основания: " + factory.FoundationYear);
                    count++;
                }
            }
            if (count == 0)
                Console.WriteLine("Подходящих фабрик не найдено");
        }

        private static bool IsKind(Production item, int kind)
        {
            switch (kind)
            {
                case 1:
                    return item.GetType() == typeof(Production);
                case 2:
                    return item is Shop;
                case 3:
                    return item is Workroom;
                default:
                    return item is Factory;
            }
        }
    }
}
