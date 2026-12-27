using System.Diagnostics;
using System.Globalization;
using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.MjerenjeLojalnost;

internal static class Program
{
    private const int Zagrijavanje = 10_000;
    private const int BrojSerija = 10;
    private const int PozivaPoSeriji = 100_000;
    private static readonly StavkaKorpe[] Stavke = [];
    private static readonly Akcija[] Akcije = [];

    private delegate double Poziv(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije);

    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var strategija = new LojalnostPopustStrategija();
        (string Naziv, Poziv Metoda)[] verzije =
[
    ("IzracunajPopustPostotakOriginal", strategija.IzracunajPopustPostotakOriginal),
    ("IzracunajPopustPostotak", strategija.IzracunajPopustPostotak),
    ("IzracunajPopustPostotak1", strategija.IzracunajPopustPostotak1),
    ("IzracunajPopustPostotak2", strategija.IzracunajPopustPostotak2),
    ("IzracunajPopustPostotak3", strategija.IzracunajPopustPostotak3),
];

        if (args.Contains("--provjera"))
        {
            Provjeri(verzije);
            return;
        }

        Console.WriteLine("scenarij,metoda,serija,pozivi,ns_po_pozivu,B_po_pozivu");
        // Pet primjera za svaki mogući ishod. Treća vrijednost je očekivani popust.
        Izmjeri("mjesovito", verzije,
        [
            (0, 0, 0), (1, 0, 0), (0, 1, 0), (0, 199, 0), (1, 199, 0),
            (2, 0, 5), (2, 199, 5), (3, 1, 5), (4, 0, 5), (4, 199, 5),
            (5, 0, 10), (6, 199, 10), (9, 499, 10), (1, 200, 10), (4, 201, 10),
            (10, 0, 15), (11, 200, 15), (9, 500, 15), (2, 501, 15), (10, 500, 15)
        ]);
        Izmjeri("svi_pragovi", verzije, [(10, 500, 15)]);
    }

    private static void Provjeri((string Naziv, Poziv Metoda)[] verzije)
    {
        var narudzbe = Enumerable.Range(0, 16).Append(int.MinValue).Append(int.MaxValue).ToArray();
        var bodovi = Enumerable.Range(0, 601).Append(int.MinValue).Append(int.MaxValue).ToArray();
        var kupac = new Korisnik();
        var original = verzije[0].Metoda;
        Console.WriteLine("metoda,poredjenja,razlike");
        foreach (var (naziv, pozovi) in verzije)
        {
            int broj = 0;
            foreach (int n in narudzbe)
            foreach (int b in bodovi)
            {
                kupac.BrojNarudzbi = n;
                kupac.LojalnostBodovi = b;
                double ocekivano = original(kupac, Stavke, Akcije);
                double stvarno = pozovi(kupac, Stavke, Akcije);
                if (stvarno != ocekivano)
                    throw new InvalidOperationException($"{naziv} za ({n}, {b}) vraća {stvarno}, očekivano {ocekivano}.");
                broj++;
            }
            Console.WriteLine($"{naziv},{broj},0");
        }
    }

    private static void Izmjeri(string scenarij, (string Naziv, Poziv Metoda)[] verzije,
        (int Narudzbe, int Bodovi, double Popust)[] primjeri)
    {
        if (Zagrijavanje % primjeri.Length != 0 || PozivaPoSeriji % Zagrijavanje != 0)
            throw new InvalidOperationException("Svaki primjer mora biti jednako zastupljen.");

        // Svaki poziv čita unaprijed pripremljenog korisnika. Izvan mjerenja provjeri svaki primjer.
        var kupci = new Korisnik[Zagrijavanje];
        double zbirBloka = 0;
        for (int i = 0; i < primjeri.Length; i++)
        {
            var (n, b, ocekivano) = primjeri[i];
            var kupac = new Korisnik { BrojNarudzbi = n, LojalnostBodovi = b };
            foreach (var (naziv, pozovi) in verzije)
                if (pozovi(kupac, Stavke, Akcije) != ocekivano)
                    throw new InvalidOperationException($"{naziv} za ({n}, {b}) treba vratiti {ocekivano}.");

            for (int j = i; j < kupci.Length; j += primjeri.Length)
            {
                kupci[j] = kupac;
                zbirBloka += ocekivano;
            }
        }
        new Random(19737).Shuffle(kupci);

        int brojVerzija = verzije.Length;
        var mjere = new (long Tickovi, long Bajtovi)[BrojSerija, brojVerzija];
        for (int serija = 0; serija <= BrojSerija; serija++)
        {
            // Nulta serija je zagrijavanje. Svaka naredna počinje drugom verzijom.
            int blokovi = serija == 0 ? 1 : PozivaPoSeriji / kupci.Length;
            for (int j = 0; j < brojVerzija; j++)
            {
                int i = (j + serija) % brojVerzija;
                var pozovi = verzije[i].Metoda;
                double zbir = 0;

                long prije = GC.GetAllocatedBytesForCurrentThread();
                long start = Stopwatch.GetTimestamp();
                for (int blok = 0; blok < blokovi; blok++)
                    foreach (var kupac in kupci)
                        zbir += pozovi(kupac, Stavke, Akcije);
                long tickovi = Stopwatch.GetTimestamp() - start;
                long bajtovi = GC.GetAllocatedBytesForCurrentThread() - prije;

                if (zbir != zbirBloka * blokovi)
                    throw new InvalidOperationException($"Pogrešan zbir u seriji {serija} za {verzije[i].Naziv}.");
                if (serija > 0)
                    mjere[serija - 1, i] = (tickovi, bajtovi);
            }
        }

        for (int i = 0; i < brojVerzija; i++)
        {
            long vrijeme = 0, alokacije = 0;
            for (int s = 0; s < BrojSerija; s++)
            {
                var (t, b) = mjere[s, i];
                vrijeme += t;
                alokacije += b;
                Ispisi(verzije[i].Naziv, (s + 1).ToString(), PozivaPoSeriji, t, b);
            }
            Ispisi(verzije[i].Naziv, "ukupno", BrojSerija * PozivaPoSeriji, vrijeme, alokacije);
        }

        void Ispisi(string naziv, string serija, int pozivi, long tickovi, long bajtovi)
        {
            double ns = tickovi * 1_000_000_000d / Stopwatch.Frequency / pozivi;
            Console.WriteLine($"{scenarij},{naziv},{serija},{pozivi},{ns:F3},{(double)bajtovi / pozivi:F2}");
        }
    }
}
