using System.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests.Services;

[TestClass]
public class KolicinaPopustTuningMjerenjeTests
{
    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    [TestCategory("TuningMjerenje")]
    public void IzmjeriVerzije()
    {
        var strategija = new KolicinaPopustStrategija();
        var korisnik = new Korisnik();
        var akcije = Array.Empty<Akcija>();
        StavkaKorpe[][] nizovi =
        [
            [],
            [new() { Kolicina = 2 }],
            [new() { Kolicina = 3 }],
            [new() { Kolicina = 5 }],
            [new() { Kolicina = 4 }, new() { Kolicina = 3 }, new() { Kolicina = 3 }],
            [null!, new() { Kolicina = 0 }, new() { Kolicina = -1 }, new() { Kolicina = 5 }]
        ];
        IEnumerable<StavkaKorpe>[] ulazi = nizovi
            .SelectMany(niz => new IEnumerable<StavkaKorpe>[] { niz, niz.ToList() }).ToArray();
        (string Naziv, Func<Korisnik, IEnumerable<StavkaKorpe>, IEnumerable<Akcija>, double> Metoda)[] verzije =
        [
            ("Baseline", strategija.IzracunajPopustPostotakBaseline),
            ("IzracunajPopustPostotak1", strategija.IzracunajPopustPostotak1),
            ("IzracunajPopustPostotak2", strategija.IzracunajPopustPostotak2),
            ("IzracunajPopustPostotak3", strategija.IzracunajPopustPostotak3),
            ("Refaktorisano", strategija.IzracunajPopustPostotakRefaktorisano)
        ];

        foreach (var (naziv, metoda) in verzije)
        {
            Assert.AreEqual(0d, metoda(korisnik, null!, akcije), naziv);
            foreach (var stavke in ulazi)
            {
                Assert.AreEqual(strategija.IzracunajPopustPostotakBaseline(korisnik, stavke, akcije),
                    metoda(korisnik, stavke, akcije), naziv);
                Assert.AreEqual(strategija.IzracunajPopustPostotakBaseline(null!, stavke, akcije),
                    metoda(null!, stavke, akcije), naziv);
            }
        }

        foreach (var stavke in ulazi)
        {
            Assert.AreEqual(strategija.IzracunajPopustPostotakBaseline(korisnik, stavke, akcije),
                strategija.IzracunajPopustPostotak(korisnik, stavke, akcije));
            Assert.AreEqual(strategija.IzracunajPopustPostotakBaseline(null!, stavke, akcije),
                strategija.IzracunajPopustPostotak(null!, stavke, akcije));
        }
        Assert.AreEqual(0d, strategija.IzracunajPopustPostotak(korisnik, null!, akcije));

        const int ponavljanja = 200_000;
        const int krugovi = 5;
        foreach (var (_, metoda) in verzije)
            for (int i = 0; i < 10_000; i++)
                metoda(korisnik, ulazi[i % ulazi.Length], akcije);

        double[,] vremena = new double[verzije.Length, krugovi];
        double[,] memorija = new double[verzije.Length, krugovi];
        for (int krug = 0; krug < krugovi; krug++)
        {
            for (int j = 0; j < verzije.Length; j++)
            {
                int indeks = krug % 2 == 0 ? j : verzije.Length - 1 - j;
                var (naziv, metoda) = verzije[indeks];
                double zbir = 0;
                long prijeMemorije = GC.GetAllocatedBytesForCurrentThread();
                long pocetak = Stopwatch.GetTimestamp();
                for (int k = 0; k < ponavljanja; k++)
                    zbir += metoda(korisnik, ulazi[k % ulazi.Length], akcije);
                long kraj = Stopwatch.GetTimestamp();
                long bajtovi = GC.GetAllocatedBytesForCurrentThread() - prijeMemorije;
                double ns = (kraj - pocetak) * (1_000_000_000d / Stopwatch.Frequency) / ponavljanja;
                vremena[indeks, krug] = ns / 1000;
                memorija[indeks, krug] = (double)bajtovi / ponavljanja;
                TestContext.WriteLine($"{naziv}, krug {krug + 1}, {ponavljanja} poziva, {ns:F2} ns/poziv, {bajtovi} B ukupno, zbir {zbir}");
            }
        }

        for (int i = 0; i < verzije.Length; i++)
        {
            var vrijeme = new double[krugovi];
            var bajtovi = new double[krugovi];
            for (int k = 0; k < krugovi; k++)
            {
                vrijeme[k] = vremena[i, k];
                bajtovi[k] = memorija[i, k];
            }
            Array.Sort(vrijeme);
            Array.Sort(bajtovi);
            TestContext.WriteLine($"MEDIJAN {verzije[i].Naziv}: {vrijeme[krugovi / 2]:F4} us/poziv, {bajtovi[krugovi / 2]:F2} B/poziv");
        }
    }
}
