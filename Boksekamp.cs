//Step 2: Bokser, HP og handling
using System.Diagnostics;

class Boksekamp
{

    static string bokser1navn = "";
    static string bokser2navn ="";
    static int bokser1_hitpoint = 100;
    static int bokser2_hitpoint = 100;
    static int rundt = 1;
    static bool bokser1_tur = false;
    static bool bokser2_tur = false;
    static bool kamp = true;

    static int traekketidsekunder = 0;
    
        
    static void Main()
    {
    
        int bokser1_hitpoint = 100;
        int bokser2_hitpoint = 100;
        Console.WriteLine("=== Bokser ===");
        Console.WriteLine("Angiv navn på bokser 1:");
        bokser1navn = Console.ReadLine();

        Console.WriteLine("==========================");
        Console.WriteLine("Angiv navn på bokser 2");
        bokser2navn = Console.ReadLine();

        Console.WriteLine("==========================");
        Console.WriteLine($"HER KOMMER {bokser1navn} - HP/{bokser1_hitpoint}");

        Console.WriteLine("==========================");
        Console.WriteLine($"HER KOMMER {bokser2navn} - HP/{bokser2_hitpoint}");
        Console.WriteLine("==========================");
        Console.WriteLine("==========================");

        Tur();
    }

    static void Handling()
    {
        string handling = Console.ReadLine();

        if(handling == "1")
            {
                Console.WriteLine("Du angriber");

                if(bokser1_tur == true)
                {
                    bokser2_hitpoint -= 20;
                }
                else
                {
                    bokser1_hitpoint -= 20;
                }
            }
        else if(handling == "2")
            {
                Console.WriteLine("Du blokere");
            }
        else
            {
                Console.WriteLine("Ugyldigt Valgmulighed");
                Handling();
            }     
        return;
    }

    static void Tur()
    {
        
        while (kamp){
        Console.WriteLine("\U0001F514 Kæmp \U0001F514");
        Console.WriteLine($"Spiller 1 HP:{bokser1_hitpoint}");
        Console.WriteLine($"Spiller 2 HP:{bokser2_hitpoint}");
        Console.WriteLine($"Runde: {rundt}");
        Console.WriteLine("==========================");
        if(bokser1_tur == true)
            {
                Console.WriteLine($"Det {bokser1navn}'s tur");
            }
        else if(bokser2_tur == true)
            {
                Console.WriteLine($"Det {bokser2navn}'s tur");
            }
        
        Console.WriteLine("1. Angrib");
        Console.WriteLine("2. Blokere");
        Handling(); 

        if(bokser1_hitpoint <= 0)
            {
                Console.WriteLine($"Spiller 2 vinder kampen");  
                kamp = false;  
            }
        else if(bokser2_hitpoint <= 0)
            {
                Console.WriteLine($"Spiller 1 vinder kampen");
                kamp = false;
            }
        
        if(bokser1_tur == true)
            {
                bokser1_tur = false;
                bokser2_tur = true;
            }
        else
            {
                bokser1_tur = true;
                bokser2_tur = false;
            }

        

        traekketidsekunder = 1;

        System.Threading.Thread.Sleep(
        traekketidsekunder * 1000);

        rundt++;

        Console.WriteLine("====================");
        Console.WriteLine("    Næste rundte    ");
        Console.WriteLine("====================");
        }
    
    
    }
}
