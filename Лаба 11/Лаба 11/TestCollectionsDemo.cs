using System;
using System.Diagnostics;

namespace ProductionNamespace
{
    public static class TestCollectionsDemo
    {
        private const int CollectionSize = 1000;

        private static TestCollections testCollections;

        public static void Run()
        {
            string choice;
            do
            {
                Console.WriteLine(@"Задание 3. Сравнение времени поиска в коллекциях
1. Создать TestCollections (1000 элементов)
2. Показать состояние коллекций
3. Добавить цех (ввод с клавиатуры)
4. Добавить цех (датчик случайных чисел)
5. Удалить первый цех очереди (Dequeue)
6. Удалить цех по индексу
7. Измерить время поиска
8. Назад");
                Console.Write("Выберите пункт: ");
                choice = Console.ReadLine();
                Console.WriteLine();
                switch (choice)
                {
                    case "1":
                        CreateTestCollections();
                        break;
                    case "2":
                        if (CheckCollections())
                            PrintState();
                        break;
                    case "3":
                        if (CheckCollections())
                            AddShopFromInput();
                        break;
                    case "4":
                        if (CheckCollections())
                            AddRandomShop();
                        break;
                    case "5":
                        if (CheckCollections())
                            DequeueShop();
                        break;
                    case "6":
                        if (CheckCollections())
                            RemoveShopByIndex();
                        break;
                    case "7":
                        if (CheckCollections())
                            RunMeasurement();
                        break;
                    case "8":
                        break;
                    default:
                        Console.WriteLine("Неверный ввод");
                        break;
                }
                Console.WriteLine();
            } while (choice != "8");
        }

        private static bool CheckCollections()
        {
            if (testCollections == null || testCollections.ShopsQueueCount == 0)
            {
                Console.WriteLine("Коллекции не созданы или пусты. Сначала выберите пункт «Создать TestCollections»");
                return false;
            }
            return true;
        }

        private static void CreateTestCollections()
        {
            var stopwatch = Stopwatch.StartNew();
            testCollections = new TestCollections(CollectionSize);
            stopwatch.Stop();
            Console.WriteLine("Коллекции созданы за " + stopwatch.ElapsedMilliseconds + " мс");
            PrintState();
        }

        private static void PrintState()
        {
            Console.WriteLine("Queue<Shop>: " + testCollections.ShopsQueueCount + " элементов");
            Console.WriteLine("Queue<string>: " + testCollections.ShopStringsQueueCount + " элементов");
            Console.WriteLine("Dictionary<Production, Shop>: " + testCollections.ProductionShopsDictionaryCount + " элементов");
            Console.WriteLine("Dictionary<string, Shop>: " + testCollections.StringShopsDictionaryCount + " элементов");
            Console.WriteLine("Первый элемент очереди:");
            testCollections.GetShop(0).Show();
            Console.WriteLine("Базовая часть первого элемента (свойство BaseProduction):");
            testCollections.GetShop(0).BaseProduction.Show();
        }

        private static void AddShopFromInput()
        {
            var shop = new Shop();
            shop.Init();
            PrintAddResult(shop);
        }

        private static void AddRandomShop()
        {
            PrintAddResult(TestCollections.CreateRandomShop());
        }

        private static void PrintAddResult(Shop shop)
        {
            if (testCollections.AddShop(shop))
            {
                Console.WriteLine("Цех добавлен во все четыре коллекции:");
                shop.Show();
                Console.WriteLine("Элементов в коллекциях: " + testCollections.ShopsQueueCount);
                return;
            }
            Console.WriteLine("Такой цех уже есть в коллекциях (ключи словарей должны быть уникальны)");
        }

        private static void DequeueShop()
        {
            var shop = testCollections.DequeueShop();
            Console.WriteLine("Удалён цех:");
            shop.Show();
            Console.WriteLine("Элементов в коллекциях: " + testCollections.ShopsQueueCount);
        }

        private static void RemoveShopByIndex()
        {
            ConsoleInput.ReadIntSafely("Введите индекс цеха (с 0): ", out var index);
            if (index < 0 || index >= testCollections.ShopsQueueCount)
            {
                Console.WriteLine("Ошибка: недопустимый индекс");
                return;
            }
            var shop = testCollections.GetShop(index);
            if (testCollections.RemoveShop(shop))
            {
                Console.WriteLine("Удалён цех:");
                shop.Show();
                Console.WriteLine("Элементов в коллекциях: " + testCollections.ShopsQueueCount);
            }
        }

        private static void RunMeasurement()
        {
            var titles = new[] { "Первый", "Центральный", "Последний", "Отсутствует" };
            var samples = testCollections.GetSearchSamples();
            var results = new SearchResult[samples.Length][];
            for (var i = 0; i < samples.Length; i++)
            {
                results[i] = testCollections.MeasureSearch(samples[i]);
            }
            Console.WriteLine("Среднее время одного поиска в тиках Stopwatch (1 тик = 1/" + Stopwatch.Frequency + " с)");
            Console.WriteLine("Элементов в коллекциях: " + testCollections.ShopsQueueCount
                + ". Обозначения: (+) элемент найден, (-) не найден");
            Console.WriteLine();
            Console.Write("Коллекция и метод".PadRight(44));
            foreach (var title in titles)
            {
                Console.Write(title.PadLeft(16));
            }
            Console.WriteLine();
            for (var row = 0; row < results[0].Length; row++)
            {
                Console.Write((results[0][row].CollectionName + "." + results[0][row].MethodName).PadRight(44));
                for (var column = 0; column < results.Length; column++)
                {
                    var result = results[column][row];
                    var text = result.Ticks.ToString("0.#") + (result.IsFound ? " (+)" : " (-)");
                    Console.Write(text.PadLeft(16));
                }
                Console.WriteLine();
            }
        }
    }
}
