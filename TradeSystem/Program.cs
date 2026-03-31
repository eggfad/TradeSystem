using System;
using System.Collections.Generic;

namespace TradeSystem
{
    // Интерфейсы
    public interface ISellable
    {
        int SellPrice { get; }
        void Sell();
    }

    public interface IPurchasable
    {
        int BuyPrice { get; }
        void Buy();
    }

    public interface IExchangeable
    {
        string ExchangeItem { get; }
        void Exchange();
    }

    public interface IAuctionable
    {
        int StartingBid { get; }
        void StartAuction();
        void PlaceBid(int bid);
    }

    public interface IPriceable
    {
        int CurrentPrice { get; set; }
        void UpdatePrice(int demand);
    }

    // Базовый класс
    public abstract class TradeItem
    {
        public string Name { get; set; }
        public int BasePrice { get; set; }

        public TradeItem(string name, int basePrice)
        {
            Name = name;
            BasePrice = basePrice;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"{Name} - {BasePrice} монет");
        }
    }

    // Прямая продажа
    public class DirectSale : TradeItem, ISellable, IPurchasable
    {
        public DirectSale(string name, int price) : base(name, price) { }

        public int SellPrice => BasePrice;
        public int BuyPrice => BasePrice;

        public void Sell() => Console.WriteLine($"  Продажа {Name} за {SellPrice}");
        public void Buy() => Console.WriteLine($"  Покупка {Name} за {BuyPrice}");
    }

    // Аукцион
    public class Auction : TradeItem, IAuctionable
    {
        public int CurrentBid { get; private set; }
        public int StartingBid { get; private set; }

        public Auction(string name, int startPrice) : base(name, startPrice)
        {
            StartingBid = startPrice;
            CurrentBid = startPrice;
        }

        public void StartAuction() => Console.WriteLine($"  Аукцион: {Name} старт {StartingBid}");
        public void PlaceBid(int bid)
        {
            if (bid > CurrentBid)
            {
                CurrentBid = bid;
                Console.WriteLine($"  Новая ставка: {CurrentBid}");
            }
        }
    }

    // Бартер
    public class Barter : TradeItem, IExchangeable
    {
        public string ExchangeItem { get; private set; }

        public Barter(string name, int price, string exchange) : base(name, price)
        {
            ExchangeItem = exchange;
        }

        public void Exchange() => Console.WriteLine($"  Обмен {Name} на {ExchangeItem}");
    }

    // Комиссионка
    public class Commission : TradeItem, ISellable, IPriceable
    {
        public int CurrentPrice { get; set; }
        public int SellPrice => CurrentPrice;

        public Commission(string name, int price) : base(name, price)
        {
            CurrentPrice = price;
        }

        public void Sell() => Console.WriteLine($"  Продажа {Name} за {SellPrice}");
        public void UpdatePrice(int demand) => CurrentPrice = CurrentPrice * (100 + demand) / 100;
    }

    // Чёрный рынок
    public class BlackMarket : TradeItem, ISellable, IPurchasable, IPriceable
    {
        public int CurrentPrice { get; set; }
        public int SellPrice => CurrentPrice / 2;
        public int BuyPrice => CurrentPrice;

        public BlackMarket(string name, int price) : base(name, price)
        {
            CurrentPrice = price;
        }

        public void Sell() => Console.WriteLine($"  Чёрная продажа {Name} за {SellPrice}");
        public void Buy() => Console.WriteLine($"  Чёрная покупка {Name} за {BuyPrice}");
        public void UpdatePrice(int demand) => CurrentPrice = CurrentPrice * (100 + demand) / 100;
    }

    // Главная программа
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА ТОРГОВЛИ ===\n");

            // Создаём товары
            List<TradeItem> items = new List<TradeItem>
            {
                new DirectSale("Длинный меч", 150),
                new DirectSale("Кожаная броня", 80),
                new Auction("Легендарный меч", 1000),
                new Barter("Магический кристалл", 200, "Свиток"),
                new Commission("Картина", 500),
                new BlackMarket("Запретный свиток", 400)
            };

            // Выводим все товары
            Console.WriteLine("--- Товары в системе ---");
            foreach (var item in items)
            {
                item.ShowInfo();
            }

            Console.WriteLine("\n--- Операции ---");

            // Прямая продажа
            DirectSale sword = items[0] as DirectSale;
            if (sword != null)
            {
                sword.Buy();
                sword.Sell();
            }

            // Аукцион
            Auction legendary = items[2] as Auction;
            if (legendary != null)
            {
                legendary.StartAuction();
                legendary.PlaceBid(1200);
                legendary.PlaceBid(1500);
            }

            // Бартер
            Barter crystal = items[3] as Barter;
            if (crystal != null)
            {
                crystal.Exchange();
            }

            // Комиссионка
            Commission painting = items[4] as Commission;
            if (painting != null)
            {
                painting.UpdatePrice(10);
                painting.Sell();
            }

            // Чёрный рынок
            BlackMarket scroll = items[5] as BlackMarket;
            if (scroll != null)
            {
                scroll.UpdatePrice(20);
                scroll.Buy();
                scroll.Sell();
            }

            Console.WriteLine("\n=== Демонстрация интерфейсов ===");

            Console.WriteLine("\nISellable (можно продать):");
            foreach (var item in items)
            {
                if (item is ISellable s)
                    Console.WriteLine($"  {item.Name} - продажа");
            }

            Console.WriteLine("\nIPurchasable (можно купить):");
            foreach (var item in items)
            {
                if (item is IPurchasable p)
                    Console.WriteLine($"  {item.Name} - покупка");
            }

            Console.WriteLine("\nIExchangeable (можно обменять):");
            foreach (var item in items)
            {
                if (item is IExchangeable e)
                    Console.WriteLine($"  {item.Name} - обмен");
            }

            Console.WriteLine("\nIAuctionable (аукцион):");
            foreach (var item in items)
            {
                if (item is IAuctionable a)
                    Console.WriteLine($"  {item.Name} - аукцион");
            }

            Console.WriteLine("\nIPriceable (динамическая цена):");
            foreach (var item in items)
            {
                if (item is IPriceable pr)
                    Console.WriteLine($"  {item.Name} - цена меняется");
            }

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}