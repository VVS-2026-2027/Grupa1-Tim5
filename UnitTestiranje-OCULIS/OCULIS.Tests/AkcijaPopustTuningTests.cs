using System.Diagnostics;
using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests;

[TestClass]
public class AkcijaPopustTuningTests
{
    [TestMethod]
    public void Tuning_Baseline()
    {
        var strategija = new AkcijaPopustStrategija();

        Izmjeri("Baseline - mjesovite akcije",
            strategija.IzracunajPopustPostotak, false);

        Izmjeri("Baseline - globalne akcije",
            strategija.IzracunajPopustPostotak, true);
    }
    [TestMethod]
    public void Tuning_Verzija1()
    {
        var strategija = new AkcijaPopustStrategija();

        Izmjeri("Tuning 1 - mjesovite akcije",
            strategija.IzracunajPopustPostotak1, false);

        Izmjeri("Tuning 1 - globalne akcije",
            strategija.IzracunajPopustPostotak1, true);
    }
    [TestMethod]
    public void Tuning_Verzija2()
    {
        var strategija = new AkcijaPopustStrategija();

        Izmjeri("Tuning 2 - mjesovite akcije",
            strategija.IzracunajPopustPostotak2, false);

        Izmjeri("Tuning 2 - globalne akcije",
            strategija.IzracunajPopustPostotak2, true);
    }
    [TestMethod]
    public void Tuning_Verzija3()
    {
        var strategija = new AkcijaPopustStrategija();

        Izmjeri("Tuning 3 - mjesovite akcije",
            strategija.IzracunajPopustPostotak3, false);

        Izmjeri("Tuning 3 - globalne akcije",
            strategija.IzracunajPopustPostotak3, true);
    }

    [TestMethod]
    public void Tuning_Refaktoring()
    {
        var strategija = new AkcijaPopustStrategija();

        Izmjeri("Refaktoring - mjesovite akcije",
            strategija.IzracunajPopustPostotak4, false);

        Izmjeri("Refaktoring - globalne akcije",
            strategija.IzracunajPopustPostotak4, true);
    }

    private static void Izmjeri(
        string verzija,
        Func<Korisnik, IEnumerable<StavkaKorpe>,
            IEnumerable<Akcija>, double> metoda,
        bool samoGlobalne)
    {
        const int brojPokretanja = 2000;
        const int brojSerija = 5;

        var korisnik = new Korisnik();
        var sada = DateTime.Now;

        // Priprema ulaznih podataka izvan mjerenja
        var stavke = Enumerable.Range(1, 200)
            .Select(i => new StavkaKorpe
            {
                IdProizvod = i
            }).ToArray();

        var akcije = Enumerable.Range(1, 1000)
            .Select(i => new Akcija
            {
                Aktivna = i % 5 != 0,
                DatumPocetka = sada.AddDays(
                    i % 7 == 0 ? 1 : -2),
                DatumZavrsetka = sada.AddDays(
                    i % 11 == 0 ? -1 : 2),
                PopustPostotak = i % 90,
                IdProizvod = samoGlobalne || i % 4 == 0
                    ? null
                    : i % 400 + 1
            })
            .Append(new Akcija
            {
                Aktivna = true,
                DatumPocetka = sada.AddDays(-2),
                DatumZavrsetka = sada.AddDays(2),
                PopustPostotak = 95
            }).ToArray();

        // Zagrijavanje metode prije mjerenja
        for (int i = 0; i < 100; i++)
        {
            metoda(korisnik, stavke, akcije);
        }

        var vremena = new double[brojSerija];
        var memorija = new double[brojSerija];

        for (int serija = 0; serija < brojSerija; serija++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            double rezultat = 0;

            long memorijaPrije =
                GC.GetAllocatedBytesForCurrentThread();

            long pocetak = Stopwatch.GetTimestamp();

            for (int i = 0; i < brojPokretanja; i++)
            {
                rezultat = metoda(korisnik, stavke, akcije);
            }

            double vrijeme =
                Stopwatch.GetElapsedTime(pocetak)
                    .TotalMilliseconds;

            long memorijaPoslije =
                GC.GetAllocatedBytesForCurrentThread();

            vremena[serija] = vrijeme;

            memorija[serija] =
                (memorijaPoslije - memorijaPrije)
                / (double)brojPokretanja;

            Assert.AreEqual(95d, rezultat);
        }

        Array.Sort(vremena);
        Array.Sort(memorija);

        Console.WriteLine($"\nVerzija: {verzija}");
        Console.WriteLine($"Broj pokretanja po seriji: {brojPokretanja}");
        Console.WriteLine($"Broj serija: {brojSerija}");

        Console.WriteLine(
            $"Medijan vremena: {vremena[2]:F3} ms");

        Console.WriteLine(
            $"Medijan alocirane memorije po pozivu: " +
            $"{memorija[2]:F2} B");
    }
}