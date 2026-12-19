using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests;

[TestClass]
public class AkcijaPopustWhiteBoxTests
{
    // Statement Coverage, Branch Coverage:
    // Nema akcija. Izvršava se rani return 0.
    [TestMethod]
    public void StatementCoverage_BezAkcija_VracaNulu()
    {
        // Arrange
        var strategija = new AkcijaPopustStrategija();

        // Act
        var rezultat = ProvjeriVerzije(strategija,
            new Korisnik(), [], []);

        // Assert
        Assert.AreEqual(0d, rezultat);
    }

    // Statement Coverage, Branch Coverage:
    // Aktivne, neaktivne, buduće, istekle,
    // globalne i proizvodno specifične akcije.
    [TestMethod]
    public void BranchCoverage_RazliciteAkcije_VracaNajveciRelevantniPopust()
    {
        // Arrange
        var sada = DateTime.Now;
        var strategija = new AkcijaPopustStrategija();

        StavkaKorpe[] stavke =
        [
            new() { IdProizvod = 1 },
            new() { IdProizvod = 2 }
        ];

        Akcija[] akcije =
        [
            KreirajAkciju(sada, false, -1, 1, 50),
            KreirajAkciju(sada, true, 1, 2, 60),
            KreirajAkciju(sada, true, -2, -1, 70),
            KreirajAkciju(sada, true, -1, 1, 10),
            KreirajAkciju(sada, true, -1, 1, 15, 1),
            KreirajAkciju(sada, true, -1, 1, 90, 3)
        ];

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(), stavke, akcije);

