using System;
using System.Collections.Generic;
using System.Linq;

namespace IMDBListesi_Pratik
{
    class Film
    {
        public string Isim { get; set; }
        public double ImdbPuani { get; set; }

        public override string ToString()
        {
            return $"{Isim} - IMDB: {ImdbPuani}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Film> filmler = new List<Film>();

            while (true)
            {
                Console.Write("Film Adı: ");
                string isim = Console.ReadLine().Trim();

                double puan;
                while (true)
                {
                    Console.Write("IMDB Puanı: ");
                    if (double.TryParse(Console.ReadLine(), out puan))
                        break;
                    Console.WriteLine("Geçerli bir sayı giriniz.");
                }

                filmler.Add(new Film { Isim = isim, ImdbPuani = puan });

                Console.Write("Yeni bir film eklemek ister misiniz? (E/H): ");
                string cevap = Console.ReadLine().Trim().ToLower();
                if (cevap != "e" && cevap != "evet")
                    break;
            }

            Console.WriteLine("\n=== Tüm Filmler ===");
            foreach (var film in filmler)
                Console.WriteLine(film);

            Console.WriteLine("\n=== IMDB Puanı 4 ile 9 Arasında Olanlar ===");
            var puanFiltre = filmler.Where(f => f.ImdbPuani >= 4 && f.ImdbPuani <= 9);
            foreach (var film in puanFiltre)
                Console.WriteLine(film);

            Console.WriteLine("\n=== İsmi 'A' ile Başlayan Filmler ===");
            var aFiltre = filmler.Where(f => f.Isim.StartsWith("A", StringComparison.OrdinalIgnoreCase));
            foreach (var film in aFiltre)
                Console.WriteLine(film);
        }
    }
}
