using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace ProductionNamespace
{
    public class SearchResult
    {
        public string CollectionName { get; }
        public string MethodName { get; }
        public bool IsFound { get; }
        public double Ticks { get; }

        public SearchResult(string collectionName, string methodName, bool isFound, double ticks)
        {
            CollectionName = collectionName;
            MethodName = methodName;
            IsFound = isFound;
            Ticks = ticks;
        }
    }

    public class TestCollections
    {
        private const int RepeatCount = 1000;

        private Queue<Shop> shopsQueue = new Queue<Shop>();
        private Queue<string> shopStringsQueue = new Queue<string>();
        private Dictionary<Production, Shop> productionShopsDictionary = new Dictionary<Production, Shop>();
        private Dictionary<string, Shop> stringShopsDictionary = new Dictionary<string, Shop>();

        public int ShopsQueueCount => shopsQueue.Count;

        public int ShopStringsQueueCount => shopStringsQueue.Count;

        public int ProductionShopsDictionaryCount => productionShopsDictionary.Count;

        public int StringShopsDictionaryCount => stringShopsDictionary.Count;

        public TestCollections(int count)
        {
            while (shopsQueue.Count < count)
            {
                AddShop(CreateRandomShop());
            }
        }

        public static Shop CreateRandomShop()
        {
            var shop = new Shop();
            shop.RandomInit();
            return shop;
        }

        public static Shop CreateAbsentShop()
        {
            return new Shop("Несуществующий цех", 1, 1.0, new Director("Никитин", 1), 99, "Отсутствующий", "Нет такой");
        }

        public bool AddShop(Shop shop)
        {
            var production = shop.BaseProduction;
            var shopString = shop.ToString();
            if (productionShopsDictionary.ContainsKey(production) || stringShopsDictionary.ContainsKey(shopString))
                return false;
            shopsQueue.Enqueue(shop);
            shopStringsQueue.Enqueue(shopString);
            productionShopsDictionary.Add(production, shop);
            stringShopsDictionary.Add(shopString, shop);
            return true;
        }

        public Shop DequeueShop()
        {
            if (shopsQueue.Count == 0)
                return null;
            var shop = shopsQueue.Dequeue();
            shopStringsQueue.Dequeue();
            productionShopsDictionary.Remove(shop.BaseProduction);
            stringShopsDictionary.Remove(shop.ToString());
            return shop;
        }

        public bool RemoveShop(Shop shop)
        {
            var production = shop.BaseProduction;
            var shopString = shop.ToString();
            if (!productionShopsDictionary.ContainsKey(production))
                return false;
            shopsQueue = RemoveFirstMatch(shopsQueue, shop);
            shopStringsQueue = RemoveFirstMatch(shopStringsQueue, shopString);
            productionShopsDictionary.Remove(production);
            stringShopsDictionary.Remove(shopString);
            return true;
        }

        public Shop GetShop(int index)
        {
            return shopsQueue.ElementAt(index);
        }

        public Shop[] GetSearchSamples()
        {
            return new[]
            {
                new Shop(GetShop(0)),
                new Shop(GetShop(shopsQueue.Count / 2)),
                new Shop(GetShop(shopsQueue.Count - 1)),
                CreateAbsentShop()
            };
        }

        public SearchResult[] MeasureSearch(Shop shop)
        {
            var production = shop.BaseProduction;
            var shopString = shop.ToString();
            return new[]
            {
                MeasureOne("Queue<Shop>", "Contains", () => shopsQueue.Contains(shop)),
                MeasureOne("Queue<string>", "Contains", () => shopStringsQueue.Contains(shopString)),
                MeasureOne("Dictionary<Production, Shop>", "ContainsKey", () => productionShopsDictionary.ContainsKey(production)),
                MeasureOne("Dictionary<string, Shop>", "ContainsKey", () => stringShopsDictionary.ContainsKey(shopString)),
                MeasureOne("Dictionary<Production, Shop>", "ContainsValue", () => productionShopsDictionary.ContainsValue(shop))
            };
        }

        private static Queue<T> RemoveFirstMatch<T>(Queue<T> source, T item)
        {
            var result = new Queue<T>();
            var isRemoved = false;
            foreach (var current in source)
            {
                if (!isRemoved && EqualityComparer<T>.Default.Equals(current, item))
                {
                    isRemoved = true;
                    continue;
                }
                result.Enqueue(current);
            }
            return result;
        }

        private static SearchResult MeasureOne(string collectionName, string methodName, Func<bool> search)
        {
            var isFound = search();
            var stopwatch = Stopwatch.StartNew();
            for (var i = 0; i < RepeatCount; i++)
            {
                search();
            }
            stopwatch.Stop();
            return new SearchResult(collectionName, methodName, isFound, (double)stopwatch.ElapsedTicks / RepeatCount);
        }
    }
}
