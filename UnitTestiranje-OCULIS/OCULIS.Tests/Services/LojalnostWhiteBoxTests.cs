using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests;

[TestClass]
[TestCategory("Projekat2Lojalnost")]
public class LojalnostWhiteBoxTests
{
    protected virtual double Pozovi(LojalnostPopustStrategija strategija, Korisnik korisnik)
        => strategija.IzracunajPopustPostotak(korisnik, [], []);

    private void Provjeri(int narudzbe, int bodovi, double ocekivaniPostotak)
    {
        // Arrange
        var korisnik = new Korisnik { BrojNarudzbi = narudzbe, LojalnostBodovi = bodovi };
        var strategija = new LojalnostPopustStrategija();

        // Act
        double postotak = Pozovi(strategija, korisnik);

        // Assert
        Assert.AreEqual(ocekivaniPostotak, postotak);
    }

    // TC-01 | P01 | Branch i loop. Nijedan prag nije dostignut pa petlja ima nula prolaza.
    [TestMethod]
    public void Lojalnost_IspodPragova_VracaNulu()
    {
        Provjeri(1, 199, 0d);
    }

    // TC-02 | P02 | Condition. U odnosu na TC-01 mijenja se ishod uslova za 200 bodova.
    [TestMethod]
    public void Lojalnost_DvijeStotineBodova_VracaDeset()
    {
        Provjeri(1, 200, 10d);
    }

    // TC-03 | P03 | Data flow. Bodovi daju nivoe 2 i 3. Rezultat određuje veći nivo.
    [TestMethod]
    public void Lojalnost_PetStotinaBodova_VracaPetnaest()
    {
        Provjeri(1, 500, 15d);
    }

    // TC-04 | P04 | Condition i loop. Prvi prag narudžbi uvodi jedan prolaz petlje.
    [TestMethod]
    public void Lojalnost_DvijeNarudzbe_VracaPet()
    {
        Provjeri(2, 199, 5d);
    }

    // TC-05 | P05 | Path. Bodovi nadjačavaju nivo 1 koji daju četiri narudžbe.
    [TestMethod]
    public void Lojalnost_BodoviIzmedjuPragova_VracaDeset()
    {
        Provjeri(4, 499, 10d);
    }

    // TC-06 | P06 | Condition. U odnosu na TC-05 mijenja se samo uslov za 500 bodova.
    [TestMethod]
    public void Lojalnost_BodoviNaGornjojGranici_VracaPetnaest()
    {
        Provjeri(4, 500, 15d);
    }

    // TC-07 | P07 | Condition. U odnosu na TC-04 aktivira se samo prag od pet narudžbi.
    [TestMethod]
    public void Lojalnost_PetNarudzbi_VracaDeset()
    {
        Provjeri(5, 199, 10d);
    }

    // TC-08 | P08 | Data flow. Dva nivoa 2 daju isti popust kao jedan nivo 2.
    [TestMethod]
    public void Lojalnost_JednakiNivoi_VracaDeset()
    {
        Provjeri(9, 200, 10d);
    }

    // TC-09 | P09 | Loop i path. U četvrtom prolazu bodovi podižu maksimum na 3.
    [TestMethod]
    public void Lojalnost_BodoviNadmasujuNarudzbe_VracaPetnaest()
    {
        Provjeri(9, 500, 15d);
    }

    // TC-10 | P10 | Condition. U odnosu na TC-07 aktivira se samo prag od deset narudžbi.
    [TestMethod]
    public void Lojalnost_DesetNarudzbi_VracaPetnaest()
    {
        Provjeri(10, 199, 15d);
    }

    // TC-11 | P11 | Data flow. Posljednji nivo 2 ne smije smanjiti prethodni maksimum 3.
    [TestMethod]
    public void Lojalnost_NiziNivoNaKraju_VracaPetnaest()
    {
        Provjeri(10, 200, 15d);
    }

    // TC-12 | P12 | Statement, branch i loop. Svih pet upisa i pet prolaza, uključujući ponovljeni maksimum.
    [TestMethod]
    public void Lojalnost_SviPragovi_VracaPetnaest()
    {
        Provjeri(10, 500, 15d);
    }

    [TestMethod]
    public void MjerenjePerformansi()
    {
        var s = new LojalnostPopustStrategija();
        var k = new Korisnik
        {
            BrojNarudzbi = 10,
            LojalnostBodovi = 500
        };

        void Mjeri(string naziv, Func<double> metoda)
        {
            for (int i = 0; i < 10000; i++)
                metoda();

            var sw = new System.Diagnostics.Stopwatch();
            long memorija = GC.GetAllocatedBytesForCurrentThread();

            sw.Start();

            for (int i = 0; i < 1000000; i++)
                metoda();

            sw.Stop();

            memorija = GC.GetAllocatedBytesForCurrentThread() - memorija;

            Console.WriteLine($"{naziv}: {sw.Elapsed.TotalMilliseconds} ms, {memorija} B");
        }

        Mjeri("Baseline", () => s.IzracunajPopustPostotak(k, [], []));
        Mjeri("Tuning 1", () => s.IzracunajPopustPostotak1(k, [], []));
        Mjeri("Tuning 2", () => s.IzracunajPopustPostotak2(k, [], []));
        Mjeri("Tuning 3", () => s.IzracunajPopustPostotak3(k, [], []));
    }
}
