//Step 1: Bokser, HP og handling
class Step1
{
    static void Main()
    {
    
        int hitpoint = 100;

        Console.WriteLine("=== Bokser ===");
        Console.WriteLine("Angiv navnet på bokser 1:");
        string bokser1 = Console.ReadLine();

        Console.WriteLine("==========================");
        Console.WriteLine($"HER KOMMER {bokser1} - HP/{hitpoint}");

        Console.WriteLine("Hvad skal bokseren gøre?");
        Console.WriteLine("1. Angribe");
        Console.WriteLine("2. Blokere");
    }

    static void Handling()
    {
        string handling = Console.ReadLine();

        if (handling == "1")
        {
            Angrib();
        }
        else if (handling == "2")
        {
            Forsvar();
        }
        else
        {
            Console.WriteLine("Ugyldigt svar");
            Handling();
        }
    }
    
    static void Angrib()
    {
        Console.WriteLine("Du angriber");
    }

    static void Forsvar()
    {
        Console.WriteLine("Du blokerer");
    }
}
