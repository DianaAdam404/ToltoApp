using ToltoApp;

List<Toltoallomas> allomasok = new List<Toltoallomas>();

foreach (string sor in File.ReadAllLines("toltok.txt").Skip(1))
{
    string[] adat = sor.Split('|');
    string azonosito = adat[0];
    string varos = adat[1];
    string tipus = adat[2];
    int teljesitmenykw = int.Parse(adat[3]);
    int napitoltesdb = int.Parse(adat[4]);
    int arftkwh = int.Parse(adat[5]);
    bool uzemel = bool.Parse(adat[6]);

    allomasok.Add(new Toltoallomas(azonosito, varos, tipus, teljesitmenykw, napitoltesdb, arftkwh, uzemel));
}

Console.WriteLine($"Beolvasott töltőállomások száma: {allomasok.Count} db\n");
// ---------------------------------------------------------------------
Console.WriteLine("1. Szűrés és egyedi értékek:");
int nagyteljesitmenyuDb = allomasok.Count(x => x.Uzemel && x.TeljesitmenyKW >= 150);
Console.WriteLine($"Üzemelő, legalább 150 kW-os töltők: {nagyteljesitmenyuDb} db");

var tipusok = allomasok.Select(x => x.Tipus).Distinct();
Console.WriteLine($"Előforduló töltőtípusok: {string.Join(", ", tipusok)}\n");

// ---------------------------------------------------------------------
Console.WriteLine("2. Top 3 legtöbbet használt töltőállomás:");
var top3 = allomasok.OrderByDescending(x => x.NapiToltesDb).Take(3);
foreach (var t in top3)
{
    Console.WriteLine(t.ToString());
}
Console.WriteLine();

// ---------------------------------------------------------------------
Console.WriteLine("3. Aggregációs statisztikák:");
int osszesToltes = allomasok.Sum(x => x.NapiToltesDb);
double atlagAr = allomasok.Average(x => x.ArFtKWh);
int maxTeljesitmeny = allomasok.Max(x => x.TeljesitmenyKW);
int minTeljesitmeny = allomasok.Min(x => x.TeljesitmenyKW);

Console.WriteLine($"Összes napi töltés a hálózatban: {osszesToltes} db");
Console.WriteLine($"Átlagos töltési ár: {atlagAr:F1} Ft/kWh");
Console.WriteLine($"Legnagyobb teljesítmény: {maxTeljesitmeny} kW");
Console.WriteLine($"Legkisebb teljesítmény: {minTeljesitmeny} kW\n");

// ---------------------------------------------------------------------
Console.WriteLine("4. Elemkeresés és szélsőértékek:");
var legdragabb = allomasok.OrderByDescending(x => x.ArFtKWh).First();
Console.WriteLine($"Legdrágább töltő: {legdragabb.Azonosito} - {legdragabb.Varos} ({legdragabb.ArFtKWh} Ft/kWh)");

var legkevesebbToltes = allomasok.OrderBy(x => x.NapiToltesDb).First();
Console.WriteLine($"Legkevesebb napi töltés: {legkevesebbToltes.Azonosito} - {legkevesebbToltes.Varos} ({legkevesebbToltes.NapiToltesDb} db)");

var ch107 = allomasok.FirstOrDefault(x => x.Azonosito == "CH-107");
if (ch107 != null)
{
    Console.WriteLine($"CH-107 azonosítójú töltő: {ch107.Varos} ({ch107.Tipus}, {ch107.TeljesitmenyKW} kW)");
}

var elsoNemUzemeloHpc = allomasok.FirstOrDefault(x => x.Tipus == "HPC" && !x.Uzemel);
if (elsoNemUzemeloHpc != null)
{
    Console.WriteLine($"Első nem üzemelő HPC töltő: {elsoNemUzemeloHpc.Azonosito} ({elsoNemUzemeloHpc.Varos})\n");
}

// ---------------------------------------------------------------------
Console.WriteLine("5. Logikai vizsgálatok:");
bool van350 = allomasok.Any(x => x.TeljesitmenyKW >= 350);
Console.WriteLine($"Van 350 kW-os töltőállomás: {(van350 ? "Igen" : "Nem")}");

bool mind150Felett = allomasok.All(x => x.ArFtKWh > 150);
Console.WriteLine($"Minden töltő ára 150 Ft/kWh feletti: {(mind150Felett ? "Igen" : "Nem")}");

List<string> varosok = allomasok.Select(x => x.Varos).ToList();
Console.WriteLine($"Szerepel Szolnok a városok között: {(varosok.Contains("Szolnok") ? "Szerepel" : "Nem szerepel")}\n");

// ---------------------------------------------------------------------
Console.WriteLine("6. Városonkénti összesítés:");
var varosCsoportok = allomasok.GroupBy(x => x.Varos);
foreach (var csoport in varosCsoportok)
{
    Console.WriteLine($"- {csoport.Key}: {csoport.Count()} db állomás | Összes napi töltés: {csoport.Sum(x => x.NapiToltesDb)} db");
}
Console.WriteLine();

var fajlSorok = allomasok
    .Where(x => x.Uzemel)
    .OrderBy(x => x.Azonosito)
    .Select(x => $"{x.Azonosito};{x.Varos};{x.Tipus};{x.TeljesitmenyKW};{x.ArFtKWh}");

// ---------------------------------------------------------------------
File.WriteAllLines("uzemelo_toltok.txt", fajlSorok);
Console.WriteLine("Az uzemelo_toltok.txt fájl sikeresen elkészült.");