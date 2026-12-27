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
        // Code tuning 1 - Eliminacija dijelova izraza
        public double IzracunajPopustPostotak1(
            Korisnik korisnik,
            IEnumerable<StavkaKorpe> stavke,
            IEnumerable<Akcija> akcije)
        {
            int brojNarudzbi = korisnik.BrojNarudzbi;
            int bodovi = korisnik.LojalnostBodovi;

            var nivoi = new List<int>();

            if (brojNarudzbi >= 2)
                nivoi.Add(1);

            if (brojNarudzbi >= 5)
                nivoi.Add(2);

            if (brojNarudzbi >= 10)
                nivoi.Add(3);

            if (bodovi >= 200)
                nivoi.Add(2);

            if (bodovi >= 500)
                nivoi.Add(3);

            int najvisi = 0;

            foreach (int nivo in nivoi)
            {
                najvisi = Math.Max(najvisi, nivo);
            }

            return najvisi * 5d;
        }
        // Code tuning 2 - Prekid provjere u petlji
        public double IzracunajPopustPostotak2(
            Korisnik korisnik,
            IEnumerable<StavkaKorpe> stavke,
            IEnumerable<Akcija> akcije)
        {
            int brojNarudzbi = korisnik.BrojNarudzbi;
            int bodovi = korisnik.LojalnostBodovi;

            var nivoi = new List<int>();

            if (brojNarudzbi >= 2)
                nivoi.Add(1);

            if (brojNarudzbi >= 5)
                nivoi.Add(2);

            if (brojNarudzbi >= 10)
                nivoi.Add(3);

            if (bodovi >= 200)
                nivoi.Add(2);

            if (bodovi >= 500)
                nivoi.Add(3);

            int najvisi = 0;

            foreach (int nivo in nivoi)
            {
                najvisi = Math.Max(najvisi, nivo);

                if (najvisi == 3)
                    break;
            }

            return najvisi * 5d;
        }

        // Code tuning 3 - Lazy evaluacija
        public double IzracunajPopustPostotak3(
            Korisnik korisnik,
            IEnumerable<StavkaKorpe> stavke,
            IEnumerable<Akcija> akcije)
        {
            int brojNarudzbi = korisnik.BrojNarudzbi;
            int bodovi = korisnik.LojalnostBodovi;

            if (brojNarudzbi < 2 && bodovi < 200)
                return 0d;

            var nivoi = new List<int>();

            if (brojNarudzbi >= 2)
                nivoi.Add(1);

            if (brojNarudzbi >= 5)
                nivoi.Add(2);

            if (brojNarudzbi >= 10)
                nivoi.Add(3);

            if (bodovi >= 200)
                nivoi.Add(2);

            if (bodovi >= 500)
                nivoi.Add(3);

            int najvisi = 0;

            foreach (int nivo in nivoi)
            {
                najvisi = Math.Max(najvisi, nivo);

                if (najvisi == 3)
                    break;
            }

            return najvisi * 5d;
        }
    }
}
