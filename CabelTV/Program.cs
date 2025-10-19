using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

// Тип абонента
public enum SubscriberType
{
    Residential,    // Домашній
    Commercial,     // Комерційний
    Government,     // Державний
    Premium         // Преміум
}

// Клас абонента
public class CableTVSubscriber
{
    public int AccountNumber { get; set; }
    public string FullName { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public int ContractNumber { get; set; }
    public DateTime ContractDate { get; set; }
    public bool HasBenefits { get; set; }
    public SubscriberType SubscriberType { get; set; }
    public string TariffPlan { get; set; }

    public CableTVSubscriber() { }

    public CableTVSubscriber(int accountNumber, string fullName, string address,
                           string phoneNumber, int contractNumber, DateTime contractDate,
                           bool hasBenefits, SubscriberType subscriberType, string tariffPlan)
    {
        AccountNumber = accountNumber;
        FullName = fullName;
        Address = address;
        PhoneNumber = phoneNumber;
        ContractNumber = contractNumber;
        ContractDate = contractDate;
        HasBenefits = hasBenefits;
        SubscriberType = subscriberType;
        TariffPlan = tariffPlan;
    }

    // Метод для форматування в рядок для запису в файл
    public string ToFileString()
    {
        return $"{AccountNumber}|{FullName}|{Address}|{PhoneNumber}|{ContractNumber}|" +
               $"{ContractDate:yyyy-MM-dd}|{HasBenefits}|{SubscriberType}|{TariffPlan}";
    }

    // Метод для парсингу з рядка файлу
    public static CableTVSubscriber FromFileString(string fileLine)
    {
        var parts = fileLine.Split('|');
        if (parts.Length != 9) return null;

        return new CableTVSubscriber
        {
            AccountNumber = int.Parse(parts[0]),
            FullName = parts[1],
            Address = parts[2],
            PhoneNumber = parts[3],
            ContractNumber = int.Parse(parts[4]),
            ContractDate = DateTime.Parse(parts[5]),
            HasBenefits = bool.Parse(parts[6]),
            SubscriberType = (SubscriberType)Enum.Parse(typeof(SubscriberType), parts[7]),
            TariffPlan = parts[8]
        };
    }

    public override string ToString()
    {
        return $"Рахунок: {AccountNumber}, ПІП: {FullName}, Адреса: {Address}, " +
               $"Телефон: {PhoneNumber}, Договір: {ContractNumber}, " +
               $"Дата: {ContractDate:dd.MM.yyyy}, Пільги: {(HasBenefits ? "Так" : "Ні")}, " +
               $"Тип: {SubscriberType}, Тариф: {TariffPlan}";
    }
}

public class CableTVService
{
    private List<CableTVSubscriber> subscribers;
    private readonly string dataFilePath;
    private List<string> availableTariffs;

    public CableTVService(string filePath = "subscribers.txt")
    {
        dataFilePath = filePath;
        subscribers = new List<CableTVSubscriber>();
        InitializeTariffs();
        LoadData();
    }

    // Ініціалізація доступних тарифів
    private void InitializeTariffs()
    {
        availableTariffs = new List<string>
        {
            "Базовий",
            "Стандарт",
            "Преміум",
            "Ультра",
            "Дитячий",
            "Спортивний",
            "Кінопреміум"
        };
    }

    // Завантаження даних з текстового файлу
    private void LoadData()
    {
        try
        {
            if (File.Exists(dataFilePath))
            {
                subscribers.Clear();
                string[] lines = File.ReadAllLines(dataFilePath, Encoding.UTF8);

                foreach (string line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        var subscriber = CableTVSubscriber.FromFileString(line);
                        if (subscriber != null)
                        {
                            subscribers.Add(subscriber);
                        }
                    }
                }
                Console.WriteLine($"Завантажено {subscribers.Count} абонентів з файлу {dataFilePath}.");
            }
            else
            {
                Console.WriteLine("Файл даних не знайдено. Буде створено новий при збереженні.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка завантаження даних: {ex.Message}");
            subscribers = new List<CableTVSubscriber>();
        }
    }

    // Збереження даних у текстовий файл
    public void SaveData()
    {
        try
        {
            var lines = subscribers.Select(s => s.ToFileString()).ToArray();
            File.WriteAllLines(dataFilePath, lines, Encoding.UTF8);
            Console.WriteLine($"Дані збережено у файл: {dataFilePath}");
            Console.WriteLine($"Усього абонентів: {subscribers.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка збереження даних: {ex.Message}");
        }
    }

