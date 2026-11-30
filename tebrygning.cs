class Tebrygning
{
    static void Main()
    {
        Console.WriteLine("Klar til at lave te? (Y/n)");
        string start = Console.ReadLine().ToLower();

        if (start != "y")
        {
            Console.WriteLine("Du fik ikke lavet te");
            return;
        }

        Console.WriteLine("Tilføj 250 ml vand til elkedlen");

        string kedel = "";
        while (kedel.ToLower() != "y")
        {
            Console.WriteLine("Er elkedlen tændt? (Y/n)");
            kedel = Console.ReadLine().ToLower();

            if (kedel != "y")
            {
                Console.WriteLine("Tænd elkedlen");
            }
        }

        Console.WriteLine("Vælg en kop");

        string valgtStyrke = "";
        string styrke = "";
        while (styrke.ToLower() != "y")
        {
            Console.WriteLine("Hvor stærk skal teen være mild? (Y/n)");
            styrke = Console.ReadLine().ToLower();
            if(styrke.ToLower() == "y")
            {
                valgtStyrke = "mild";
                break;
            }
            Console.WriteLine("Hvor stærk skal teen være mellem? (Y/n)");
            styrke = Console.ReadLine().ToLower();
            if(styrke.ToLower() == "y")
            {
                valgtStyrke = "mellem";
                break;
            }
            Console.WriteLine("Hvor stærk skal teen være stærkt? (Y/n)");
            styrke = Console.ReadLine().ToLower();
            if(styrke.ToLower() == "y")
            {
                valgtStyrke = "stærkt";
                break;
            }
        }

        Console.WriteLine("Vil du tilføje 20 ml mælk? (Y/n)");
        string mælk = Console.ReadLine().ToLower();

        while (mælk != "y" && mælk != "n")
        {
            Console.WriteLine("Svar ja eller nej");
            mælk = Console.ReadLine().ToLower();
        }

        if (mælk == "y")
        {
            Console.WriteLine("Tilføj 20 ml mælk");
        }

        int sukker = 0;
        while (sukker < 3)
        {
            Console.WriteLine("Vil du have sukker? (Y/n)");
            string svar = Console.ReadLine().ToLower();

            if (svar == "n")
            {
                break;
            }
            else if (svar == "y")
            {
                    Console.WriteLine("Hvor mange teskefulde sukker? (1, 2 eller 3)");
                    int antal = int.Parse(Console.ReadLine());
                    if (antal >= 1 && antal <= 3 - sukker)
                    {
                        sukker = sukker + antal;
                    }
                    else
                    {
                        Console.WriteLine("Du kan højst have 3 teskefulde sukker i alt");
                    }
                }
                else
                {
                    Console.WriteLine("Svar (Y/n)");
                }
            }

            Console.WriteLine("Du har valgt " + valgtStyrke + " te med " + sukker + " teskefulde sukker");
            Console.WriteLine("Teen er færdig!");
        }
    }
