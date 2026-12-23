using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OCULIS.Data;
using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests.Services;
// Regresijski testovi za 	Code Tuning 2 - Lazy Evaluation + Loop Optimization.
// Testni slucajevi preuzeti su iz baseline white-box testiranja
// radi provjere ocuvanja funkcionalnosti optimizovane metode.
// CFG putanje u komentarima odnose se na baseline metodu.
[TestClass]
public class 	PopustKalkulatorTuning2Tests
{
    private const string KorisnikId = "kupac";
    private const int KorpaId = 1;

    // Pomocna metoda za kreiranje korisnika.
    private static async Task<Korisnik> DodajKorisnikaAsync(
        ApplicationDbContext db)
    {
        var korisnik = new Korisnik
        {
            Id = KorisnikId,
            Ime = "Test",
            Prezime = "Korisnik"
        };

        db.Users.Add(korisnik);
        await db.SaveChangesAsync();

        return korisnik;
    }

    // Pomocna metoda za kreiranje kontrolisane strategije.
    private static IPopustStrategija KreirajStrategiju(
        string naziv, double postotak)
    {
        var mock = new Mock<IPopustStrategija>();

        mock.SetupGet(s => s.Naziv)
            .Returns(naziv);

        mock.Setup(s => s.IzracunajPopustPostotak(
                It.IsAny<Korisnik>(),
                It.IsAny<IEnumerable<StavkaKorpe>>(),
                It.IsAny<IEnumerable<Akcija>>()))
            .Returns(postotak);

        return mock.Object;
    }

