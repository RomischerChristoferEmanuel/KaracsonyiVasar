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
