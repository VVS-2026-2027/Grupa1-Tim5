using Microsoft.VisualStudio.TestTools.UnitTesting;
using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests.Services;

[TestClass]
public class KolicinaPopustWhiteBoxTests
{
    private static StavkaKorpe[] Stavke(params int[] kolicine) =>
        kolicine.Select((k, i) => new StavkaKorpe { IdProizvod = i + 1, Kolicina = k }).ToArray();

    // White-box: Statement, Branch, Path. Ulaz stavke je null.
    [TestMethod]
    public void IzracunajPopustPostotak_StavkeNull_Vraca0()
    {
        IEnumerable<StavkaKorpe> stavke = null!;
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Loop, Branch, Path. Petlja ima nula prolaza.
    [TestMethod]
    public void IzracunajPopustPostotak_PraznaLista_Vraca0()
    {
        var stavke = Stavke();
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Condition, MCDC, Loop. Prvi dio uslova je false.
    [TestMethod]
    public void IzracunajPopustPostotak_NullStavka_Vraca0()
    {
        var stavke = new StavkaKorpe[] { null! };
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Condition, MCDC, Loop. Drugi dio uslova je false.
    [TestMethod]
    public void IzracunajPopustPostotak_NultaKolicina_Vraca0()
    {
        var stavke = Stavke(0);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Branch, Data flow. Negativna stavka se preskače.
    [TestMethod]
    public void IzracunajPopustPostotak_NegativnaKolicina_Vraca0()
    {
        var stavke = Stavke(-1);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Loop, Path. Jedan prolaz petlje.
    [TestMethod]
    public void IzracunajPopustPostotak_JedanKomad_Vraca0()
    {
        var stavke = Stavke(1);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Loop, Path. Dva prolaza bez popusta.
    [TestMethod]
    public void IzracunajPopustPostotak_DvaKomada_Vraca0()
    {
        var stavke = Stavke(1, 1);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Branch, Data flow. Granica ispod 3.
    [TestMethod]
    public void IzracunajPopustPostotak_IspodPragaTri_Vraca0()
    {
        var stavke = Stavke(2);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(0d, rezultat);
    }

    // White-box: Branch, Path. Osnovni popust 7%.
    [TestMethod]
    public void IzracunajPopustPostotak_PragTri_Vraca7()
    {
        var stavke = Stavke(3);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(7d, rezultat);
    }

    // White-box: Branch, Condition. Granica ispod 5.
    [TestMethod]
    public void IzracunajPopustPostotak_IspodPragaPet_Vraca7()
    {
        var stavke = Stavke(4);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(7d, rezultat);
    }

    // White-box: Condition, MCDC. Korisnik je null.
    [TestMethod]
    public void IzracunajPopustPostotak_PragPetBezKorisnika_Vraca12()
    {
        var stavke = Stavke(5);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            null!, stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(12d, rezultat);
    }

    // White-box: Condition, MCDC. Korisnik i količina uključuju dodatak.
    [TestMethod]
    public void IzracunajPopustPostotak_PragPetSKorisnikom_Vraca14()
    {
        var stavke = Stavke(5);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(14d, rezultat);
    }

    // White-box: Branch, Data flow. Granica ispod 10.
    [TestMethod]
    public void IzracunajPopustPostotak_IspodPragaDeset_Vraca14()
    {
        var stavke = Stavke(9);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(14d, rezultat);
    }

    // White-box: Branch, Path. Osnovni popust 18% i dodatak 2%.
    [TestMethod]
    public void IzracunajPopustPostotak_PragDeset_Vraca20()
    {
        var stavke = Stavke(10);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(20d, rezultat);
    }

    // White-box: Loop, Branch, Data flow. Tri važeće stavke dodaju 3%.
    [TestMethod]
    public void IzracunajPopustPostotak_TriStavkeBezKorisnika_Vraca10()
    {
        var stavke = Stavke(1, 1, 1);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            null!, stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(10d, rezultat);
    }

    // White-box: Condition, MCDC, Loop. Dodaci za tri stavke i korisnika.
    [TestMethod]
    public void IzracunajPopustPostotak_TriStavkeSKorisnikom_Vraca17()
    {
        var stavke = Stavke(2, 2, 1);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(17d, rezultat);
    }

    // White-box: Branch, Data flow, Path. Najveći dostižni popust.
    [TestMethod]
    public void IzracunajPopustPostotak_NajveciDostizanPopust_Vraca23()
    {
        var stavke = Stavke(4, 3, 3);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(23d, rezultat);
    }

    // White-box: Loop, Data flow, Path. Preskakanje i sabiranje važećih stavki.
    [TestMethod]
    public void IzracunajPopustPostotak_MjesoviteStavke_Vraca14()
    {
        StavkaKorpe[] stavke = [null!, ..Stavke(0, 2, 3)];
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(14d, rezultat);
    }

    // White-box: Condition, MCDC. Korisnik postoji, količina je ispod 5.
    [TestMethod]
    public void IzracunajPopustPostotak_IspodPragaPetSKorisnikom_Vraca7()
    {
        var stavke = Stavke(4);
        var rezultat = new KolicinaPopustStrategija().IzracunajPopustPostotak(
            new Korisnik(), stavke!, Array.Empty<Akcija>());

        Assert.AreEqual(7d, rezultat);
    }

}


