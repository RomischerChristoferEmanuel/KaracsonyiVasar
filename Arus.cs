using System;
using System.Collections.Generic;
using System.Text;

namespace KaracsonyiVasar
{
    public class Arus
    {
        public string StandNev {  get; set; }
        public string Kategoria { get; set; }
        public int BereltNapok { get; set; }
        public int MeretNM { get; set; }
        public bool Diszkivilagitas { get; set; }


        public Arus(string sor)
        {
            string[] darabol= sor.Split(';');
            StandNev= darabol[0];
            Kategoria= darabol[1];
            BereltNapok=int.Parse(darabol[2]);
            MeretNM= int.Parse(darabol[3]);
            Diszkivilagitas=bool.Parse(darabol[4]);
        }
        public int FizetendoOsszeg()
        {
            int ossz = 0;
            if (Kategoria == "GASZTRO")
            {
                ossz = (2500 * MeretNM)*BereltNapok;
            }
            else
            {
                ossz = (1800 * MeretNM)*BereltNapok;
            }
            if (Diszkivilagitas == true)
            {
                ossz += 3000 * BereltNapok;
            }
            else if (Diszkivilagitas == false)
            {
                ossz += 0;
            }
            double learazas = 0;
            if (BereltNapok >= 20)
            {
                learazas = ossz * 0.90;
            }
            else
            {
                learazas = ossz;
            }
            return (int)learazas;
        }
        public override string ToString()
        {
            string ih = "";
            if (Diszkivilagitas == true)
            {
                ih = "Díszkivilágítással";
            }
            else
            {
                ih = "Kivilágítás nélkül";
            }
            return $"{StandNev} ({Kategoria}): {BereltNapok} nap, {MeretNM} nm [{ih}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }
    }
}
