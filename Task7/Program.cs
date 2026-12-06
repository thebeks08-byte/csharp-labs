using System;
using System.Text;

struct Aeroflot
{
    public string Destination;   // баратын пункті
    public int FlightNumber;     // рейс нөмірі
    public string PlaneType;     // ұшақ типі
}

class Program
{
    // ӨЗ НӨМІРІҢІЗДІ ЖАЗЫҢЫЗ: тізімдегі нөміріңіз (3, 7, 11 немесе 15)
    const int ListNumber = 3;

    const int Count = 5;

    // Кесте жолының форматы
    const string Row = "| {0,-3} | {1,-22} | {2,-12} | {3,-14} |";

    // Бос емес мәтінді оқу
    static string ReadText(string prompt)
    {
        string s;
        do
        {
            Console.Write(prompt);
            s = (Console.ReadLine() ?? "").Trim();
            if (s.Length == 0)
            {
                Console.WriteLine("Бос болмауы керек, қайта енгізіңіз.");
            }
        } while (s.Length == 0);
        return s;
    }

    // Оң бүтін санды оқу (әріп енгізсе, бағдарлама құламайды)
    static int ReadInt(string prompt)
    {
        int value;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
        {
            Console.Write("Оң бүтін сан енгізіңіз: ");
        }
        return value;
    }

    // Барлық жазбаларды кесте түрінде шығару
    static void PrintTable(Aeroflot[] flights)
    {
        string header = string.Format(Row, "№", "Баратын пункті", "Рейс нөмірі", "Ұшақ типі");
        string line = new string('-', header.Length);

        Console.WriteLine();
        Console.WriteLine(line);
        Console.WriteLine(header);
        Console.WriteLine(line);
        for (int i = 0; i < flights.Length; i++)
        {
            Console.WriteLine(Row, i + 1, flights[i].Destination, flights[i].FlightNumber, flights[i].PlaneType);
        }
        Console.WriteLine(line);
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Aeroflot[] flights = new Aeroflot[Count];

        for (int i = 0; i < flights.Length; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {i + 1}-рейс ---");

            flights[i].Destination = ReadText("Баратын пункті: ");

            if (i == 0)
            {
                // 1-жазба жеке: рейс нөмірі = 100 + тізімдегі нөмір
                flights[i].FlightNumber = 100 + ListNumber;
                Console.WriteLine($"Рейс нөмірі: {flights[i].FlightNumber} (100 + тізімдегі нөміріңіз)");
            }
            else
            {
                flights[i].FlightNumber = ReadInt("Рейс нөмірі: ");
            }

            flights[i].PlaneType = ReadText("Ұшақ типі: ");
        }

        PrintTable(flights);
    }
}