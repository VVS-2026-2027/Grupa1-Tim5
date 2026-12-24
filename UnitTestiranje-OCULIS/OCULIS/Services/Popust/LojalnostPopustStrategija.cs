using OCULIS.Models;

namespace OCULIS.Services.Popust
{
    public class LojalnostPopustStrategija : IPopustStrategija
    {
        public string Naziv => "Lojalnost korisnika";

        public double IzracunajPopustPostotakOriginal(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            if (korisnik.BrojNarudzbi >= 10 || korisnik.LojalnostBodovi >= 500)
                return 15;
            if (korisnik.BrojNarudzbi >= 5 || korisnik.LojalnostBodovi >= 200)
                return 10;
            if (korisnik.BrojNarudzbi >= 2)
                return 5;
            return 0;
        }        

        // Prosirena metoda koju i dalje poziva IPopustStrategija.
        public double IzracunajPopustPostotak(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            var nivoi = new List<int>();

            if (korisnik.BrojNarudzbi >= 2)
                nivoi.Add(1);
            if (korisnik.BrojNarudzbi >= 5)
                nivoi.Add(2);
            if (korisnik.BrojNarudzbi >= 10)
                nivoi.Add(3);
            if (korisnik.LojalnostBodovi >= 200)
                nivoi.Add(2);
            if (korisnik.LojalnostBodovi >= 500)
                nivoi.Add(3);

            int najvisi = 0;
            foreach (int nivo in nivoi)
            {
                najvisi = Math.Max(najvisi, nivo);
            }

            return najvisi * 5d;
        }

    }
}
