using KaracsonyiVasar;
List<Arus> adatok=new List<Arus>();
foreach(string sor in File.ReadAllLines("arusok.txt").Skip(1))
{
    adatok.Add(new Arus(sor));
}
foreach(Arus akt in adatok)
{
    Console.WriteLine(akt);
}
