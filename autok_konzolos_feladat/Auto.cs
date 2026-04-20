using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace autok_konzolos_feladat
{
    internal class Auto
    {
        public int Sorszam { get; }
        public string Marka { get; }
        public string Modell { get; }
        public int GyartasiEv { get; }
        public string Szin { get; }
        public int EladottDarabszam { get; }
        public int AtlagosEladasiAr { get; }

        public Auto(string sor)
        {
            string[] mezok = sor.Split(';');

            Sorszam = int.Parse(mezok[0]);
            Marka = mezok[1];
            Modell = mezok[2];
            GyartasiEv = int.Parse(mezok[3]);
            Szin = mezok[4];
            EladottDarabszam = int.Parse(mezok[5]);
            AtlagosEladasiAr = int.Parse(mezok[6]);
        }

        public static List<Auto> Beolvas(string fajlNev)
        {
            List<Auto> autok = new List<Auto>();

            using (StreamReader sr = new StreamReader(fajlNev, Encoding.UTF8))
            {
                
                sr.ReadLine();

                while (!sr.EndOfStream)
                {
                    string sor = sr.ReadLine();

                    if (!string.IsNullOrWhiteSpace(sor))
                    {
                        autok.Add(new Auto(sor));
                    }
                }
            }

            return autok;
        }
    }
}
