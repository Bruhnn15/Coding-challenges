//: Bokser, HP og handling
class Boksekamp
{
    //En masse strings til at definer
    static string bokser1navn = "";
    static string bokser2navn = "";
    static int bokser1_hitpoint = 100;
    static int bokser2_hitpoint = 100;
    static int rundt = 1;
    static bool bokser1_tur = true;
    static bool bokser2_tur = false;
    static bool kamp = true;
    static Random random = new Random();
    static int bokserChance = 51;
    static bool knockoutbokser1 = false;
    static bool knockoutbokser2 = false;
    static bool bokser1Block = false;
    static bool bokser2Block = false;
    static int traekketidsekunder = 0;




    //En metode til at styre hvordan attack fungere som jeg gentager
    static void Attack()
    {
        int chance = random.Next(1, 101);
        int damage = random.Next(15, 30);
        int knockout = (int)(bokser1_hitpoint * 0.30);
        int knockout2 = (int)(bokser2_hitpoint * 0.30);
        if (chance <= bokserChance)
        {
            Console.WriteLine("Angrebet ramte!");

            if (bokser1_tur == true)
            {
                if (bokser2Block == true)
                {
                    bokser2_hitpoint -= 8;
                }
                else
                {
                    bokser2_hitpoint -= damage;
                    if (damage >= knockout2)
                    {
                        knockoutbokser2 = true;
                        Console.WriteLine("=====================");
                        Console.WriteLine($"{bokser2navn} ER BLEVET KNOCKOUT!!!!!");
                        Console.WriteLine("=====================");
                    }
                }



            }
            else
            {
                if (bokser1Block == true)
                {
                    bokser1_hitpoint -= 8;
                }
                else
                {
                    bokser1_hitpoint -= damage;
                    if (damage >= knockout)
                    {
                        knockoutbokser1 = true;
                        Console.WriteLine("=====================");
                        Console.WriteLine($"{bokser1navn} ER BLEVET KNOCKOUT!!!!!");
                        Console.WriteLine("=====================");
                    }
                }
            }

            bokser1Block = false;
            bokser2Block = false;
        }
        else
        {
            Console.WriteLine("Du ramte forbi!");
        }
    }

    //Du giver navn og starter kampen 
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

    // Du vælger om du vil angribe eller blokere
    // Og hvis du bloker så mister du mindre HP hvis de rammer
    static void Handling()
    {
        string handling = Console.ReadLine();


        if (handling == "1")
        {
            Console.WriteLine("Du angriber");


            if (bokser1_tur == true)
            {
                Attack();
            }
            else if (bokser2_tur == true)
            {
                Attack();
            }
            else
            {
                Console.WriteLine("Ugyldigt Valgmulighed");
                Handling();
            }
        }
        else if (handling == "2")
        {
            if (bokser1_tur == true)
            {
                bokser1Block = true;
                Console.WriteLine($"{bokser1navn} blokere");
            }
            else
            {
                bokser2Block = true;
                Console.WriteLine($"{bokser2navn} blokere");
            }
        }
        else
        {
            Console.WriteLine("Ugyldigt Valgmulighed");
            Handling();
        }
        return;
    }

    //Du starter kampen og så kører turen indtil en af spillerne har 0 HP
    static void Tur()
    {

        while (kamp)
        {
            Console.WriteLine("\U0001F514 Kæmp \U0001F514");
            Console.WriteLine($"Spiller 1 HP:{bokser1_hitpoint}");
            Console.WriteLine($"Spiller 2 HP:{bokser2_hitpoint}");
            Console.WriteLine($"Runde: {rundt}");
            Console.WriteLine("==========================");

            if (bokser1_tur == true)
            {
                Console.WriteLine($"Det {bokser1navn}'s tur");
            }
            else if (bokser2_tur == true)
            {
                Console.WriteLine($"Det {bokser2navn}'s tur");
            }

            Console.WriteLine("1. Angrib");
            Console.WriteLine("2. Blokere");
            Handling();

            if (bokser1_hitpoint <= 0)
            {
                Console.WriteLine($"Spiller 2 vinder kampen");
                kamp = false;
            }
            else if (bokser2_hitpoint <= 0)
            {
                Console.WriteLine($"Spiller 1 vinder kampen");
                kamp = false;
            }
            //Bestemmer hvis tur det er og lad vær med at ændre det hvis der er en som er knockout
            if (bokser1_tur == true)
            {
                if (knockoutbokser2 == true)
                {
                    bokser1_tur = true;
                    bokser2_tur = false;
                }
                else
                {
                    bokser1_tur = false;
                    bokser2_tur = true;
                }
            }
            else
            {
                if (knockoutbokser1 == true)
                {
                    bokser1_tur = false;
                    bokser2_tur = true;
                }
                else
                {
                    bokser1_tur = true;
                    bokser2_tur = false;
                }
            }
            //Sætter knockout til false så de kan kæmpe igen
            knockoutbokser1 = false;
            knockoutbokser2 = false;

            rundt++;

            Console.WriteLine("====================");
            Console.WriteLine("    Næste rundte    ");
            Console.WriteLine("====================");

            //Sætter en lille pause så det ikke kommer for hurtigt
            traekketidsekunder = 2;

            System.Threading.Thread.Sleep(
            traekketidsekunder * 1000);
        }


    }
}