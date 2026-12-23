using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OCULIS.Models;
using OCULIS.Models.ViewModels;
using OCULIS.Services.Popust;

namespace OCULIS.Tests.Services
{
    [TestClass]
    [DoNotParallelize]
    public class PopustKalkulatorPerformanceTests
    {
        private const int BrojIteracija = 10000;
        private const int BrojZagrijavanja = 100;
        private const int BrojPonavljanja = 4;

        // Jednostavna strategija za ponovljiva mjerenja.
        private sealed class FiksnaStrategija : IPopustStrategija
        {
            private readonly double _postotak;

            public string Naziv { get; }

            public FiksnaStrategija(double postotak)
            {
                _postotak = postotak;
                Naziv = $"Popust {postotak}";
            }

            public double IzracunajPopustPostotak(
                Korisnik korisnik,
                IEnumerable<StavkaKorpe> stavke,
                IEnumerable<Akcija> akcije)
            {
                return _postotak;
            }
        }

        private static async Task PripremiPodatkeAsync(
            OCULIS.Data.ApplicationDbContext db)
        {
            var korisnik = new Korisnik
            {
                Id = "kupac",
                Ime = "Test",
                Prezime = "Korisnik"
            };

            db.Users.Add(korisnik);

            db.Korpa.Add(new Korpa
            {
                Id = 1,
                Korisnik = korisnik
            });

            for (int i = 1; i <= 100; i++)
            {
                db.Proizvod.Add(new Proizvod
                {
                    Id = i,
                    Naziv = $"Proizvod {i}"
                });

                db.StavkaKorpe.Add(new StavkaKorpe
                {
                    Id = i,
                    IdKorpa = 1,
                    IdProizvod = i,
                    Kolicina = 2,
                    Cijena = 50
                });
            }

            await db.SaveChangesAsync();
        }

        private static List<IPopustStrategija> KreirajStrategije(
            bool saStrategijama)
        {
            var strategije = new List<IPopustStrategija>();

            if (saStrategijama)
            {
                double[] postoci = { 0, 10, 15, 25, 5 };

                foreach (double postotak in postoci)
                {
                    strategije.Add(
                        new FiksnaStrategija(postotak));
                }
            }

            return strategije;
        }

        // Provjera funkcionalne jednakosti svih verzija.
        private static void ProvjeriJednakost(
            PopustRezultatViewModel baseline,
            PopustRezultatViewModel optimizovana)
        {
            Assert.AreEqual(
                baseline.OsnovnaCijena,
                optimizovana.OsnovnaCijena);

            Assert.AreEqual(
                baseline.PopustPostotak,
                optimizovana.PopustPostotak);

            Assert.AreEqual(
                baseline.PopustIznos,
                optimizovana.PopustIznos);

            Assert.AreEqual(
                baseline.UkupnaCijena,
                optimizovana.UkupnaCijena);

            CollectionAssert.AreEqual(
                baseline.PrimijenjeniPopusti,
                optimizovana.PrimijenjeniPopusti);
        }

