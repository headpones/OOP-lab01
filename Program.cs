using System;

class Subscriber
{
    public string FullName;
    public string PhoneNumber;
    public string Address;
    public string TariffPlan;
    public int MinutesUsed;
    public int InternetUsedMb;
    public double MonthlyFee;
    public DateTime ConnectionDate;
    public bool HasUnlimitedInternet;

    public double GetCostPerMinute()
    {
        if (MinutesUsed == 0) return 0;
        return MonthlyFee / MinutesUsed;
    }

    // Метод для виведення інформації
    public void PrintInfo()
    {
        Console.WriteLine("\n-----------------------------");
        Console.WriteLine("Дані про абонента:");
        Console.WriteLine($"ПІБ: {FullName}");
        Console.WriteLine($"Номер телефону: {PhoneNumber}");
        Console.WriteLine($"Адреса: {Address}");
        Console.WriteLine($"Тарифний план: {TariffPlan}");
        Console.WriteLine($"Використані хвилини: {MinutesUsed}");
        Console.WriteLine($"Використаний інтернет: {InternetUsedMb} МБ");

        Console.WriteLine(HasUnlimitedInternet ? "Інтернет: безлімітний" : "Інтернет: обмежений");

        Console.WriteLine($"Місячна абонплата: {MonthlyFee} грн");
        Console.WriteLine($"Дата підключення: {ConnectionDate.ToShortDateString()}");
        Console.WriteLine($"Середня вартість хвилини: {GetCostPerMinute():0.00} грн");
        Console.WriteLine("-----------------------------");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть ПІБ абонента: ");
        string sFullName = Console.ReadLine();

        Console.Write("Введіть номер телефону: ");
        string sPhoneNumber = Console.ReadLine();

        Console.Write("Введіть адресу: ");
        string sAddress = Console.ReadLine();

        Console.Write("Введіть тарифний план: ");
        string sTariff = Console.ReadLine();

        Console.Write("Введіть кількість використаних хвилин: ");
        int sMinutes = int.Parse(Console.ReadLine());

        Console.Write("Введіть кількість використаного інтернету (МБ): ");
        int sInternet = int.Parse(Console.ReadLine());

        Console.Write("Введіть місячну абонплату (грн): ");
        double sFee = double.Parse(Console.ReadLine());

        Console.Write("Введіть дату підключення (рррр-мм-дд): ");
        DateTime sDate = DateTime.Parse(Console.ReadLine());

        Console.Write("Чи має абонент безлімітний інтернет? (a - так, b - ні): ");
        ConsoleKeyInfo keyUnlimited = Console.ReadKey();
        bool hasUnlimited = keyUnlimited.Key == ConsoleKey.A;
        Console.WriteLine();

        Subscriber abonent = new Subscriber
        {
            FullName = sFullName,
            PhoneNumber = sPhoneNumber,
            Address = sAddress,
            TariffPlan = sTariff,
            MinutesUsed = sMinutes,
            InternetUsedMb = sInternet,
            MonthlyFee = sFee,
            ConnectionDate = sDate,
            HasUnlimitedInternet = hasUnlimited
        };

        abonent.PrintInfo();

        Console.ReadKey();
    }
}