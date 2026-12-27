using OCULIS.Models;
using OCULIS.Services.Popust;

namespace OCULIS.Tests;

[TestClass]
public class LojalnostWhiteBoxOriginalTests : LojalnostWhiteBoxTests
{
    protected override double Pozovi(
        LojalnostPopustStrategija strategija,
        Korisnik korisnik)
    {
        return strategija.IzracunajPopustPostotakOriginal(korisnik, [], []);
    }
}

[TestClass]
public class LojalnostWhiteBox1Tests : LojalnostWhiteBoxTests
{
    protected override double Pozovi(
        LojalnostPopustStrategija strategija,
        Korisnik korisnik)
    {
        return strategija.IzracunajPopustPostotak1(
            korisnik, [], []);
    }
}

[TestClass]
public class LojalnostWhiteBox2Tests : LojalnostWhiteBoxTests
{
    protected override double Pozovi(
        LojalnostPopustStrategija strategija,
        Korisnik korisnik)
    {
        return strategija.IzracunajPopustPostotak2(
            korisnik, [], []);
    }
}

[TestClass]
public class LojalnostWhiteBox3Tests : LojalnostWhiteBoxTests
{
    protected override double Pozovi(
        LojalnostPopustStrategija strategija,
        Korisnik korisnik)
    {
        return strategija.IzracunajPopustPostotak3(
            korisnik, [], []);
    }
}

[TestClass]
public class LojalnostWhiteBoxRefaktorTests : LojalnostWhiteBoxTests
{
    protected override double Pozovi(
        LojalnostPopustStrategija strategija,
        Korisnik korisnik)
    {
        return strategija.IzracunajPopustPostotakRefaktor(korisnik, [], []);
    }
}