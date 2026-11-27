using System;
using System.Collections;

namespace ProductionNamespace
{
    public interface IInit
    {
        void Init();
        void RandomInit();
    }

    public static class RandomData
    {
        public static readonly Random Rnd = new Random();

        public static readonly string[] ProductionNames = { "Прогресс", "Сатурн", "Восток", "Импульс", "Вектор", "Мотор", "Ритм", "Юпитер" };
        public static readonly string[] Surnames = { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Попов", "Васильев", "Соколов" };
        public static readonly string[] FactoryNames = { "Заря", "Прогресс", "Восход", "Маяк" };
        public static readonly string[] Specializations = { "Сборочный", "Литейный", "Механический", "Сварочный", "Покрасочный" };
        public static readonly string[] Profiles = { "Столярная", "Слесарная", "Швейная", "Ремонтная", "Токарная" };
        public static readonly string[] EquipmentModels = { "Токарный станок", "Фрезерный станок", "Гидравлический пресс", "Сверлильный станок", "Конвейер" };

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
                {
                    return;
                }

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

                if (double.TryParse(input.Replace(',', '.'), System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out result))
                {
                    return;
                }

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

    public class Director : ICloneable
    {
        private string name;
        private int experience;

        public string Name
        {
            set { name = string.IsNullOrWhiteSpace(value) ? "Не указан" : value.Trim(); }
            get { return name; }
        }

        public int Experience
        {
            set { experience = (value >= 0 && value <= 60) ? value : 0; }
            get { return experience; }
        }

        public Director()
        {
            name = "Не указан";
            experience = 0;
        }

        public Director(string name, int experience)
        {
            Name = name;
            Experience = experience;
        }

        public Director(Director other)
        {
            name = other.name;
            experience = other.experience;
        }

        public object Clone()
        {
            return new Director(this);
        }

        public override string ToString()
        {
            return name + " (стаж " + experience + " лет)";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            var other = (Director)obj;
            return name == other.name && experience == other.experience;
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() ^ experience;
        }
    }

    public class Production : IInit, IComparable, ICloneable
    {
        protected string name;
        protected int workersCount;
        protected double monthlyOutput;
        protected Director director;

        public string Name
        {
            set { name = string.IsNullOrWhiteSpace(value) ? "Без названия" : value.Trim(); }
            get { return name; }
        }

        public int WorkersCount
        {
            set { workersCount = (value >= 0 && value <= 100000) ? value : 0; }
            get { return workersCount; }
        }

        public double MonthlyOutput
        {
            set { monthlyOutput = value >= 0 ? value : 0.0; }
            get { return monthlyOutput; }
        }

        public Director Director
        {
            set { director = value ?? new Director(); }
            get { return director; }
        }

        public Production()
        {
            name = "Без названия";
            workersCount = 0;
            monthlyOutput = 0.0;
            director = new Director();
        }

        public Production(string name, int workersCount, double monthlyOutput, Director director)
        {
            Name = name;
            WorkersCount = workersCount;
            MonthlyOutput = monthlyOutput;
            Director = director;
        }

        public Production(Production other)
        {
            name = other.name;
            workersCount = other.workersCount;
            monthlyOutput = other.monthlyOutput;
            director = new Director(other.director);
        }

        protected void ShowCommon()
        {
            Console.Write("«" + name + "», работников: " + workersCount + ", выпуск: " + monthlyOutput.ToString("F1") + " ед./мес., директор: " + director);
        }

        public virtual void Show()
        {
            Console.Write("Производство ");
            ShowCommon();
            Console.WriteLine();
        }

        public void ShowInfo()
        {
            Console.Write("[ShowInfo базового класса] Производство ");
            ShowCommon();
            Console.WriteLine();
        }

        public virtual void Init()
        {
            ConsoleInput.ReadStringSafely("Название: ", out var buf);
            Name = buf;
            ConsoleInput.ReadIntSafely("Количество работников: ", out var count);
            WorkersCount = count;
            ConsoleInput.ReadDoubleSafely("Месячный выпуск (ед.): ", out var output);
            MonthlyOutput = output;
            ConsoleInput.ReadStringSafely("Фамилия директора: ", out var directorName);
            ConsoleInput.ReadIntSafely("Стаж директора (лет): ", out var experience);
            Director = new Director(directorName, experience);
        }

        public virtual void RandomInit()
        {
            Name = RandomData.Pick(RandomData.ProductionNames);
            WorkersCount = RandomData.Rnd.Next(10, 501);
            MonthlyOutput = Math.Round(RandomData.Rnd.NextDouble() * 9000 + 1000, 1);
            Director = new Director(RandomData.Pick(RandomData.Surnames), RandomData.Rnd.Next(1, 36));
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            var other = (Production)obj;
            return name == other.name
                && workersCount == other.workersCount
                && monthlyOutput == other.monthlyOutput
                && director.Equals(other.director);
        }

        public override int GetHashCode()
        {
            return name.GetHashCode() ^ workersCount;
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            var temp = obj as Production;
            if (temp == null) throw new ArgumentException("Объект не является производством");
            return string.CompareOrdinal(name, temp.name);
        }

        public Production ShallowCopy()
        {
            return (Production)MemberwiseClone();
        }

        public object Clone()
        {
            var copy = (Production)MemberwiseClone();
            copy.director = (Director)director.Clone();
            return copy;
        }
    }

    public class Shop : Production
    {
        protected int shopNumber;
        protected string specialization;
        protected string factoryName;

        public int ShopNumber
        {
            set { shopNumber = (value >= 1 && value <= 99) ? value : 1; }
            get { return shopNumber; }
        }

        public string Specialization
        {
            set { specialization = string.IsNullOrWhiteSpace(value) ? "Общий" : value.Trim(); }
            get { return specialization; }
        }

        public string FactoryName
        {
            set { factoryName = string.IsNullOrWhiteSpace(value) ? "Не указана" : value.Trim(); }
            get { return factoryName; }
        }

        public Shop() : base()
        {
            shopNumber = 1;
            specialization = "Общий";
            factoryName = "Не указана";
        }

        public Shop(string name, int workersCount, double monthlyOutput, Director director,
                    int shopNumber, string specialization, string factoryName)
            : base(name, workersCount, monthlyOutput, director)
        {
            ShopNumber = shopNumber;
            Specialization = specialization;
            FactoryName = factoryName;
        }

        public Shop(Shop other) : base(other)
        {
            shopNumber = other.shopNumber;
            specialization = other.specialization;
            factoryName = other.factoryName;
        }

        public override void Show()
        {
            Console.Write("Цех №" + shopNumber + " (" + specialization + "), фабрика «" + factoryName + "»: ");
            ShowCommon();
            Console.WriteLine();
        }

        public new void ShowInfo()
        {
            Console.Write("[ShowInfo класса Shop] Цех №" + shopNumber + ", фабрика «" + factoryName + "»: ");
            ShowCommon();
            Console.WriteLine();
        }

        public override void Init()
        {
            base.Init();
            ConsoleInput.ReadIntSafely("Номер цеха (1-99): ", out var number);
            ShopNumber = number;
            ConsoleInput.ReadStringSafely("Специализация цеха: ", out var spec);
            Specialization = spec;
            ConsoleInput.ReadStringSafely("Название фабрики: ", out var factory);
            FactoryName = factory;
        }

        public override void RandomInit()
        {
            base.RandomInit();
            ShopNumber = RandomData.Rnd.Next(1, 20);
            Specialization = RandomData.Pick(RandomData.Specializations);
            FactoryName = RandomData.Pick(RandomData.FactoryNames);
            Name = Specialization + " цех №" + ShopNumber;
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            var other = (Shop)obj;
            return shopNumber == other.shopNumber
                && specialization == other.specialization
                && factoryName == other.factoryName;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ shopNumber;
        }
    }

    public class Workroom : Production
    {
        protected string profile;
        protected int machinesCount;

        public string Profile
        {
            set { profile = string.IsNullOrWhiteSpace(value) ? "Общая" : value.Trim(); }
            get { return profile; }
        }

        public int MachinesCount
        {
            set { machinesCount = (value >= 0 && value <= 500) ? value : 0; }
            get { return machinesCount; }
        }

        public Workroom() : base()
        {
            profile = "Общая";
            machinesCount = 0;
        }

        public Workroom(string name, int workersCount, double monthlyOutput, Director director,
                        string profile, int machinesCount)
            : base(name, workersCount, monthlyOutput, director)
        {
            Profile = profile;
            MachinesCount = machinesCount;
        }

        public Workroom(Workroom other) : base(other)
        {
            profile = other.profile;
            machinesCount = other.machinesCount;
        }

        public override void Show()
        {
            Console.Write("Мастерская (профиль: " + profile + ", станков: " + machinesCount + "): ");
            ShowCommon();
            Console.WriteLine();
        }

        public new void ShowInfo()
        {
            Console.Write("[ShowInfo класса Workroom] Мастерская, профиль: " + profile + ": ");
            ShowCommon();
            Console.WriteLine();
        }

        public override void Init()
        {
            base.Init();
            ConsoleInput.ReadStringSafely("Профиль мастерской: ", out var prof);
            Profile = prof;
            ConsoleInput.ReadIntSafely("Количество станков: ", out var machines);
            MachinesCount = machines;
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Profile = RandomData.Pick(RandomData.Profiles);
            MachinesCount = RandomData.Rnd.Next(1, 51);
            Name = Profile + " мастерская";
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            var other = (Workroom)obj;
            return profile == other.profile && machinesCount == other.machinesCount;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ machinesCount;
        }
    }

    public class Factory : Production
    {
        protected int foundationYear;
        protected int shopsCount;

        public int FoundationYear
        {
            set { foundationYear = (value >= 1800 && value <= DateTime.Now.Year) ? value : 1900; }
            get { return foundationYear; }
        }

        public int ShopsCount
        {
            set { shopsCount = (value >= 1 && value <= 100) ? value : 1; }
            get { return shopsCount; }
        }

        public Factory() : base()
        {
            foundationYear = 1900;
            shopsCount = 1;
        }

        public Factory(string name, int workersCount, double monthlyOutput, Director director,
                       int foundationYear, int shopsCount)
            : base(name, workersCount, monthlyOutput, director)
        {
            FoundationYear = foundationYear;
            ShopsCount = shopsCount;
        }

        public Factory(Factory other) : base(other)
        {
            foundationYear = other.foundationYear;
            shopsCount = other.shopsCount;
        }

        public override void Show()
        {
            Console.Write("Фабрика (основана в " + foundationYear + ", цехов: " + shopsCount + "): ");
            ShowCommon();
            Console.WriteLine();
        }

        public new void ShowInfo()
        {
            Console.Write("[ShowInfo класса Factory] Фабрика, год основания " + foundationYear + ": ");
            ShowCommon();
            Console.WriteLine();
        }

        public override void Init()
        {
            base.Init();
            ConsoleInput.ReadIntSafely("Год основания: ", out var year);
            FoundationYear = year;
            ConsoleInput.ReadIntSafely("Количество цехов: ", out var shops);
            ShopsCount = shops;
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Name = RandomData.Pick(RandomData.FactoryNames);
            FoundationYear = RandomData.Rnd.Next(1850, DateTime.Now.Year + 1);
            ShopsCount = RandomData.Rnd.Next(1, 21);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            var other = (Factory)obj;
            return foundationYear == other.foundationYear && shopsCount == other.shopsCount;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ foundationYear;
        }
    }

    public class Equipment : IInit
    {
        private string model;
        private double power;

        public string Model
        {
            set { model = string.IsNullOrWhiteSpace(value) ? "Не указана" : value.Trim(); }
            get { return model; }
        }

        public double Power
        {
            set { power = (value >= 0 && value <= 10000) ? value : 0.0; }
            get { return power; }
        }

        public Equipment()
        {
            model = "Не указана";
            power = 0.0;
        }

        public Equipment(string model, double power)
        {
            Model = model;
            Power = power;
        }

        public Equipment(Equipment other)
        {
            model = other.model;
            power = other.power;
        }

        public void Show()
        {
            Console.WriteLine("Оборудование: " + model + ", мощность: " + power.ToString("F1") + " кВт");
        }

        public void Init()
        {
            ConsoleInput.ReadStringSafely("Модель оборудования: ", out var buf);
            Model = buf;
            ConsoleInput.ReadDoubleSafely("Мощность (кВт): ", out var value);
            Power = value;
        }

        public void RandomInit()
        {
            Model = RandomData.Pick(RandomData.EquipmentModels);
            Power = Math.Round(RandomData.Rnd.NextDouble() * 99 + 1, 1);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            var other = (Equipment)obj;
            return model == other.model && power == other.power;
        }

        public override int GetHashCode()
        {
            return model.GetHashCode();
        }
    }

    public class SortByWorkers : IComparer
    {
        int IComparer.Compare(object ob1, object ob2)
        {
            var p1 = (Production)ob1;
            var p2 = (Production)ob2;
            return p1.WorkersCount.CompareTo(p2.WorkersCount);
        }
    }

    public class SortByOutput : IComparer
    {
        int IComparer.Compare(object ob1, object ob2)
        {
            var p1 = (Production)ob1;
            var p2 = (Production)ob2;
            return p1.MonthlyOutput.CompareTo(p2.MonthlyOutput);
        }
    }
}