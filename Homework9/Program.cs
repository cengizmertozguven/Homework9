using System;
using System.Globalization;
using System.Text;

class Loan
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }

    public DateTime DueDate => LoanDate.AddDays(14);
}

class Program
{
    static void Main()
    {
        Console.Write("Üye Adı: ");
        string memberName = Console.ReadLine().Trim();

        Console.Write("Kitap Adı: ");
        string bookTitle = Console.ReadLine().Trim();

        Console.Write("Kitap Kodu (Örn: LIB-2026-0042): ");
        string bookCode = Console.ReadLine().Trim();

        string[] parts = bookCode.Split('-');
        if (!bookCode.StartsWith("LIB-") || parts.Length != 3)
        {
            Console.WriteLine("Hatalı kitap kodu formatı!");
            return;
        }

        Loan loan = new Loan
        {
            Member = memberName,
            Title = bookTitle,
            LoanDate = DateTime.Today
        };

        Console.Write("İade Tarihi (gg.aa.yyyy): ");
        string returnInput = Console.ReadLine().Trim();

        if (!DateTime.TryParseExact(returnInput, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime returnDate))
        {
            Console.WriteLine("Hatalı tarih formatı! Lütfen gg.aa.yyyy şeklinde girin.");
            return;
        }

        int lateDays = (returnDate - loan.DueDate).Days;

        int lateFee = lateDays > 0 ? lateDays * 5 : 0;
        if (lateDays < 0) lateDays = 0;

        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine("\n--- KÜTÜPHANE ÖDÜNÇ FİŞİ ---");
        receipt.AppendLine($"Üye: {loan.Member}");
        receipt.AppendLine($"Kitap: {loan.Title} ({bookCode})");
        receipt.AppendLine($"Alış Tarihi: {loan.LoanDate:dd.MM.yyyy}");
        receipt.AppendLine($"Son Teslim Tarihi: {loan.DueDate:dd.MM.yyyy}");
        receipt.AppendLine($"İade Tarihi: {returnDate:dd.MM.yyyy}");
        receipt.AppendLine($"Gecikme: {lateDays} gün");
        receipt.AppendLine($"Gecikme Cezası: {lateFee} TL");
        receipt.AppendLine("----------------------------");

        Console.WriteLine(receipt.ToString());
    }
}