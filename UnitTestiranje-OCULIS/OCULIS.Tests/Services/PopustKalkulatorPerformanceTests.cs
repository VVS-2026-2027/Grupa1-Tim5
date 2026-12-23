using System;
using System.Collections.Generic;
using System.Diagnostics;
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

        private static async Task IzmjeriAsync(
            string naziv,
            Func<Task<PopustRezultatViewModel>> metoda)
        {
            for (int i = 0; i < BrojZagrijavanja; i++)
            {
                await metoda();
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            long memorijaPrije =
                GC.GetTotalAllocatedBytes(true);

            var stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < BrojIteracija; i++)
            {
                await metoda();
            }

            stopwatch.Stop();

            long memorijaPoslije =
                GC.GetTotalAllocatedBytes(true);

            long alociranaMemorija =
                memorijaPoslije - memorijaPrije;

            Console.WriteLine(naziv);

            Console.WriteLine(
                $"Broj iteracija: {BrojIteracija}");

            Console.WriteLine(
                $"Ukupno vrijeme: {stopwatch.Elapsed.TotalMilliseconds:F3} ms");

            Console.WriteLine(
                $"Prosjecno vrijeme: {stopwatch.Elapsed.TotalMilliseconds / BrojIteracija:F6} ms");

            Console.WriteLine(
                $"Ukupno alocirana memorija: {alociranaMemorija} B");

            Console.WriteLine(
                $"Prosjecno alocirana memorija: {(double)alociranaMemorija / BrojIteracija:F2} B");

            Console.WriteLine();
        }

        private static async Task UporediMetodeAsync(bool saStrategijama)
        {
            using var dbBaseline = TestContextFactory.Create();
            using var dbTuning1 = TestContextFactory.Create();
            using var dbTuning2 = TestContextFactory.Create();

            await PripremiPodatkeAsync(dbBaseline);
            await PripremiPodatkeAsync(dbTuning1);
            await PripremiPodatkeAsync(dbTuning2);

            var baselineServis = new PopustKalkulatorService(
                dbBaseline, KreirajStrategije(saStrategijama));

            var tuning1Servis = new PopustKalkulatorService(
                dbTuning1, KreirajStrategije(saStrategijama));

            var tuning2Servis = new PopustKalkulatorService(
                dbTuning2, KreirajStrategije(saStrategijama));

            var baseline = await baselineServis
                .IzracunajPopustAsync("kupac", 1);

            var tuning1 = await tuning1Servis
                .IzracunajPopustAsync1("kupac", 1);

            var tuning2 = await tuning2Servis
                .IzracunajPopustAsync2("kupac", 1);

            Assert.AreEqual(10000.0, baseline.OsnovnaCijena);

            Assert.AreEqual(
                saStrategijama ? 25.0 : 0.0,
                baseline.PopustPostotak);

            Assert.AreEqual(
                saStrategijama ? 7500.0 : 10000.0,
                baseline.UkupnaCijena);

            ProvjeriJednakost(baseline, tuning1);
            ProvjeriJednakost(baseline, tuning2);

            Console.WriteLine("Broj stavki: 100");

            Console.WriteLine(
                $"Broj strategija: {(saStrategijama ? 5 : 0)}");

            Console.WriteLine(
                "Funkcionalna jednakost svih metoda: potvrdena");

            Console.WriteLine();

            await IzmjeriAsync(
                "BASELINE METODA",
                () => baselineServis.IzracunajPopustAsync("kupac", 1));

            await IzmjeriAsync(
                "CODE TUNING 1 - LAZY EVALUATION",
                () => tuning1Servis.IzracunajPopustAsync1("kupac", 1));

            await IzmjeriAsync(
                "CODE TUNING 2 - LAZY EVALUATION + LOOP OPTIMIZATION",
                () => tuning2Servis.IzracunajPopustAsync2("kupac", 1));
        }

        [TestMethod]
        [TestCategory("Clan3Performance")]
        public async Task PoredjenjeTuning2_SaStrategijama()
        {
            await UporediMetodeAsync(true);
        }

        [TestMethod]
        [TestCategory("Clan3Performance")]
        public async Task PoredjenjeTuning2_BezStrategija()
        {
            await UporediMetodeAsync(false);
        }
    }
}