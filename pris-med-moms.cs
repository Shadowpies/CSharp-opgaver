string produktNavn = "Trådøst tastatur";

decimal prisEksklMoms = 799.00m;
decimal momsStats = 0.25m;

decimal momsBeLoeb = prisEksklMoms * momsStats;
decimal prisInklMoms = prisEksklMoms + momsBeLoeb;

Console.WriteLine("===================================");
Console.WriteLine("           PRISBEREGNER"            );
Console.WriteLine("===================================");
Console.WriteLine($"Produkt: {produktNavn}");
Console.WriteLine($"Pris eksl. moms: {prisEksklMoms:N2} kr.");
Console.WriteLine($"Moms: {momsBeLoeb:N2} kr.");
Console.WriteLine($"Pris inkl. moms: {prisInklMoms:N2} kr.");
Console.WriteLine("===================================");
