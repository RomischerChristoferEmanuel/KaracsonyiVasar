using KaracsonyiVasar;
List<Arus> adatok=new List<Arus>();
Console.WriteLine("Rögzített karácsonyi árusok:");
foreach(string sor in File.ReadAllLines("arusok.txt").Skip(1))
{
    adatok.Add(new Arus(sor));
}
foreach(Arus akt in adatok)
{
    Console.WriteLine(akt);
}
Console.WriteLine("\nÖsszesített statisztika:");
int telj = adatok.Sum(x => x.FizetendoOsszeg());
Console.WriteLine($"Karácsonyi vásár teljes bevétele: {telj} Ft");
int min = adatok.Min(x => x.BereltNapok);
int max = adatok.Max(x => x.BereltNapok);
Console.WriteLine($"Legrövidebb bérlés: {min} nap, leghosszabb bérlés: {max} nap");
Console.WriteLine($"Átlagos standméret: {adatok.Average(x=>x.MeretNM):F1} nm");
Arus leg = adatok.MaxBy(x => x.FizetendoOsszeg());
Console.WriteLine($"Legtöbbet fizető stand: {leg.StandNev} ({leg.FizetendoOsszeg()} Ft)");
int szamol = adatok.Count(x => x.Diszkivilagitas == true);
Console.WriteLine($"Díszkivilágítást kérő árusok száma: {szamol} db");
Console.WriteLine("\nGASZTRO kategóriájú árusok:");
var gasz = adatok.Where(x => x.Kategoria == "GASZTRO");
foreach(Arus akt in gasz)
{
    Console.WriteLine($"{akt.StandNev} ({akt.BereltNapok})");
}
Console.WriteLine("\nEldöntés:");
Console.WriteLine($"Volt 750 000 Ft feletti bérleti díj: {(adatok.Sum(x=>x.FizetendoOsszeg())>75000 ? "Igen" : "Nem") }");
int c = 1;
var top = adatok.OrderByDescending(x => x.BereltNapok).Take(3);
Console.WriteLine("\nTop 3 leghosszabb ideig bérlő stand:");
foreach(Arus akt in top)
{
    Console.WriteLine($"{c}. {akt.StandNev} - {akt.BereltNapok} nap");
    c++;
}