    // Додавання нового абонента
    public void AddSubscriber(CableTVSubscriber subscriber)
    {
        subscribers.Add(subscriber);
        Console.WriteLine("Абонента додано успішно!");
    }

    // Показати доступні тарифи
    public void DisplayAvailableTariffs()
    {
        Console.WriteLine("\n=== ДОСТУПНІ ТАРИФИ ===");
        for (int i = 0; i < availableTariffs.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {availableTariffs[i]}");
        }
    }

    // Вибір тарифу
    public string SelectTariff()
    {
        DisplayAvailableTariffs();
        Console.Write("Виберіть тариф (1-{0}): ", availableTariffs.Count);
        if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= availableTariffs.Count)
        {
            return availableTariffs[choice - 1];
        }
        return availableTariffs[0]; // Базовий тариф за замовчуванням
    }

    // Введення даних з клавіатури
    public CableTVSubscriber InputSubscriberFromKeyboard()
    {
        Console.WriteLine("\n=== ВВЕДЕННЯ НОВОГО АБОНЕНТА ===");

        try
        {
            Console.Write("Номер рахунку: ");
            int accountNumber = int.Parse(Console.ReadLine());

            Console.Write("ПІП абонента: ");
            string fullName = Console.ReadLine();

            Console.Write("Адреса: ");
            string address = Console.ReadLine();

            Console.Write("Номер телефону: ");
            string phoneNumber = Console.ReadLine();

            Console.Write("Номер договору: ");
            int contractNumber = int.Parse(Console.ReadLine());

            Console.Write("Дата договору (рррр-мм-дд): ");
            DateTime contractDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Наявність пільг (так/ні): ");
            bool hasBenefits = Console.ReadLine().ToLower() == "так";

            Console.WriteLine("Тип абонента:");
            Console.WriteLine("1 - Домашній");
            Console.WriteLine("2 - Комерційний");
            Console.WriteLine("3 - Державний");
            Console.WriteLine("4 - Преміум");
            Console.Write("Виберіть тип (1-4): ");
            int typeChoice = int.Parse(Console.ReadLine());
            SubscriberType subscriberType = (SubscriberType)(typeChoice - 1);

            Console.WriteLine("\nВибір тарифного плану:");
            string selectedTariff = SelectTariff();

            return new CableTVSubscriber(accountNumber, fullName, address, phoneNumber,
                                       contractNumber, contractDate, hasBenefits,
                                       subscriberType, selectedTariff);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка введення даних: {ex.Message}");
            return null;
        }
    }

    // Виведення всіх абонентів
    public void DisplayAllSubscribers()
    {
        Console.WriteLine("\n=== ВСІ АБОНЕНТИ ===");
        if (subscribers.Count == 0)
        {
            Console.WriteLine("Абонентів не знайдено.");
            return;
        }

        for (int i = 0; i < subscribers.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {subscribers[i]}");
        }
    }

    // Пошук за номером договору
    public void SearchByContractNumber()
    {
        Console.Write("\nВведіть номер договору для пошуку: ");
        if (int.TryParse(Console.ReadLine(), out int contractNumber))
        {
            var results = subscribers.Where(s => s.ContractNumber == contractNumber).ToList();
            DisplaySearchResults(results, $"ПОШУК ЗА ДОГОВОРОМ №{contractNumber}");
        }
        else
        {
            Console.WriteLine("Некоректний номер договору!");
        }
    }

    // Пошук за іменем абонента
    public void SearchByName()
    {
        Console.Write("\nВведіть ім'я абонента для пошуку: ");
        string name = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(name))
        {
            var results = subscribers.Where(s =>
                s.FullName.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplaySearchResults(results, $"ПОШУК ЗА ІМЕНЕМ '{name}'");
        }
        else
        {
            Console.WriteLine("Некоректне ім'я для пошуку!");
        }
    }

