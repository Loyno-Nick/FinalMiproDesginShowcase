namespace Design_Pattern_Showcase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine("Observer Pattern Demo\n");
            JPMorgan jPMorgan = new JPMorgan("JPM", 150.00);

            IInvestor investor1 = new Investor("Alan");
            IInvestor investor2 = new Investor("Izzy");
            IInvestor investor3 = new Investor("Gabby");

            jPMorgan.Attach(investor1);
            jPMorgan.Attach(investor2);
            jPMorgan.Attach(investor3);

            Console.WriteLine("Inital Quote :" + jPMorgan.Quote);

            Console.WriteLine("\nChanging Quote to 145.00");
            jPMorgan.Quote = 145.00;

            jPMorgan.Detach(investor3);
            Console.WriteLine("Investor 3 Gabby decided to not follow alerts anymore, unsubscribed.");

            Console.WriteLine("\nChanging Quote to 90.00");
            jPMorgan.Quote = 90.00;

            Console.WriteLine("\nChanging Quote to 80.00");
            jPMorgan.Quote = 80.00;

            Console.WriteLine("\nChanging Quote to 180.00");
            jPMorgan.Quote = 180;

            Console.WriteLine("-------------------------------------------------------------\n");

            Console.WriteLine("Singleton Pattern Demo");


            Console.WriteLine("\n--- First Request (s1) ---");
            Singleton s1 = Singleton.Instance;

            //Accessing the instance again
            Console.WriteLine("\n--- Second Request (s2) ---");
            Singleton s2 = Singleton.Instance;

            //Accessing the instance a third time
            Console.WriteLine("\n--- Third Request (s3) ---");
            Singleton s3 = Singleton.Instance;


            Console.WriteLine("-------------------------------------------------------------\n");

            Console.WriteLine("Decorator Pattern Demo");

            DecoratorPatternDemo.ICoffeeDecorator coffee = new DecoratorPatternDemo.BaseCoffee();
            Console.WriteLine($"Order 1: {coffee.TypeOfCoffee()} - Price: {coffee.CoffeePrice():C}");
            coffee = new DecoratorPatternDemo.MilkDecorator(coffee);
            coffee = new DecoratorPatternDemo.WhipDecorator(coffee);
            Console.WriteLine($"Order 2: {coffee.TypeOfCoffee()} - Price: {coffee.CoffeePrice():C}");


            Console.WriteLine("-------------------------------------------------------------\n");

            Console.WriteLine("Factory Pattern Demo");
            FactoryPatternDemo.IParts part1 = FactoryPatternDemo.PartFactory.GetPart("Turbo");
            Console.WriteLine($"Part 1: {part1.PartType()}");
            FactoryPatternDemo.IParts part2 = FactoryPatternDemo.PartFactory.GetPart("SuperCharger");
            Console.WriteLine($"Part 2: {part2.PartType()}");

            Console.WriteLine("-------------------------------------------------------------\n");

            Console.WriteLine("Strategy Demo");

            Shipping shipping = new Shipping(new UPSGround());
            shipping.Ship();
            shipping.SetShipmentStrategy(new UPSNextDayAir());
            shipping.Ship();
            shipping.SetShipmentStrategy(new UPSTwoDayAir());
            shipping.Ship();
            Console.WriteLine("-------------------------------------------------------------\n");



        }
    }

    #region Observer Pattern

    //Observer Interface
    public interface IInvestor
    {
        void Update(Stock stock);
    }


    //Subject 
    public abstract class Stock
    {
        private string ticker;
        private double quote;
        private List<IInvestor> investors = new List<IInvestor>();

        public Stock(string ticker, double quote)
        {
            this.ticker = ticker;
            this.quote = quote;
        }


        //This makes the notification to all observers
        public void Attach(IInvestor investor)
        {
            investors.Add(investor);
        }

        //this removes the notification to all observers
        public void Detach(IInvestor investor)
        {
            investors.Remove(investor);
        }


        //This changes the quote and notifies all observers
        public void Notify()
        {
            foreach (IInvestor investor in investors)
            {
                investor.Update(this);
            }
            Console.WriteLine("Stock: " + ticker + ", Quote changed to: " + quote);
        }


        public double Quote
        {
            get { return quote; }
            set
            {
                if (quote != value)
                {
                    quote = value;
                    Notify();
                }
            }
        }

        public string Symbol
        {
            get { return ticker; }
        }


    }

    public class JPMorgan : Stock
    {
        public JPMorgan(string ticker, double quote) : base("JPM", quote)
        {
        }
    }

    public class Investor : IInvestor
    {
        private string name;
        private Stock stock;

        public Investor(string name)
        {
            this.name = name;
        }

        // The method called by the Subject to notify the Observer
        public void Update(Stock stock)
        {
            Console.WriteLine($"Investor {name} was notified:");
            Console.WriteLine($"- Stock: {stock.Symbol}, New Price: {stock.Quote:C}");

            // Specific reaction to stock price changes
            if (stock.Quote < 100.00)
            {
                float precentchange = (float)((stock.Quote - 150) / 150 * 100);


                Console.WriteLine($"Price is down to {stock.Quote}, {name} is down a total {precentchange:0.00}%");
            }

            if (stock.Quote > 175.00)
            {
                float precentchange = (float)((stock.Quote - 150) / 150 * 100);


                Console.WriteLine($"Price is up to {stock.Quote}, {name} is up a total {precentchange:0.00}%");
            }


        }

        // Reference to the stock the investor is currently observing
        public Stock Stock
        {
            get { return stock; }
            set { stock = value; }
        }
    }

    #endregion

    #region Decorator Pattern

    public class DecoratorPatternDemo
    {
        public interface ICoffeeDecorator
        {
            string TypeOfCoffee();

            double CoffeePrice();

        }

        // Base Coffee
        public class BaseCoffee : ICoffeeDecorator
        {
            public string TypeOfCoffee()
            {
                return "Base Coffee";
            }
            public double CoffeePrice()
            {
                return 2.00;
            }
        }
        // Milk Decorator
        public class MilkDecorator : ICoffeeDecorator
        {
            private readonly ICoffeeDecorator _coffeeDecorator;
            public MilkDecorator(ICoffeeDecorator coffeeDecorator)
            {
                _coffeeDecorator = coffeeDecorator;
            }
            public string TypeOfCoffee()
            {
                return _coffeeDecorator.TypeOfCoffee() + " + Milk";
            }
            public double CoffeePrice()
            {
                return _coffeeDecorator.CoffeePrice() + 0.50;
            }


        }


        // Whip Decorator
        public class WhipDecorator : ICoffeeDecorator
        {
            private readonly ICoffeeDecorator _coffeeDecorator;
            public WhipDecorator(ICoffeeDecorator coffeeDecorator)
            {
                _coffeeDecorator = coffeeDecorator;
            }
            public string TypeOfCoffee()
            {
                return _coffeeDecorator.TypeOfCoffee() + " + Cream";
            }
            public double CoffeePrice()
            {
                return _coffeeDecorator.CoffeePrice() + 0.25;
            }



        }

    }

    #endregion

    #region Singleton Pattern
    public class Singleton
    {
        //how many times the constructor is called.
        private static int instanceCount = 0;

        // The single, static instance. It is created when the class is loaded.
        private static Singleton instance = new Singleton();

        // Private constructor
        private Singleton()
        {

            instanceCount++;
            Console.WriteLine("Singleton instance created. Total count: " + instanceCount);
        }

        // Public static property for controlled access.
        public static Singleton Instance
        {
            get
            {
                // instance is requested/accessed.
                Console.WriteLine("Singleton instance requested.  Total count: " + instanceCount);
                return instance;
            }
        }
    }
    #endregion


    #region Factory Pattern
    public class FactoryPatternDemo
    {
        public interface IParts
        {
            string PartType();
        }


        public class Turbo : IParts
        {
            public string PartType()
            {
                return "Turbo Charger";
            }
        }

        public class SuperCharger : IParts
        {
            public string PartType()
            {
                return "Super Charger";
            }
        }


        public class UnknownPart : IParts
        {
            public string PartType()
            {
                return "Unknown Part";
            }
        }

        // Factory where all objects are created
        public class PartFactory
        {
            public static IParts GetPart(string partType)
            {
                switch (partType)
                {
                    case "Turbo":
                        return new Turbo();
                    case "SuperCharger":
                        return new SuperCharger();
                    default:
                        return new UnknownPart();
                }
            }
        }



    }


    #endregion


    #region Strategy Pattern
    public interface IShipmentStrategy
    {
        void ShipPackage();
    }

    public class UPSGround : IShipmentStrategy
    {
        public void ShipPackage()
        {
            Console.WriteLine("Shipping package via UPS Ground.");
        }
    }


    public class UPSNextDayAir : IShipmentStrategy
    {
        public void ShipPackage()
        {
            Console.WriteLine("Shipping package via UPS Next Day Air.");
        }
    } 

    public class UPSTwoDayAir : IShipmentStrategy
    {
        public void ShipPackage()
        {
            Console.WriteLine("Shipping package via UPS Two Day Air.");
        }
    }

    public class Shipping
    {
        private IShipmentStrategy _shipmentStrategy;

        public Shipping(IShipmentStrategy shipmentStrategy)
        {
            _shipmentStrategy = shipmentStrategy;
        }

        public void SetShipmentStrategy(IShipmentStrategy shipmentStrategy)
        {
            _shipmentStrategy = shipmentStrategy;
        }

        public void Ship()
        {
            _shipmentStrategy.ShipPackage();
        }
    }




    #endregion




}
