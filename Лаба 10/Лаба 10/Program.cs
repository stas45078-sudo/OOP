using System;
using System.Globalization;
using System.Text;
using ProductionNamespace;

public class Program
{
    private static readonly Random random = new Random();
    private static Production[] items;

    public static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string choice;
        do
        {
            Console.WriteLine(@"Лабораторная работа №10 (Вариант 9)
1. Часть 1. Иерархия классов
2. Часть 2. Динамическая идентификация типов (запросы)
3. Часть 3. Абстрактные классы и интерфейсы
4. Выход");

            Console.Write("Выберите пункт: ");
            choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    RunPart1Menu();
                    break;
                case "2":
                    RunPart2Menu();
                    break;
                case "3":
                    RunPart3Menu();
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

    private static bool CheckArray()
    {
        if (items == null || items.Length == 0)
        {
            Console.WriteLine("Массив ещё не создан. Сначала выберите пункт «Создать массив»");
            return false;
        }

        return true;
    }

    private static Production CreateByType(int type)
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

    private static Production[] GenerateArray(int count)
    {
        var result = new Production[count];

        for (var i = 0; i < count; i++)
        {
            var item = CreateByType(i % 4 + 1);
            item.RandomInit();
            result[i] = item;
        }

        for (var i = count - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            var temp = result[i];
            result[i] = result[j];
            result[j] = temp;
        }

        return result;
    }

    private static void CreateArrayFromInput()
    {
        ConsoleInput.ReadIntSafely("Введите количество объектов (не менее 4): ", out var count);

        if (count < 4)
        {
            Console.WriteLine("Ошибка: в массиве должны быть объекты всех четырёх типов, минимум 4 объекта");
            return;
        }

        if (count > 1000)
        {
            Console.WriteLine("Ошибка: слишком большой размер массива");
            return;
        }

        items = GenerateArray(count);
        Console.WriteLine("Массив создан (объекты сформированы датчиком случайных чисел)");
        PrintArray(items, "Содержимое массива:");
    }

    private static void PrintArray(Production[] sourceArray, string title)
    {
        if (sourceArray == null || sourceArray.Length == 0)
        {
            Console.WriteLine("Массив пустой");
            return;
        }

        if (!string.IsNullOrEmpty(title)) Console.WriteLine(title);
        for (var i = 0; i < sourceArray.Length; i++)
        {
            Console.Write(i + ". ");
            sourceArray[i].Show();
        }
    }

    private static void PrintArray(Production[] sourceArray)
    {
        PrintArray(sourceArray, "");
    }

    private static string GetTypeTitle(Production item)
    {
        if (item is Shop) return "Цех";
        if (item is Workroom) return "Мастерская";
        if (item is Factory) return "Фабрика";
        return "Производство";
    }

    private static Production CopyObject(Production source)
    {
        var shop = source as Shop;
        if (shop != null) return new Shop(shop);

        var workroom = source as Workroom;
        if (workroom != null) return new Workroom(workroom);

        var factory = source as Factory;
        if (factory != null) return new Factory(factory);

        return new Production(source);
    }

    private static void RunPart1Menu()
    {
        string choice;
        do
        {
            Console.WriteLine(@"Часть 1. Иерархия классов
1. Создать массив объектов (ДСЧ)
2. Напечатать массив (виртуальный метод Show)
3. Сравнить обычный и виртуальный методы
4. Добавить объект, введённый с клавиатуры (Init)
5. Сравнить объекты (Equals) и создать копию
6. Назад");

            Console.Write("Выберите пункт: ");
            choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    CreateArrayFromInput();
                    break;
                case "2":
                    if (!CheckArray()) break;
                    PrintArray(items, "Содержимое массива:");
                    break;
                case "3":
                    if (!CheckArray()) break;
                    ShowVirtualDemo();
                    break;
                case "4":
                    AddObjectFromInput();
                    break;
                case "5":
                    if (!CheckArray()) break;
                    CompareObjectsDemo();
                    break;
                case "6":
                    break;
                default:
                    Console.WriteLine("Неверный ввод");
                    break;
            }
            Console.WriteLine();
        } while (choice != "6");
    }

    private static void ShowVirtualDemo()
    {
        Console.WriteLine("1) Невиртуальный метод ShowInfo() через ссылку типа Production:");
        foreach (var item in items)
        {
            item.ShowInfo();
        }

        Console.WriteLine();
        Console.WriteLine("2) Виртуальный метод Show() через ссылку типа Production:");
        foreach (var item in items)
        {
            item.Show();
        }

        Console.WriteLine();
        Console.WriteLine("3) Невиртуальный метод ShowInfo() через ссылку производного типа (приведение as):");
        foreach (var item in items)
        {
            var shop = item as Shop;
            if (shop != null)
            {
                shop.ShowInfo();
                continue;
            }

            var workroom = item as Workroom;
            if (workroom != null)
            {
                workroom.ShowInfo();
                continue;
            }

            var factory = item as Factory;
            if (factory != null)
            {
                factory.ShowInfo();
                continue;
            }

            item.ShowInfo();
        }

        Console.WriteLine();
    }

    private static void AddObjectFromInput()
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
            return;
        }

        item.Init();

        var oldLength = items == null ? 0 : items.Length;
        var newItems = new Production[oldLength + 1];
        for (var i = 0; i < oldLength; i++)
        {
            newItems[i] = items[i];
        }

        newItems[oldLength] = item;
        items = newItems;

        Console.WriteLine("Объект добавлен в массив:");
        item.Show();
    }

