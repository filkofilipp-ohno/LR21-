using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace DeliveryServiceConsole
{
    public enum OrderStatus
    {
        Forming,
        InProcessing,
        Delivering,
        Delivered
    }

    public class Customer
    {
        private string code;
        private string fullName;
        private string contactPhone;
        private bool privileged;

        public string Code { get => code; set => code = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public string ContactPhone { get => contactPhone; set => contactPhone = value; }
        public bool Privileged { get => privileged; set => privileged = value; }

        public Customer(string code, string fullName, string contactPhone, bool privileged)
        {
            if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Код не может быть пустым.", nameof(code));
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Имя не может быть пустым.", nameof(fullName));

            this.code = code;
            this.fullName = fullName;
            this.contactPhone = contactPhone;
            this.privileged = privileged;
        }

        public override string ToString()
        {
            return $"{fullName} (Код: {code}) {(privileged ? "[Привилегированный]" : "")}";
        }
    }

    public class Item
    {
        private string article;
        private string name;
        private decimal unitPrice;

        public string Article { get => article; set => article = value; }
        public string Name { get => name; set => name = value; }
        public decimal UnitPrice
        {
            get => unitPrice;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "Стоимость товара не может быть отрицательной.");
                unitPrice = value;
            }
        }

        public Item(string article, string name, decimal unitPrice)
        {
            if (string.IsNullOrWhiteSpace(article)) throw new ArgumentException("Артикул не может быть пустым.", nameof(article));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Название не может быть пустым.", nameof(name));
            if (unitPrice < 0) throw new ArgumentOutOfRangeException(nameof(unitPrice), "Стоимость товара не может быть отрицательной.");

            this.article = article;
            this.name = name;
            this.unitPrice = unitPrice;
        }

        public override string ToString()
        {
            return $"[{article}] {name} — {unitPrice:C2}";
        }
    }

    public class OrderLine
    {
        private Item item;
        private int quantity;

        public Item Item
        {
            get => item;
            set => item = value ?? throw new ArgumentNullException(nameof(value), "Товар для позиции заказа не может быть задан как null.");
        }

        public int Quantity
        {
            get => quantity;
            set
            {
                if (value <= 0) throw new ArgumentOutOfRangeException(nameof(value), "Количество товара должно быть больше нуля.");
                quantity = value;
            }
        }

        public decimal Cost => item.UnitPrice * quantity;

        public OrderLine(Item item, int quantity)
        {
            this.Item = item ?? throw new ArgumentNullException(nameof(item), "Товар для позиции заказа не может быть задан как null.");
            this.Quantity = quantity;
        }
    }

    public class Order
    {
        private string number;
        private DateTime creationDate;
        private string address;
        private bool expressDelivery;
        private Customer customer;
        private List<OrderLine> lines = new List<OrderLine>();

        private OrderStatus status;
        private DateTime? confirmationDate;
        private DateTime? dispatchDate;
        private DateTime? deliveryDate;

        public string Number { get => number; set => number = value; }
        public DateTime CreationDate { get => creationDate; set => creationDate = value; }
        public string Address { get => address; set => address = value; }
        public bool ExpressDelivery { get => expressDelivery; set => expressDelivery = value; }
        public Customer Customer { get => customer; set => customer = value; }
        public List<OrderLine> Lines => lines;
        public OrderStatus Status => status;
        public DateTime? ConfirmationDate => confirmationDate;
        public DateTime? DispatchDate => dispatchDate;
        public DateTime? DeliveryDate => deliveryDate;

        public Order(string number, DateTime creationDate, string address, bool expressDelivery, Customer customer)
        {
            if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Номер заказа не может быть пустым.", nameof(number));
            if (string.IsNullOrWhiteSpace(address)) throw new ArgumentException("Адрес не может быть пустым.", nameof(address));

            this.number = number;
            this.creationDate = creationDate;
            this.address = address;
            this.expressDelivery = expressDelivery;
            this.customer = customer ?? throw new ArgumentNullException(nameof(customer));

            this.status = OrderStatus.InProcessing;
            this.confirmationDate = Program.NowMsk();
        }

        public void MoveToDelivering()
        {
            if (status != OrderStatus.InProcessing)
                throw new InvalidOperationException("Можно перевести в доставку только из состояния 'В обработке'.");

            status = OrderStatus.Delivering;
            dispatchDate = Program.NowMsk();
        }

        public void MoveToDelivered()
        {
            if (status != OrderStatus.Delivering)
                throw new InvalidOperationException("Можно завершить доставку только из состояния 'Доставляется'.");

            status = OrderStatus.Delivered;
            deliveryDate = Program.NowMsk();
        }

        public decimal GetBaseCost()
        {
            decimal total = 0;
            foreach (var line in lines)
                total += line.Cost;

            if (expressDelivery)
                total *= 1.25m;

            return total;
        }

        public decimal GetTotalCost(IDiscountRule discount)
        {
            decimal baseCost = GetBaseCost();
            if (discount == null) return baseCost;
            return baseCost - discount.CalculateDiscount(this);
        }
    }

    public interface IDiscountRule
    {
        string Name { get; }
        bool IsApplicable(Order order);
        decimal CalculateDiscount(Order order);
    }

    public class DiscountOver1000 : IDiscountRule
    {
        public string Name => "Скидка 5% (сумма > 1000)";
        public bool IsApplicable(Order order) => order.GetBaseCost() > 1000;
        public decimal CalculateDiscount(Order order) => order.GetBaseCost() * 0.05m;
    }

    public class DiscountOver1500 : IDiscountRule
    {
        public string Name => "Скидка 10% (сумма > 1500)";
        public bool IsApplicable(Order order) => order.GetBaseCost() > 1500;
        public decimal CalculateDiscount(Order order) => order.GetBaseCost() * 0.10m;
    }

    public class PrivilegedDiscount : IDiscountRule
    {
        public string Name => "Скидка 7% (привилегированный клиент)";
        public bool IsApplicable(Order order) => order.Customer.Privileged;
        public decimal CalculateDiscount(Order order) => order.GetBaseCost() * 0.07m;
    }

    public class PrivilegedOver1500Discount : IDiscountRule
    {
        public string Name => "Скидка 15% (привилегированный + сумма > 1500)";
        public bool IsApplicable(Order order) => order.Customer.Privileged && order.GetBaseCost() > 1500;
        public decimal CalculateDiscount(Order order) => order.GetBaseCost() * 0.15m;
    }

    public class NewYearDiscount : IDiscountRule
    {
        public string Name => "Скидка 12% (25 декабря — 7 января)";
        public bool IsApplicable(Order order)
        {
            DateTime d = order.CreationDate;
            return (d.Month == 12 && d.Day >= 25) || (d.Month == 1 && d.Day <= 7);
        }
        public decimal CalculateDiscount(Order order) => order.GetBaseCost() * 0.12m;
    }

    public class ArticleUT75XDiscount : IDiscountRule
    {
        public string Name => "Скидка 4% (только на товар UT-75X)";
        public bool IsApplicable(Order order)
        {
            foreach (var line in order.Lines)
                if (line.Item.Article == "UT-75X") return true;
            return false;
        }
        public decimal CalculateDiscount(Order order)
        {
            decimal discountBase = 0;
            foreach (var line in order.Lines)
                if (line.Item.Article == "UT-75X") discountBase += line.Cost;
            return discountBase * 0.04m;
        }
    }

    class Program
    {
        public static DateTime NowMsk()
        {
            return TimeZoneInfo.ConvertTime(DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("Russian Standard Time"));
        }

        private static List<Customer> customers = new List<Customer>();
        private static List<Item> items = new List<Item>();
        private static List<IDiscountRule> discountRules = new List<IDiscountRule>()
        {
            new DiscountOver1000(),
            new DiscountOver1500(),
            new PrivilegedDiscount(),
            new PrivilegedOver1500Discount(),
            new NewYearDiscount(),
            new ArticleUT75XDiscount()
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("ru-RU");

            InitializeData();

            string number;
            do
            {
                Console.Write("Введите номер заказа: ");
                number = Console.ReadLine().Trim();
            } while (string.IsNullOrWhiteSpace(number));

            Console.Write("Введите дату поступления (ДД.ММ.ГГГГ): ");
            DateTime date;
            while (true)
            {
                string input = Console.ReadLine().Trim();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                {
                    if (date.Date < NowMsk().Date)
                    {
                        Console.Write("Ошибка: дата не может быть раньше текущей. Повторите ввод: ");
                        continue;
                    }
                    break;
                }
                Console.Write("Ошибка: введите дату в формате ДД.ММ.ГГГГ: ");
            }

            Console.WriteLine("\nВыберите клиента:");
            for (int i = 0; i < customers.Count; i++)
                Console.WriteLine($"{i + 1}. {customers[i]}");

            int customerIndex = ReadIntegerRange("Номер клиента: ", 1, customers.Count) - 1;
            Customer selectedCustomer = customers[customerIndex];

            string address;
            do
            {
                Console.Write("\nВведите адрес доставки: ");
                address = Console.ReadLine().Trim();
            } while (string.IsNullOrWhiteSpace(address));

            bool isExpress = false;
            while (true)
            {
                Console.Write("Доставка срочная? (да/нет): ");
                string expressInput = Console.ReadLine().Trim().ToLower();
                if (expressInput == "да") { isExpress = true; break; }
                if (expressInput == "нет") { isExpress = false; break; }
                Console.WriteLine("Ошибка: введите 'да' или 'нет'.");
            }

            Order order = new Order(number, date, address, isExpress, selectedCustomer);

            Console.WriteLine("\nЗаказ автоматически переведён в статус 'В обработке'.");
            Console.WriteLine($"Дата подтверждения: {order.ConfirmationDate}");

            
            Console.WriteLine("\nПередаём заказ в доставку...");
            order.MoveToDelivering();
            Console.WriteLine($"Статус: {order.Status}. Дата отправки: {order.DispatchDate}");

            Console.Write("\nВведите дату и время доставки (ДД.ММ.ГГГГ ЧЧ:ММ): ");
            DateTime deliveryMoment;
            while (true)
            {
                string input = Console.ReadLine().Trim();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out deliveryMoment))
                {
                    if (deliveryMoment < NowMsk())
                    {
                        Console.Write("Ошибка: время доставки не может быть раньше текущего. Повторите ввод: ");
                        continue;
                    }
                    break;
                }
                Console.Write("Ошибка: введите дату в формате ДД.ММ.ГГГГ ЧЧ:ММ: ");
            }

            Console.WriteLine("\nОжидаем наступления времени доставки...");

            while (NowMsk() < deliveryMoment)
            {
                Thread.Sleep(1000);
            }

            order.MoveToDelivered();
            Console.WriteLine($"Статус: {order.Status}. Дата доставки: {order.DeliveryDate}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static void InitializeData()
        {
            customers.Add(new Customer("C001", "Иванов Иван Иванович", "+79991112233", true));
            customers.Add(new Customer("C002", "Петров Петр Петрович", "+79994445566", false));

            items.Add(new Item("A100", "Смартфон X", 1200.00m));
            items.Add(new Item("A200", "Беспроводные наушники", 150.00m));
            items.Add(new Item("A300", "Зарядное устройство Type-C", 30.00m));
            items.Add(new Item("A400", "Защитное стекло", 15.50m));
            items.Add(new Item("A500", "Чехол для телефона", 25.00m));
            items.Add(new Item("A600", "Внешний аккумулятор 10000mAh", 80.00m));
            items.Add(new Item("A700", "Кабель USB-Lighting", 20.00m));
            items.Add(new Item("UT-75X", "Универсальный держатель", 50.00m));
        }

        private static int ReadIntegerRange(string prompt, int min, int max)
        {
            int result;
            if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);

            while (!int.TryParse(Console.ReadLine(), out result) || result < min || result > max)
                Console.Write($"Ошибка ввода. Введите число от {min} до {max}: ");

            return result;
        }
    }
}