        // Assert
        Assert.AreEqual(15d, rezultat);
    }
    // Condition Coverage, MC/DC Coverage:
    // Nezavisni uticaj svakog uslova za aktivnost akcije.
    [TestMethod]
    [DataRow(true, -2, 2, 20d)]  // T T T
    [DataRow(false, -2, 2, 0d)]  // F T T
    [DataRow(true, 1, 2, 0d)]    // T F T
    [DataRow(true, -2, -1, 0d)]  // T T F
    public void MCDCCoverage_UsloviAktivnosti(
        bool aktivna, int pocetak, int kraj, double ocekivani)
    {
        // Arrange
        var strategija = new AkcijaPopustStrategija();
        var akcija = KreirajAkciju(
            DateTime.Now, aktivna, pocetak, kraj, 20);

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(), [], [akcija]);

        // Assert
        Assert.AreEqual(ocekivani, rezultat);
    }

    // Condition Coverage, masking MC/DC Coverage:
    // Provjera uticaja uslova relevantnosti akcije.
    [TestMethod]
    [DataRow(true, 3, 20d)]    // Globalna akcija
    [DataRow(false, 1, 20d)]   // Proizvod u korpi
    [DataRow(false, 3, 0d)]    // Proizvod izvan korpe
    public void MCDCCoverage_UsloviRelevantnosti(
        bool globalna, int idProizvod, double ocekivani)
    {
        // Arrange
        var strategija = new AkcijaPopustStrategija();

        var akcija = KreirajAkciju(
            DateTime.Now, true, -1, 1, 20,
            globalna ? null : idProizvod);

        StavkaKorpe[] stavke =
        [
            new() { IdProizvod = 1 }
        ];

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(), stavke, [akcija]);

        // Assert
        Assert.AreEqual(ocekivani, rezultat);
    }

    // Loop Coverage:
    // Provjera 0, 1, 2 i 5 prolaza kroz petlje.
    // Treća petlja se izvršava samo ako postoje aktivne akcije.
    [TestMethod]
    [DataRow(0, 2, 0d)]
    [DataRow(1, 0, 10d)]
    [DataRow(1, 1, 10d)]
    [DataRow(1, 2, 10d)]
    [DataRow(1, 5, 10d)]
    [DataRow(2, 2, 20d)]
    [DataRow(5, 2, 50d)]
    public void LoopCoverage_BrojIteracija(
        int brojAkcija, int brojStavki, double ocekivani)
    {
        // Arrange
        var sada = DateTime.Now;
        var strategija = new AkcijaPopustStrategija();

        var akcije = Enumerable.Range(1, brojAkcija)
            .Select(i => KreirajAkciju(
                sada, true, -1, 1, i * 10d))
            .ToArray();

        var stavke = Enumerable.Range(1, brojStavki)
            .Select(i => new StavkaKorpe { IdProizvod = i })
            .ToArray();

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(), stavke, akcije);

        // Assert
        Assert.AreEqual(ocekivani, rezultat);
    }

    // Data Flow Coverage:
    // Praćenje toka podataka kroz aktivneAkcije,
    // proizvodIds i relevantne do konačnog rezultata.
    [TestMethod]
    public void DataFlowCoverage_PopunjeneKolekcije_VracaMaksimum()
    {
        // Arrange
        var sada = DateTime.Now;
        var strategija = new AkcijaPopustStrategija();

        StavkaKorpe[] stavke =
        [
            new() { IdProizvod = 1 },
        new() { IdProizvod = 1 },
        new() { IdProizvod = 2 }
        ];

        Akcija[] akcije =
        [
            KreirajAkciju(sada, true, -1, 1, 10),
        KreirajAkciju(sada, true, -1, 1, 25, 1),
        KreirajAkciju(sada, true, -1, 1, 90, 3),
        KreirajAkciju(sada, true, -1, 1, 15, 2)
        ];

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(), stavke, akcije);

        // Assert
        Assert.AreEqual(25d, rezultat);
    }

    // Data Flow Coverage:
    // Lista relevantne ostaje prazna od definicije
    // do korištenja u završnom return iskazu.
    [TestMethod]
    public void DataFlowCoverage_PraznaListaRelevantnih_VracaNulu()
    {
        // Arrange
        var strategija = new AkcijaPopustStrategija();

        var akcija = KreirajAkciju(
            DateTime.Now, true, -1, 1, 30, 9);

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(),
            [new StavkaKorpe { IdProizvod = 1 }],
            [akcija]);

        // Assert
        Assert.AreEqual(0d, rezultat);
    }
    // Path Coverage:
    // Izvodivi putevi iz baznog skupa kontrolnog grafa.
    // P5 i P6 nisu izvodivi zbog zavisnosti uslova i petlji.
    // Vrijednost idProizvod = 0 u testnim podacima
    // označava globalnu akciju.
    [TestMethod]
    [DataRow("P1", false, true, -2, 2, 0, 0, 0d)]
    [DataRow("P2", true, false, -2, 2, 0, 0, 0d)]
    [DataRow("P3", true, true, 1, 2, 0, 0, 0d)]
    [DataRow("P4", true, true, -2, -1, 0, 0, 0d)]
    [DataRow("P7", true, true, -2, 2, 0, 0, 20d)]
    [DataRow("P8", true, true, -2, 2, 0, 1, 20d)]
    [DataRow("P9", true, true, -2, 2, 1, 1, 20d)]
    [DataRow("P10", true, true, -2, 2, 9, 1, 0d)]
    public void PathCoverage_BazniPutevi(
        string put,
        bool imaAkciju,
        bool aktivna,
        int pocetak,
        int kraj,
        int idProizvod,
        int brojStavki,
        double ocekivani)
    {
        // Arrange
        var strategija = new AkcijaPopustStrategija();
        var sada = DateTime.Now;

        Akcija[] akcije = imaAkciju
            ? [KreirajAkciju(
            sada, aktivna, pocetak, kraj, 20,
            idProizvod == 0 ? null : idProizvod)]
            : [];

        StavkaKorpe[] stavke = brojStavki == 0
            ? []
            : [new() { IdProizvod = 1 }];

        // Act
        var rezultat = strategija.IzracunajPopustPostotak(
            new Korisnik(), stavke, akcije);

        // Assert
        Assert.AreEqual(ocekivani, rezultat, $"Put {put}");
    }
    private static double ProvjeriVerzije(
    AkcijaPopustStrategija strategija,
    Korisnik korisnik,
    IEnumerable<StavkaKorpe> stavke,
    IEnumerable<Akcija> akcije)
    {
        var baseline = strategija.IzracunajPopustPostotak(
            korisnik, stavke, akcije);

        var tuning1 = strategija.IzracunajPopustPostotak1(
            korisnik, stavke, akcije);

        Assert.AreEqual(baseline, tuning1,
            "Tuning 1 mora dati isti rezultat kao baseline.");

        var tuning2 = strategija.IzracunajPopustPostotak2(
    korisnik, stavke, akcije);

        Assert.AreEqual(baseline, tuning2,
            "Tuning 2 mora dati isti rezultat kao baseline.");

        var tuning3 = strategija.IzracunajPopustPostotak3(
    korisnik, stavke, akcije);

        Assert.AreEqual(baseline, tuning3,
            "Tuning 3 mora dati isti rezultat kao baseline.");

        var refaktorisana = strategija.IzracunajPopustPostotak4(
    korisnik, stavke, akcije);

        Assert.AreEqual(baseline, refaktorisana,
            "Refaktorisana metoda mora dati isti rezultat kao baseline.");

        return baseline;
    }

    private static Akcija KreirajAkciju(
        DateTime sada,
        bool aktivna,
        int pocetak,
        int kraj,
        double popust,
        int? idProizvod = null)
    {
        return new Akcija
        {
            Aktivna = aktivna,
            DatumPocetka = sada.AddDays(pocetak),
            DatumZavrsetka = sada.AddDays(kraj),
            PopustPostotak = popust,
            IdProizvod = idProizvod
        };
    }
}