    private static void CompareObjectsDemo()
    {
        ConsoleInput.ReadIntSafely("Введите индекс первого объекта: ", out var first);
        ConsoleInput.ReadIntSafely("Введите индекс второго объекта: ", out var second);

        if (first < 0 || first >= items.Length || second < 0 || second >= items.Length)
        {
            Console.WriteLine("Ошибка: недопустимый индекс");
            return;
        }

        Console.WriteLine("Первый объект:");
        items[first].Show();
        Console.WriteLine("Второй объект:");
        items[second].Show();
        Console.WriteLine(items[first].Equals(items[second])
            ? "Equals: объекты равны"
            : "Equals: объекты не равны");

        var copy = CopyObject(items[first]);
        Console.WriteLine("Копия первого объекта (конструктор копирования):");
        copy.Show();
        Console.WriteLine(copy.Equals(items[first])
            ? "Equals: копия равна оригиналу"
            : "Equals: копия не равна оригиналу");
        Console.WriteLine(ReferenceEquals(copy, items[first])
            ? "Копия и оригинал - одна и та же ссылка"
            : "Копия и оригинал - разные объекты в памяти");
    }

    private static void RunPart2Menu()
    {
        string choice;
        do
        {
            Console.WriteLine(@"Часть 2. Динамическая идентификация типов
1. Создать массив объектов (ДСЧ)
2. Напечатать массив
3. Названия всех цехов заданной фабрики
4. Количество и суммарное число работников объектов заданного вида
5. Названия мастерских заданного профиля
6. Фабрики, основанные не ранее заданного года
7. Самое крупное производство по выпуску
8. Количество объектов каждого типа
9. Назад");

            Console.Write("Выберите пункт: ");
            choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    CreateArrayFromInput();
                    break;
                case "2":
                    if (!CheckArray()) break;
                    PrintArray(items, "Содержимое массива:");
                    break;
                case "3":
                    if (!CheckArray()) break;
                    QueryShopsOfFactory();
                    break;
                case "4":
                    if (!CheckArray()) break;
                    QueryWorkersByType();
                    break;
                case "5":
                    if (!CheckArray()) break;
                    QueryWorkroomsByProfile();
                    break;
                case "6":
                    if (!CheckArray()) break;
                    QueryFactoriesByYear();
                    break;
                case "7":
                    if (!CheckArray()) break;
                    QueryBiggestProduction();
                    break;
                case "8":
                    if (!CheckArray()) break;
                    QueryCountByType();
                    break;
                case "9":
                    break;
                default:
                    Console.WriteLine("Неверный ввод");
                    break;
            }
            Console.WriteLine();
        } while (choice != "9");
    }

