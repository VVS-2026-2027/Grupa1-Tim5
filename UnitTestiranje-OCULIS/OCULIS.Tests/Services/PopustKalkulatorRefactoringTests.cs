using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OCULIS.Data;
using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests.Services;

// Regresijski testovi za refaktorisanu metodu.
// Testni slucajevi preuzeti su iz baseline white-box testiranja.
// Cilj je provjeriti ocuvanje funkcionalnosti nakon svake
// primijenjene tehnike refactoringa.

[TestClass]
public class PopustKalkulatorRefactoringTests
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

    // TC01 - Provjera validacije identifikatora korisnika.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC01_NeispravanKorisnikId_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<ArgumentException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    "", KorpaId));

        Assert.AreEqual("korisnikId", izuzetak.ParamName);
    }

    // TC02 - Provjera validacije identifikatora korpe.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC02_NeispravanKorpaId_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<ArgumentOutOfRangeException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, 0));

        Assert.AreEqual("korpaId", izuzetak.ParamName);
    }

    // TC03 - Korisnik ne postoji u bazi.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC03_KorisnikNePostoji_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Korisnik nije pronađen.",
            izuzetak.Message);
    }

    // TC04 - Prazna korpa bez strategija.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC04_PraznaKorpaBezStrategija_VracaNulu()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(0.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC05 - Jedna strategija koja vraca 0% popusta.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC05_JednaStrategijaBezPopusta_VracaNulu()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju("Test popust", 0);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC06 - Evidentiranje pozitivnog postotka popusta.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC06_JednaPozitivnaStrategija_EvidentiraPopust()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        var strategija = KreirajStrategiju("Test popust", 15);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(15.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(1, rezultat.PrimijenjeniPopusti.Count);

        Assert.AreEqual(
            "Test popust: 15%",
            rezultat.PrimijenjeniPopusti[0]);
    }

    // TC07 - Kolicina ispod minimalne dozvoljene vrijednosti.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC07_KolicinaIspodMinimuma_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 0, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Količina proizvoda mora biti između 1 i 100.",
            izuzetak.Message);
    }

    // TC08 - Kolicina iznad maksimalne dozvoljene vrijednosti.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC08_KolicinaIznadMaksimuma_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 101, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Količina proizvoda mora biti između 1 i 100.",
            izuzetak.Message);
    }

    // TC09 - Minimalna dozvoljena kolicina.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC09_MinimalnaKolicina_IspravanRezultat()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(20.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(20.0, rezultat.UkupnaCijena);
    }

    // TC10 - Maksimalna dozvoljena kolicina.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC10_MaksimalnaKolicina_IspravanRezultat()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 100, 20);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(2000.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(2000.0, rezultat.UkupnaCijena);
    }

    // TC11 - Negativna cijena proizvoda.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC11_NegativnaCijena_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, -1);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Cijena proizvoda nije ispravna.",
            izuzetak.Message);
    }

    // TC12 - Cijena proizvoda je NaN.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC12_CijenaNaN_BacaIzuzetak()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, double.NaN);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var izuzetak =
            await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Cijena proizvoda nije ispravna.",
            izuzetak.Message);
    }

    // TC13 - Cijena proizvoda je pozitivna beskonacnost.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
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
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Cijena proizvoda nije ispravna.",
            izuzetak.Message);
    }

    // TC14 - Cijena proizvoda je 0.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC14_NultaCijena_IspravanRezultat()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 1, 0);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(0.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(0.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC15 - Strategija vraca NaN.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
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
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC16 - Strategija vraca pozitivnu beskonacnost.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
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
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC17 - Strategija vraca negativan postotak.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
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
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC18 - Strategija vraca postotak iznad 100%.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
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
                () => servis.IzracunajPopustAsyncRefactored(
                    KorisnikId, KorpaId));

        Assert.AreEqual(
            "Strategija je vratila neispravan postotak popusta.",
            izuzetak.Message);
    }

    // TC19 - Maksimalni dozvoljeni postotak popusta.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC19_Postotak100_UkupnaCijenaJeNula()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 2, 50);

        var strategija = KreirajStrategiju(
            "Test popust", 100);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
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

    // TC20 - Racunanje osnovne cijene za vise stavki.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC20_ViseStavki_IspravnaOsnovnaCijena()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);

        await DodajStavkuAsync(db, 2, 20, 1);
        await DodajStavkuAsync(db, 3, 15, 2);

        var servis = new PopustKalkulatorService(
            db, Array.Empty<IPopustStrategija>());

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
            KorisnikId, KorpaId);

        Assert.AreEqual(85.0, rezultat.OsnovnaCijena);
        Assert.AreEqual(0.0, rezultat.PopustPostotak);
        Assert.AreEqual(0.0, rezultat.PopustIznos);
        Assert.AreEqual(85.0, rezultat.UkupnaCijena);
        Assert.AreEqual(0, rezultat.PrimijenjeniPopusti.Count);
    }

    // TC21 - Izbor najveceg popusta i evidencija strategija.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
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

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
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

    // TC22 - Racunanje i zaokruzivanje na dvije decimale.
    [TestMethod]
    [TestCategory("Clan3Refactoring")]
    public async Task TC22_DecimalnaCijena_IspravnoZaokruzivanje()
    {
        using var db = TestContextFactory.Create();

        await DodajKorisnikaAsync(db);
        await DodajStavkuAsync(db, 3, 19.99);

        var strategija = KreirajStrategiju("Popust", 15);

        var servis = new PopustKalkulatorService(
            db, new[] { strategija });

        var rezultat = await servis.IzracunajPopustAsyncRefactored(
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