    // TC01 - Statement Coverage i Branch Coverage:
    // Neispravan identifikator korisnika.
    // Putanja: 1-2-3-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC01_NeispravanKorisnikId_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<ArgumentException>(
                () => servis.	IzracunajPopustAsync2("", KorpaId));

        Assert.AreEqual("korisnikId", izuzetak.ParamName);
    }

    // TC02 - Statement Coverage i Branch Coverage:
    // Ispravan identifikator korisnika, neispravna korpa.
    // Putanja: 1-2-4-5-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC02_NeispravanKorpaId_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(
                () => servis.	IzracunajPopustAsync2(KorisnikId, 0));

        Assert.AreEqual("korpaId", izuzetak.ParamName);
    }

    // TC03 - Statement Coverage i Branch Coverage:
    // Korisnik ne postoji u bazi.
    // Putanja: 1-2-4-6-7-8-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC03_KorisnikNePostoji_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Korisnik nije pronađen.",
            izuzetak.Message);
    }
    // TC04 - Loop Testing, Branch Coverage i Path Testing:
    // Obje foreach petlje imaju 0 iteracija.
    // Putanja: 1-2-4-6-7-9-10-18-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC04_PraznaKorpaBezStrategija_VracaNulu()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(0.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC05 - Loop Testing i Branch Coverage:
    // Druga petlja ima jednu iteraciju.
    // Strategija vraca 0%, pa je uslov postotak > 0 netacan.
    // Putanja: 1-2-4-6-7-9-10-18-19-20-21-22-23-25-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC05_JednaStrategijaBezPopusta_VracaNulu()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju("Test popust", 0);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC06 - Statement Coverage, Branch Coverage i Loop Testing:
    // Druga petlja ima jednu iteraciju.
    // Strategija vraca pozitivan postotak popusta.
    // Putanja: 1-2-4-6-7-9-10-18-19-20-21-22-23-25-26-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC06_JednaPozitivnaStrategija_EvidentiraPopust()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju("Test popust", 15);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(15.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(1, rezultat.PrimijenjeniPopusti.Count);

        Assert.AreEqual(
            "Test popust: 15%",
            rezultat.PrimijenjeniPopusti[0]);
    }
    // Pomocna metoda za dodavanje stavke u testnu korpu.
    private static async Task DodajStavkuAsync(
        ApplicationDbContext db,
        int kolicina,
        double cijena,
        int id = 1)
    {
        var korisnik = await db.Users.FindAsync(KorisnikId);

        var korpa = await db.Set<Korpa>().FindAsync(KorpaId);

        if (korpa == null)
        {
            korpa = new Korpa
            {
                Id = KorpaId,
                Korisnik = korisnik!
            };

            db.Set<Korpa>().Add(korpa);
        }

        var proizvod = new Proizvod
        {
            Id = id,
            Naziv = $"Test proizvod {id}"
        };

        db.Set<Proizvod>().Add(proizvod);

        db.StavkaKorpe.Add(new StavkaKorpe
        {
            Id = id,
            IdKorpa = KorpaId,
            IdProizvod = id,
            Korpa = korpa,
            Proizvod = proizvod,
            Kolicina = kolicina,
            Cijena = cijena
        });

        await db.SaveChangesAsync();
    }
    // TC07 - Statement, Branch, Condition i MC/DC Coverage:
    // Kolicina < 1 je tacno, drugi uslov se ne evaluira.
    // Putanja: 1-2-4-6-7-9-10-11-13-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC07_KolicinaIspodMinimuma_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 0, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Količina proizvoda mora biti između 1 i 100.",
            izuzetak.Message);
    }

    // TC08 - Branch, Condition i MC/DC Coverage:
    // Prvi uslov je netacan, drugi je tacan.
    // Putanja: 1-2-4-6-7-9-10-11-12-13-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC08_KolicinaIznadMaksimuma_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 101, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Količina proizvoda mora biti između 1 i 100.",
            izuzetak.Message);
    }

    // TC09 - Condition, MC/DC, Loop i Data Flow Testing:
    // Minimalna dozvoljena kolicina.
    // Oba uslova validacije kolicine su netacna.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-18-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC09_MinimalnaKolicina_IspravanRezultat()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(20.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(20.0, rezultat.UkupnaCijena);
    }

    // TC10 - Condition Coverage i Data Flow Testing:
    // Maksimalna dozvoljena kolicina.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-18-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC10_MaksimalnaKolicina_IspravanRezultat()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 100, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(2000.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(2000.0, rezultat.UkupnaCijena);
    }
    // TC11 - Statement, Branch, Condition i MC/DC Coverage:
    // Negativna cijena, prvi uslov je tacan.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-16-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC11_NegativnaCijena_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, -1);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Cijena proizvoda nije ispravna.",
            izuzetak.Message);
    }

    // TC12 - Branch, Condition i MC/DC Coverage:
    // Cijena je NaN, prvi uslov je netacan,
    // a drugi uslov je tacan.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-16-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC12_CijenaNaN_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, double.NaN);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Cijena proizvoda nije ispravna.",
            izuzetak.Message);
    }

    // TC13 - Condition Coverage:
    // Cijena je pozitivna beskonacnost.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-16-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC13_BeskonacnaCijena_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(
            db, 1, double.PositiveInfinity);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Cijena proizvoda nije ispravna.",
            izuzetak.Message);
    }

    // TC14 - Condition, MC/DC i Data Flow Testing:
    // Cijena je 0, oba uslova validacije su netacna.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-18-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC14_NultaCijena_IspravanRezultat()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, 0);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(0.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }
    // TC15 - Statement, Branch, Condition i MC/DC Coverage:
    // Strategija vraca NaN, prvi uslov je tacan.
    // Putanja: 1-2-4-6-7-9-10-18-19-20-21-24-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC15_PostotakNaN_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju(
            "Test popust", double.NaN);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC16 - Condition Coverage:
    // Strategija vraca pozitivnu beskonacnost.
    // Putanja: 1-2-4-6-7-9-10-18-19-20-21-24-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC16_BeskonacanPostotak_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju(
            "Test popust", double.PositiveInfinity);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC17 - Branch, Condition i MC/DC Coverage:
    // Prvi uslov je netacan, drugi je tacan.
    // Putanja: 1-2-4-6-7-9-10-18-19-20-21-22-24-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC17_NegativanPostotak_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju(
            "Test popust", -1);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC18 - Branch, Condition i MC/DC Coverage:
    // Prva dva uslova su netacna, treci je tacan.
    // Putanja: 1-2-4-6-7-9-10-18-19-20-21-22-23-24-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC18_PostotakIznad100_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju(
            "Test popust", 101);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.	IzracunajPopustAsync2(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC19 - Condition, MC/DC i Data Flow Testing:
    // Maksimalni dozvoljeni postotak popusta je 100%.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-18-19-20-21-22-23-25-26-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC19_Postotak100_UkupnaCijenaJeNula()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 2, 50);

        var strategija = KreirajStrategiju(
            "Test popust", 100);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(100.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(100.0, rezultat.PopustPostotak);
        Assert.AreEqual(100.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(1, rezultat.PrimijenjeniPopusti.Count);

        Assert.AreEqual(
            "Test popust: 100%",
            rezultat.PrimijenjeniPopusti[0]);
    }
    // TC20 - Loop Testing i Data Flow Testing:
    // Prva petlja ima dvije iteracije, druga nema iteracija.
    // Provjera akumulacije osnovne cijene.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-
    // 11-12-14-15-17-10-18-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC20_ViseStavki_IspravnaOsnovnaCijena()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        await DodajStavkuAsync(db, 2, 20, 1);
        await DodajStavkuAsync(db, 3, 15, 2);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(85.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(85.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC21 - Loop Testing, Branch i Data Flow Testing:
    // Druga petlja ima cetiri iteracije.
    // Provjera izbora najveceg popusta i evidencije popusta.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-18-19-
    // 20-21-22-23-25-26-19-20-21-22-23-25-26-19-
    // 20-21-22-23-25-26-19-20-21-22-23-25-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC21_ViseStrategija_BiraNajveciPopust()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 2, 50);

        var strategije = new[]
        {
            KreirajStrategiju("Prva", 10),
            KreirajStrategiju("Druga", 25),
            KreirajStrategiju("Treca", 15),
            KreirajStrategiju("Cetvrta", 0)
        };

        var servis = new PopustKalkulatorService(
            db, strategije);

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(100.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(25.0, rezultat.PopustPostotak);
        Assert.AreEqual(25.0, rezultat.PopustIznos);
        Assert.AreEqual(75.0, rezultat.UkupnaCijena);

        CollectionAssert.AreEqual(
            new[]
            {
                "Prva: 10%",
                "Druga: 25%",
                "Treca: 15%"
            },
            rezultat.PrimijenjeniPopusti);
    }

    // TC22 - Data Flow Testing i Path Testing:
    // Provjera racunanja i zaokruzivanja iznosa na dvije decimale.
    // Putanja: 1-2-4-6-7-9-10-11-12-14-15-17-10-18-
    // 19-20-21-22-23-25-26-19-27-28-29.
    [TestMethod]
    [TestCategory("	Clan3Tuning2")]
    public async Task TC22_DecimalnaCijena_IspravnoZaokruzivanje()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 3, 19.99);

        var strategija = KreirajStrategiju("Popust", 15);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.	IzracunajPopustAsync2(
            KorisnikId, KorpaId);

        Assert.AreEqual(
            59.97, rezultat.OsnovnaCijena, 0.000001);

        Assert.AreEqual(15.0, rezultat.PopustPostotak);

        Assert.AreEqual(
            9.0, rezultat.PopustIznos, 0.000001);

        Assert.AreEqual(
            50.97, rezultat.UkupnaCijena, 0.000001);
    }
}