using System.IO;
namespace LolCLI_V2
{
    public class Program
    {
        public static List<Hos> hosok = new List<Hos>();
        static void Main(string[] args)
        {
            Beolvas();
            Kiir();
            Beker();
            Feladat5();
        }

        private static void Feladat5()
        {
            int maxi = 0;
            for (int i = 0; i < hosok.Count; i++)
            {
                if (hosok[i].HpErtek(15) > hosok[maxi].HpErtek(15))
                {
                    maxi = i;
                }
            }

            Console.WriteLine($"5.Feladat: 15. szinten a legnagyobb HP-vel rendelkező hős {hosok[maxi].Name}; HP={hosok[maxi].HpErtek(15)}");
        }

        private static void Beker()
        {
            bool vane = false;
            do
            {
                Console.Write("3. Feladat: Kérem adja meg a hős nevét: ");
                string bekhos = Console.ReadLine();

                vane = hosok.Any(h => h.Name == bekhos);
                if (vane)
                {
                    Hos keresett = hosok.FirstOrDefault(h => h.Name == bekhos);
                    Console.WriteLine($"{keresett.Name} adatai: HP: {keresett.HP} Kategória: {keresett.Category}");
                }

            }
            while (!vane);

        }

        private static void Kiir()
        {
            int darab = hosok.Count;
            Console.WriteLine($"2. Feladat: Az állományban {darab} hős található");
        }

        public static void Beolvas()
        {
            string[] sorok = File.ReadAllLines("champions2017_V2.txt");

            for (int i = 1; i < sorok.Length; i++)
            {
                Hos hos = new Hos(sorok[i]);
                hosok.Add(hos);
            }
        }
    }
}