    private static void QueryShopsOfFactory()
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
                Console.WriteLine(shop.Name);
                count++;
            }
        }

        if (count == 0)
        {
            Console.WriteLine("Цехов этой фабрики не найдено");
        }
        else
        {
            Console.WriteLine("Всего цехов: " + count);
        }
    }

    private static void QueryWorkersByType()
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
            bool match;
            switch (kind)
            {
                case 1:
                    match = item.GetType() == typeof(Production);
                    break;
                case 2:
                    match = item is Shop;
                    break;
                case 3:
                    match = item is Workroom;
                    break;
                default:
                    match = item is Factory;
                    break;
            }

            if (match)
            {
                count++;
                workers += item.WorkersCount;
            }
        }

        Console.WriteLine("Количество объектов выбранного вида: " + count);
        Console.WriteLine("Суммарное количество работников: " + workers);
    }

    private static void QueryWorkroomsByProfile()
    {
        Console.WriteLine("Возможные профили: " + string.Join(", ", RandomData.Profiles));
        ConsoleInput.ReadStringSafely("Введите профиль мастерской: ", out var profile);

        var count = 0;
        Console.WriteLine("Мастерские профиля «" + profile + "»:");
        foreach (var item in items)
        {
            var workroom = item as Workroom;
            if (workroom != null && string.Equals(workroom.Profile, profile, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(workroom.Name + ", работников: " + workroom.WorkersCount);
                count++;
            }
        }

        if (count == 0)
        {
            Console.WriteLine("Мастерских этого профиля не найдено");
        }
    }

    private static void QueryFactoriesByYear()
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
        {
            Console.WriteLine("Подходящих фабрик не найдено");
        }
    }

    private static void QueryBiggestProduction()
    {
        var best = items[0];
        foreach (var item in items)
        {
            if (item.MonthlyOutput > best.MonthlyOutput)
            {
                best = item;
            }
        }

        Console.WriteLine("Самое крупное по выпуску (" + GetTypeTitle(best) + "):");
        best.Show();
    }

    private static void QueryCountByType()
    {
        var baseCount = 0;
        var shopCount = 0;
        var workroomCount = 0;
        var factoryCount = 0;

        foreach (var item in items)
        {
            if (item is Shop) shopCount++;
            else if (item is Workroom) workroomCount++;
            else if (item is Factory) factoryCount++;
            else if (item.GetType() == typeof(Production)) baseCount++;
        }

        Console.WriteLine("Производство (базовый класс): " + baseCount);
        Console.WriteLine("Цех: " + shopCount);
        Console.WriteLine("Мастерская: " + workroomCount);
        Console.WriteLine("Фабрика: " + factoryCount);
        Console.WriteLine("Всего объектов: " + items.Length);
    }

    private static void RunPart3Menu()
    {
        string choice;
        do
        {
            Console.WriteLine(@"Часть 3. Абстрактные классы и интерфейсы
1. Создать массив объектов (ДСЧ)
2. Напечатать массив
3. Сортировка по названию (IComparable)
4. Сортировка по числу работников (IComparer)
5. Сортировка по объёму выпуска (IComparer)
6. Поиск по числу работников (Array.BinarySearch + IComparer)
7. Бинарный поиск по названию (собственная реализация)
8. Массив IInit (иерархия классов + класс Equipment)
9. Клонирование и поверхностное копирование
10. Назад");

            Console.Write("Выберите пункт: ");
            choice = Console.ReadLine();
            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    CreateArrayFromInput();
                    break;
                case "2":
                    if (!CheckArray()) break;
                    PrintArray(items, "Содержимое массива:");
                    break;
                case "3":
                    if (!CheckArray()) break;
                    Array.Sort(items);
                    PrintArray(items, "Массив, отсортированный по названию (IComparable):");
                    break;
                case "4":
                    if (!CheckArray()) break;
                    Array.Sort(items, new SortByWorkers());
                    PrintArray(items, "Массив, отсортированный по числу работников (IComparer):");
                    break;
                case "5":
                    if (!CheckArray()) break;
                    Array.Sort(items, new SortByOutput());
                    PrintArray(items, "Массив, отсортированный по объёму выпуска (IComparer):");
                    break;
                case "6":
                    if (!CheckArray()) break;
                    SearchByWorkers();
                    break;
                case "7":
                    if (!CheckArray()) break;
                    SearchByNameBinary();
                    break;
                case "8":
                    RunInitArrayDemo();
                    break;
                case "9":
                    if (!CheckArray()) break;
                    RunCloneDemo();
                    break;
                case "10":
                    break;
                default:
                    Console.WriteLine("Неверный ввод");
                    break;
            }
            Console.WriteLine();
        } while (choice != "10");
    }

    private static void SearchByWorkers()
    {
        Array.Sort(items, new SortByWorkers());
        PrintArray(items, "Массив, отсортированный по числу работников:");

        ConsoleInput.ReadIntSafely("Введите число работников для поиска: ", out var count);
        if (count < 0 || count > 100000)
        {
            Console.WriteLine("Ошибка: число работников должно быть от 0 до 100000");
            return;
        }

        var key = new Production("", count, 0.0, null);
        var index = Array.BinarySearch(items, key, new SortByWorkers());

        if (index < 0)
        {
            Console.WriteLine("Объект с таким числом работников не найден");
            return;
        }

        Console.WriteLine("Найден объект с индексом " + index + ":");
        items[index].Show();
    }

    private static void SearchByNameBinary()
    {
        Array.Sort(items);
        PrintArray(items, "Массив, отсортированный по названию:");

        ConsoleInput.ReadStringSafely("Введите название для поиска (регистр важен): ", out var searchName);
        var index = BinarySearchByName(items, searchName);

        if (index < 0)
        {
            Console.WriteLine("Объект с таким названием не найден");
            return;
        }

        Console.WriteLine("Найден объект с индексом " + index + ":");
        items[index].Show();
    }

    private static int BinarySearchByName(Production[] sortedArray, string searchName)
    {
        var left = 0;
        var right = sortedArray.Length - 1;

        while (left <= right)
        {
            var middle = left + (right - left) / 2;
            var compare = string.CompareOrdinal(sortedArray[middle].Name, searchName);

            if (compare == 0)
            {
                return middle;
            }

            if (compare < 0)
            {
                left = middle + 1;
            }
            else
            {
                right = middle - 1;
            }
        }

        return -1;
    }

    private static void ShowInitItem(IInit item)
    {
        var production = item as Production;
        if (production != null)
        {
            production.Show();
            return;
        }

        var equipment = item as Equipment;
        if (equipment != null)
        {
            equipment.Show();
        }
    }

    private static void PrintInitArray(IInit[] initArray, string title)
    {
        Console.WriteLine(title);
        for (var i = 0; i < initArray.Length; i++)
        {
            Console.Write(i + ". ");
            ShowInitItem(initArray[i]);
        }
    }

    private static void RunInitArrayDemo()
    {
        var initArray = new IInit[5];
        initArray[0] = new Production();
        initArray[1] = new Shop();
        initArray[2] = new Workroom();
        initArray[3] = new Factory();
        initArray[4] = new Equipment();

        PrintInitArray(initArray, "Массив IInit после создания (конструкторы без параметров):");
        Console.WriteLine();

        foreach (var item in initArray)
        {
            item.RandomInit();
        }

        PrintInitArray(initArray, "Массив IInit после вызова RandomInit():");
        Console.WriteLine();

        ConsoleInput.ReadIntSafely("Введите номер элемента (0-4) для ввода с клавиатуры (Init): ", out var index);
        if (index < 0 || index >= initArray.Length)
        {
            Console.WriteLine("Ошибка: недопустимый номер элемента");
            return;
        }

        initArray[index].Init();
        Console.WriteLine("Элемент после вызова Init():");
        ShowInitItem(initArray[index]);
    }

    private static void RunCloneDemo()
    {
        var original = CopyObject(items[random.Next(items.Length)]);
        var reference = original;
        var shallow = original.ShallowCopy();
        var deep = (Production)original.Clone();

        Console.WriteLine("Исходный объект:");
        original.Show();

        original.Name = original.Name + " (изменено)";
        original.Director.Name = "Изменённый";

        Console.WriteLine();
        Console.WriteLine("После изменения названия и фамилии директора исходного объекта:");
        Console.WriteLine("Исходный объект:");
        original.Show();
        Console.WriteLine("Присваивание ссылки (reference = original):");
        reference.Show();
        Console.WriteLine("Поверхностное копирование (ShallowCopy / MemberwiseClone):");
        shallow.Show();
        Console.WriteLine("Глубокое клонирование (Clone):");
        deep.Show();

    }
}