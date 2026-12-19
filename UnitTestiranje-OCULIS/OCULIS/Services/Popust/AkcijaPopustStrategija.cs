using OCULIS.Models;

namespace OCULIS.Services.Popust
{
    public class AkcijaPopustStrategija : IPopustStrategija
    {
        public string Naziv => "Akcijski popust";

        public double IzracunajPopustPostotak(
            Korisnik korisnik,
            IEnumerable<StavkaKorpe> stavke,
            IEnumerable<Akcija> akcije)
        {
            var sada = DateTime.Now;
            var aktivneAkcije = new List<Akcija>();

            foreach (var akcija in akcije)
            {
                if (akcija.Aktivna &&
                    akcija.DatumPocetka <= sada &&
                    akcija.DatumZavrsetka >= sada)
                {
                    aktivneAkcije.Add(akcija);
                }
            }

            if (aktivneAkcije.Count == 0)
                return 0;

            var proizvodIds = new HashSet<int>();

            foreach (var stavka in stavke)
            {
                proizvodIds.Add(stavka.IdProizvod);
            }

            var relevantne = new List<double>();

            foreach (var akcija in aktivneAkcije)
            {
                if (akcija.IdProizvod == null ||
                    proizvodIds.Contains(akcija.IdProizvod.Value))
                {
                    relevantne.Add(akcija.PopustPostotak);
                }
            }

            return relevantne.DefaultIfEmpty(0).Max();
        }
        public double IzracunajPopustPostotak1(
    Korisnik korisnik,
    IEnumerable<StavkaKorpe> stavke,
    IEnumerable<Akcija> akcije)
        {
            var sada = DateTime.Now;
            var aktivneAkcije = new List<Akcija>();

            foreach (var akcija in akcije)
            {
                if (akcija.Aktivna &&
                    akcija.DatumPocetka <= sada &&
                    akcija.DatumZavrsetka >= sada)
                {
                    aktivneAkcije.Add(akcija);
                }
            }

            if (aktivneAkcije.Count == 0)
                return 0;

            HashSet<int>? proizvodIds = null;
            var relevantne = new List<double>();

            foreach (var akcija in aktivneAkcije)
            {
                if (akcija.IdProizvod == null)
                {
                    relevantne.Add(akcija.PopustPostotak);
                    continue;
                }

                // Lazy evaluacija: kolekcija se kreira
                // tek kada je potrebna.
                if (proizvodIds == null)
                {
                    proizvodIds = new HashSet<int>();

                    foreach (var stavka in stavke)
                    {
                        proizvodIds.Add(stavka.IdProizvod);
                    }
                }

                if (proizvodIds.Contains(akcija.IdProizvod.Value))
                {
                    relevantne.Add(akcija.PopustPostotak);
                }
            }

            return relevantne.DefaultIfEmpty(0).Max();
        }
        public double IzracunajPopustPostotak2(
    Korisnik korisnik,
    IEnumerable<StavkaKorpe> stavke,
    IEnumerable<Akcija> akcije)
        {
            var sada = DateTime.Now;
            HashSet<int>? proizvodIds = null;
            var relevantne = new List<double>();

            // Jamming: filtriranje i obrada akcija
            // objedinjeni su u jednu petlju.
            foreach (var akcija in akcije)
            {
                if (!(akcija.Aktivna &&
                      akcija.DatumPocetka <= sada &&
                      akcija.DatumZavrsetka >= sada))
                {
                    continue;
                }

                if (akcija.IdProizvod == null)
                {
                    relevantne.Add(akcija.PopustPostotak);
                    continue;
                }

                // Zadržana Lazy evaluacija iz tuninga 1.
                if (proizvodIds == null)
                {
                    proizvodIds = new HashSet<int>();

                    foreach (var stavka in stavke)
                    {
                        proizvodIds.Add(stavka.IdProizvod);
                    }
                }

                if (proizvodIds.Contains(akcija.IdProizvod.Value))
                {
                    relevantne.Add(akcija.PopustPostotak);
                }
            }

            return relevantne.DefaultIfEmpty(0).Max();
        }
        public double IzracunajPopustPostotak3(
    Korisnik korisnik,
    IEnumerable<StavkaKorpe> stavke,
    IEnumerable<Akcija> akcije)
        {
            var sada = DateTime.Now;
            HashSet<int>? proizvodIds = null;
            double? najveciPopust = null;

            // Zadržano spajanje petlji iz tuninga 2.
            foreach (var akcija in akcije)
            {
                if (!(akcija.Aktivna &&
                      akcija.DatumPocetka <= sada &&
                      akcija.DatumZavrsetka >= sada))
                {
                    continue;
                }

                if (akcija.IdProizvod != null)
                {
                    // Zadržana Lazy evaluacija iz tuninga 1.
                    if (proizvodIds == null)
                    {
                        proizvodIds = new HashSet<int>();

                        foreach (var stavka in stavke)
                        {
                            proizvodIds.Add(stavka.IdProizvod);
                        }
                    }

                    if (!proizvodIds.Contains(akcija.IdProizvod.Value))
                    {
                        continue;
                    }
                }

                // Tuning 3: maksimum se određuje tokom
                // iteracije, bez kreiranja dodatne liste.
                var popust = akcija.PopustPostotak;

                if (!najveciPopust.HasValue ||
                    double.IsNaN(najveciPopust.Value) ||
                    popust > najveciPopust.Value)
                {
                    najveciPopust = popust;
                }
            }

            return najveciPopust ?? 0;
        }
        public double IzracunajPopustPostotak4(
    Korisnik korisnik,
    IEnumerable<StavkaKorpe> stavke,
    IEnumerable<Akcija> akcije)
        {
            var vrijemeObracuna = DateTime.Now;
            HashSet<int>? idProizvodaUKorpi = null;
            double? najveciPopust = null;

            foreach (var akcija in akcije)
            {
                if (!JeAktivnaAkcija(akcija, vrijemeObracuna))
                {
                    continue;
                }

                if (akcija.IdProizvod is int idProizvoda)
                {
                    idProizvodaUKorpi ??= KreirajSkupProizvoda(stavke);

                    if (!idProizvodaUKorpi.Contains(idProizvoda))
                    {
                        continue;
                    }
                }

                najveciPopust = OdrediMaksimum(
                    najveciPopust, akcija.PopustPostotak);
            }

            return najveciPopust ?? 0;
        }

        // Refaktoring: izdvajanje složenog logičkog izraza.
        private static bool JeAktivnaAkcija(
            Akcija akcija, DateTime vrijemeObracuna)
        {
            return akcija.Aktivna &&
                   akcija.DatumPocetka <= vrijemeObracuna &&
                   akcija.DatumZavrsetka >= vrijemeObracuna;
        }

        // Refaktoring: izdvajanje metode.
        private static HashSet<int> KreirajSkupProizvoda(
            IEnumerable<StavkaKorpe> stavke)
        {
            var idProizvoda = new HashSet<int>();

            foreach (var stavka in stavke)
            {
                idProizvoda.Add(stavka.IdProizvod);
            }

            return idProizvoda;
        }

        // Refaktoring: izdvajanje metode za određivanje maksimuma.
        private static double OdrediMaksimum(
            double? trenutniMaksimum, double popust)
        {
            if (!trenutniMaksimum.HasValue ||
                double.IsNaN(trenutniMaksimum.Value) ||
                popust > trenutniMaksimum.Value)
            {
                return popust;
            }

            return trenutniMaksimum.Value;
        }
    }
}