        // Mjerenje vremena i ukupno alocirane memorije.
        private static async Task<(double Vrijeme, long Memorija)>
            IzmjeriAsync(
                Func<Task<PopustRezultatViewModel>> metoda)
        {
            // Zagrijavanje prije mjerenja.
            for (int i = 0; i < BrojZagrijavanja; i++)
            {
                await metoda();
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            var stopwatch = new Stopwatch();

            long memorijaPrije =
                GC.GetTotalAllocatedBytes(true);

            stopwatch.Start();

            for (int i = 0; i < BrojIteracija; i++)
            {
                await metoda();
            }

            stopwatch.Stop();

            long memorijaPoslije =
                GC.GetTotalAllocatedBytes(true);

            long alociranaMemorija =
                memorijaPoslije - memorijaPrije;

            return (
                stopwatch.Elapsed.TotalMilliseconds,
                alociranaMemorija);
        }

        private static async Task UporediMetodeAsync(
            bool saStrategijama)
        {
            using var dbBaseline = TestContextFactory.Create();
            using var dbTuning1 = TestContextFactory.Create();
            using var dbTuning2 = TestContextFactory.Create();
            using var dbTuning3 = TestContextFactory.Create();

            await PripremiPodatkeAsync(dbBaseline);
            await PripremiPodatkeAsync(dbTuning1);
            await PripremiPodatkeAsync(dbTuning2);
            await PripremiPodatkeAsync(dbTuning3);

            var baselineServis = new PopustKalkulatorService(
                dbBaseline, KreirajStrategije(saStrategijama));

            var tuning1Servis = new PopustKalkulatorService(
                dbTuning1, KreirajStrategije(saStrategijama));

            var tuning2Servis = new PopustKalkulatorService(
                dbTuning2, KreirajStrategije(saStrategijama));

            var tuning3Servis = new PopustKalkulatorService(
                dbTuning3, KreirajStrategije(saStrategijama));

            // Provjera rezultata prije mjerenja performansi.
            var baseline = await baselineServis
                .IzracunajPopustAsync("kupac", 1);

            var tuning1 = await tuning1Servis
                .IzracunajPopustAsync1("kupac", 1);

            var tuning2 = await tuning2Servis
                .IzracunajPopustAsync2("kupac", 1);

            var tuning3 = await tuning3Servis
                .IzracunajPopustAsync3("kupac", 1);

            Assert.AreEqual(
                10000.0, baseline.OsnovnaCijena);

            Assert.AreEqual(
                saStrategijama ? 25.0 : 0.0,
                baseline.PopustPostotak);

            Assert.AreEqual(
                saStrategijama ? 7500.0 : 10000.0,
                baseline.UkupnaCijena);

            ProvjeriJednakost(baseline, tuning1);
            ProvjeriJednakost(baseline, tuning2);
            ProvjeriJednakost(baseline, tuning3);

            string[] nazivi =
            {
                "BASELINE",
                "TUNING 1 - LAZY EVALUATION",
                "TUNING 2 - LOOP OPTIMIZATION",
                "TUNING 3 - REDUCING MEMORY ALLOCATIONS"
            };

            Func<Task<PopustRezultatViewModel>>[] metode =
            {
                () => baselineServis
                    .IzracunajPopustAsync("kupac", 1),

                () => tuning1Servis
                    .IzracunajPopustAsync1("kupac", 1),

                () => tuning2Servis
                    .IzracunajPopustAsync2("kupac", 1),

                () => tuning3Servis
                    .IzracunajPopustAsync3("kupac", 1)
            };

            var vremena = new List<double>[metode.Length];
            var memorije = new List<long>[metode.Length];

            for (int i = 0; i < metode.Length; i++)
            {
                vremena[i] = new List<double>();
                memorije[i] = new List<long>();
            }

            Console.WriteLine("ZAVRSNO POREDJENJE PERFORMANSI");
            Console.WriteLine("Broj stavki: 100");

            Console.WriteLine(
                $"Broj strategija: {(saStrategijama ? 5 : 0)}");

            Console.WriteLine(
                $"Broj iteracija po mjerenju: {BrojIteracija}");

            Console.WriteLine(
                $"Broj iteracija zagrijavanja: {BrojZagrijavanja}");

            Console.WriteLine(
                $"Broj ponavljanja: {BrojPonavljanja}");

            Console.WriteLine(
                "Funkcionalna jednakost svih metoda: potvrdena");

            Console.WriteLine();

            // Rotiranje redoslijeda metoda u svakom krugu.
            for (int krug = 0; krug < BrojPonavljanja; krug++)
            {
                Console.WriteLine($"KRUG {krug + 1}");

                for (int pozicija = 0;
                    pozicija < metode.Length;
                    pozicija++)
                {
                    int indeks =
                        (krug + pozicija) % metode.Length;

                    var mjerenje =
                        await IzmjeriAsync(metode[indeks]);

                    vremena[indeks].Add(mjerenje.Vrijeme);
                    memorije[indeks].Add(mjerenje.Memorija);

                    Console.WriteLine(
                        $"{nazivi[indeks]}: " +
                        $"{mjerenje.Vrijeme:F3} ms, " +
                        $"{mjerenje.Memorija} B");
                }

                Console.WriteLine();
            }

            double baselineVrijeme = vremena[0].Average();
            double baselineMemorija = memorije[0].Average();

            Console.WriteLine(
                "========================================");

            Console.WriteLine("KONACNI PROSJECNI REZULTATI");

            Console.WriteLine(
                "========================================");

            for (int i = 0; i < metode.Length; i++)
            {
                double prosjecnoVrijeme =
                    vremena[i].Average();

                double prosjecnaMemorija =
                    memorije[i].Average();

                double ustedaVremena =
                    (baselineVrijeme - prosjecnoVrijeme)
                    / baselineVrijeme * 100;

                double ustedaMemorije =
                    (baselineMemorija - prosjecnaMemorija)
                    / baselineMemorija * 100;

                Console.WriteLine(nazivi[i]);

                Console.WriteLine(
                    $"Prosjecno ukupno vrijeme: " +
                    $"{prosjecnoVrijeme:F3} ms");

                Console.WriteLine(
                    $"Vrijeme po pozivu: " +
                    $"{prosjecnoVrijeme / BrojIteracija:F6} ms");

                Console.WriteLine(
                    $"Prosjecno ukupno alocirano: " +
                    $"{prosjecnaMemorija:F2} B");

                Console.WriteLine(
                    $"Alocirano po pozivu: " +
                    $"{prosjecnaMemorija / BrojIteracija:F2} B");

                Console.WriteLine(
                    $"Usteda vremena u odnosu na baseline: " +
                    $"{ustedaVremena:F2}%");

                Console.WriteLine(
                    $"Usteda memorije u odnosu na baseline: " +
                    $"{ustedaMemorije:F4}%");

                Console.WriteLine();
            }

            // Dodatno poredjenje trece i druge optimizacije.
            double vrijemeTuning2 = vremena[2].Average();
            double vrijemeTuning3 = vremena[3].Average();

            double memorijaTuning2 = memorije[2].Average();
            double memorijaTuning3 = memorije[3].Average();

            Console.WriteLine("TUNING 3 U ODNOSU NA TUNING 2");

            Console.WriteLine(
                $"Usteda vremena: " +
                $"{(vrijemeTuning2 - vrijemeTuning3) / vrijemeTuning2 * 100:F2}%");

            Console.WriteLine(
                $"Usteda memorije: " +
                $"{(memorijaTuning2 - memorijaTuning3) / memorijaTuning2 * 100:F4}%");

            Console.WriteLine(
                $"Manje alociranih bajtova po pozivu: " +
                $"{(memorijaTuning2 - memorijaTuning3) / BrojIteracija:F2} B");
        }

        [TestMethod]
        [TestCategory("Clan3Performance")]
        public async Task PoredjenjeTuning3_SaStrategijama()
        {
            await UporediMetodeAsync(true);
        }

        [TestMethod]
        [TestCategory("Clan3Performance")]
        public async Task PoredjenjeTuning3_BezStrategija()
        {
            await UporediMetodeAsync(false);
        }
    }
}