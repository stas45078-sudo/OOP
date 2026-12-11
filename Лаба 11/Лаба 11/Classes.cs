using System;
using System.Collections;
using System.Collections.Generic;

namespace ProductionNamespace
{
    public interface IInit
    {
        void Init();
        void RandomInit();
    }

    public class Director : ICloneable
    {
        private string name;
        private int experience;

        public string Name
        {
            get => name;
            set => name = string.IsNullOrWhiteSpace(value) ? "Не указан" : value.Trim();
        }

        public int Experience
        {
            get => experience;
            set => experience = (value >= 0 && value <= 60) ? value : 0;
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
            if (obj == null || GetType() != obj.GetType())
                return false;
            var other = (Director)obj;
            return name == other.name && experience == other.experience;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, experience);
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
            get => name;
            set => name = string.IsNullOrWhiteSpace(value) ? "Без названия" : value.Trim();
        }

        public int WorkersCount
        {
            get => workersCount;
            set => workersCount = (value >= 0 && value <= 100000) ? value : 0;
        }

        public double MonthlyOutput
        {
            get => monthlyOutput;
            set => monthlyOutput = value >= 0 ? value : 0.0;
        }

        public Director Director
        {
            get => director;
            set => director = value ?? new Director();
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

        public virtual void Show()
        {
            Console.WriteLine(ToString());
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
            if (obj == null || GetType() != obj.GetType())
                return false;
            var other = (Production)obj;
            return name == other.name
                && workersCount == other.workersCount
                && monthlyOutput == other.monthlyOutput
                && director.Equals(other.director);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(name, workersCount, monthlyOutput, director);
        }

        public override string ToString()
        {
            return "Производство " + GetCommonText();
        }

        public int CompareTo(object obj)
        {
            if (obj == null)
                return 1;
            var other = obj as Production;
            if (other == null)
                throw new ArgumentException("Объект не является производством");
            return string.CompareOrdinal(name, other.name);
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

        protected string GetCommonText()
        {
            return "«" + name + "», работников: " + workersCount
                + ", выпуск: " + monthlyOutput.ToString("F1")
                + " ед./мес., директор: " + director;
        }
    }

    public class Shop : Production
    {
        protected int shopNumber;
        protected string specialization;
        protected string factoryName;

        public int ShopNumber
        {
            get => shopNumber;
            set => shopNumber = (value >= 1 && value <= 99) ? value : 1;
        }

        public string Specialization
        {
            get => specialization;
            set => specialization = string.IsNullOrWhiteSpace(value) ? "Общий" : value.Trim();
        }

        public string FactoryName
        {
            get => factoryName;
            set => factoryName = string.IsNullOrWhiteSpace(value) ? "Не указана" : value.Trim();
        }

        public Production BaseProduction => new Production(this);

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
            if (!base.Equals(obj))
                return false;
            var other = (Shop)obj;
            return shopNumber == other.shopNumber
                && specialization == other.specialization
                && factoryName == other.factoryName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), shopNumber, specialization, factoryName);
        }

        public override string ToString()
        {
            return "Цех №" + shopNumber + " (" + specialization + "), фабрика «" + factoryName + "»: "
                + GetCommonText();
        }
    }

    public class Workroom : Production
    {
        protected string profile;
        protected int machinesCount;

        public string Profile
        {
            get => profile;
            set => profile = string.IsNullOrWhiteSpace(value) ? "Общая" : value.Trim();
        }

        public int MachinesCount
        {
            get => machinesCount;
            set => machinesCount = (value >= 0 && value <= 500) ? value : 0;
        }

        public Production BaseProduction => new Production(this);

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
            if (!base.Equals(obj))
                return false;
            var other = (Workroom)obj;
            return profile == other.profile && machinesCount == other.machinesCount;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), profile, machinesCount);
        }

        public override string ToString()
        {
            return "Мастерская (профиль: " + profile + ", станков: " + machinesCount + "): "
                + GetCommonText();
        }
    }

    public class Factory : Production
    {
        protected int foundationYear;
        protected int shopsCount;

        public int FoundationYear
        {
            get => foundationYear;
            set => foundationYear = (value >= 1800 && value <= DateTime.Now.Year) ? value : 1900;
        }

        public int ShopsCount
        {
            get => shopsCount;
            set => shopsCount = (value >= 1 && value <= 100) ? value : 1;
        }

        public Production BaseProduction => new Production(this);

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
            if (!base.Equals(obj))
                return false;
            var other = (Factory)obj;
            return foundationYear == other.foundationYear && shopsCount == other.shopsCount;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), foundationYear, shopsCount);
        }

        public override string ToString()
        {
            return "Фабрика (основана в " + foundationYear + ", цехов: " + shopsCount + "): "
                + GetCommonText();
        }
    }

    public class SortByWorkers : IComparer, IComparer<Production>
    {
        public int Compare(Production first, Production second)
        {
            return first.WorkersCount.CompareTo(second.WorkersCount);
        }

        int IComparer.Compare(object first, object second)
        {
            return Compare((Production)first, (Production)second);
        }
    }

    public class SortByOutput : IComparer, IComparer<Production>
    {
        public int Compare(Production first, Production second)
        {
            return first.MonthlyOutput.CompareTo(second.MonthlyOutput);
        }

        int IComparer.Compare(object first, object second)
        {
            return Compare((Production)first, (Production)second);
        }
    }
}
