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
public class LojalnostWhiteBox1Tests
    : LojalnostWhiteBoxTests
{
    protected override double Pozovi(
        LojalnostPopustStrategija strategija,
        Korisnik korisnik)
    {
        return strategija.IzracunajPopustPostotak1(
            korisnik, [], []);
    }
}