    // Пошук за тарифним планом
    public void SearchByTariffPlan()
    {
        Console.WriteLine("\nПошук за тарифним планом:");
        DisplayAvailableTariffs();
        Console.Write("Виберіть тариф для пошуку (1-{0}): ", availableTariffs.Count);
        
        if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= availableTariffs.Count)
        {
            string tariffName = availableTariffs[choice - 1];
            var results = subscribers.Where(s => s.TariffPlan == tariffName).ToList();
            DisplaySearchResults(results, $"ПОШУК ЗА ТАРИФОМ '{tariffName}'");
        }
        else
        {
            Console.WriteLine("Некоректний вибір тарифу!");
        }
    }

    // Відображення результатів пошуку
    private void DisplaySearchResults(List<CableTVSubscriber> results, string searchType)
    {
        Console.WriteLine($"\n=== {searchType} ===");
        if (results.Count == 0)
        {
            Console.WriteLine("Абонентів не знайдено.");
        }
        else
        {
            Console.WriteLine($"Знайдено {results.Count} абонентів:");
            foreach (var subscriber in results)
            {
                Console.WriteLine($"  - {subscriber}");
            }
        }
    }

    // Генерація тестових даних
    public void GenerateTestData()
    {
        var testSubscribers = new List<CableTVSubscriber>
        {
            new CableTVSubscriber(1001, "Іваненко Петро Сидорович", "м. Київ, вул. Хрещатик, 1",
                                "+380501234567", 2024001, new DateTime(2024, 1, 15),
                                true, SubscriberType.Residential, "Стандарт"),
            new CableTVSubscriber(1002, "Петренко Марія Іванівна", "м. Львів, вул. Свободи, 25",
                                "+380671234568", 2024002, new DateTime(2024, 2, 20),
                                false, SubscriberType.Commercial, "Преміум"),
            new CableTVSubscriber(1003, "Сидоренко Олександр Володимирович", "м. Одеса, вул. Дерибасівська, 10",
                                "+380631234569", 2024003, new DateTime(2024, 3, 10),
                                true, SubscriberType.Government, "Базовий"),
            new CableTVSubscriber(1004, "Коваленко Ірина Сергіївна", "м. Харків, вул. Сумська, 50",
                                "+380661234570", 2024004, new DateTime(2024, 1, 25),
                                false, SubscriberType.Premium, "Ультра"),
            new CableTVSubscriber(1005, "Мельник Тарас Олегович", "м. Дніпро, вул. Набережна, 75",
                                "+380501234571", 2024005, new DateTime(2024, 4, 5),
                                true, SubscriberType.Residential, "Стандарт")
        };

        subscribers.AddRange(testSubscribers);
        SaveData();
        Console.WriteLine("Тестові дані згенеровано успішно!");
    }

    // Перевірка наявності даних
    public bool HasData()
    {
        return subscribers.Count > 0;
    }

    // Метод для отримання шляху до файлу (для виводу в Main)
    public string GetDataFilePath()
    {
        return dataFilePath;
    }
}

class Program
{
    static void Main(string[] args)
    {
        CableTVService service = new CableTVService();
        bool exit = false;

        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== СИСТЕМА УПРАВЛІННЯ АБОНЕНТАМИ КАБЕЛЬНОГО ТЕЛЕБАЧЕННЯ ===");
        Console.WriteLine($"Файл даних: {service.GetDataFilePath()}");

        while (!exit)
        {
            DisplayMenu();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    service.DisplayAllSubscribers();
                    break;

                case "2":
                    var newSubscriber = service.InputSubscriberFromKeyboard();
                    if (newSubscriber != null)
                    {
                        service.AddSubscriber(newSubscriber);
                        service.SaveData(); // Автоматично зберігаємо після додавання
                    }
                    break;

                case "3":
                    service.SearchByContractNumber();
                    break;

                case "4":
                    service.SearchByName();
                    break;

                case "5":
                    service.SearchByTariffPlan();
                    break;

                case "6":
                    service.GenerateTestData();
                    break;

                case "7":
                    service.SaveData();
                    break;

                case "8":
                    Console.WriteLine($"Загальна кількість абонентів: {service.HasData()}");
                    break;

                case "0":
                    service.SaveData(); // Автоматичне збереження при виході
                    exit = true;
                    Console.WriteLine("Дякуємо за використання програми!");
                    break;

                default:
                    Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");
                    break;
            }

            if (!exit)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
        Console.WriteLine("1 - Показати всіх абонентів");
        Console.WriteLine("2 - Додати нового абонента");
        Console.WriteLine("3 - Пошук за номером договору");
        Console.WriteLine("4 - Пошук за іменем абонента");
        Console.WriteLine("5 - Пошук за тарифним планом");
        Console.WriteLine("6 - Згенерувати тестові дані");
        Console.WriteLine("7 - Зберегти дані у файл");
        Console.WriteLine("8 - Показати статистику");
        Console.WriteLine("0 - Вийти з програми");
        Console.Write("Виберіть опцію: ");
    }
}