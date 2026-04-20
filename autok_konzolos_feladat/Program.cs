using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace autok_konzolos_feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Auto> autok = Auto.Beolvas("autok.csv");

            //5.feladat
            Console.WriteLine($"5. feladat: {autok.Count} autó található a listában");

            //6.feladat
            double atlag = autok.Average(a => a.EladottDarabszam);
            string kiiras = $"{atlag:F1}".Replace(',', '.');
            Console.WriteLine($"6. feladat: Az autók esetében az átlagosan eladott darabszám {kiiras}");

            //7.feladat
            Console.WriteLine("7. feladat: Az elmúlt 5 évben gyártott autók:");
            foreach (Auto auto in autok.Where(auto => auto.GyartasiEv >= 2019))
            {
                Console.WriteLine($"    - {auto.Marka} {auto.Modell}: {auto.GyartasiEv}");
            }

            //8.feladat
            Console.WriteLine("8. feladat: Legsikeresebb márkák listája az eladott darabszám alapján:");
            var markaEladasok = autok
                .GroupBy(auto => auto.Marka)
                .Select(g => new { Marka = g.Key, OsszEladas = g.Sum(a => a.EladottDarabszam) })
                .OrderByDescending(x => x.OsszEladas);

            foreach (var item in markaEladasok)
            {
                Console.WriteLine($"    - {item.Marka}: {item.OsszEladas} darab");
            }
        }
    }
}
