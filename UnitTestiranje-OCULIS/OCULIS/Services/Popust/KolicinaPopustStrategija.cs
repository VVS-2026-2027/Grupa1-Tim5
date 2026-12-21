using OCULIS.Models;

namespace OCULIS.Services.Popust
{
    public class KolicinaPopustStrategija : IPopustStrategija
    {
        public string Naziv => "Količinski popust";

        public double IzracunajPopustPostotak(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            if (stavke == null)
            {
                return 0;
            }

            int ukupnaKolicina = 0;
            int brojRazlicitihProizvoda = 0;

            foreach (var stavka in stavke)
            {
                if (stavka != null && stavka.Kolicina > 0)
                {
                    ukupnaKolicina += stavka.Kolicina;
                    brojRazlicitihProizvoda++;
                }
            }

            if (ukupnaKolicina == 0)
            {
                return 0;
            }

            double popust = 0;

            if (ukupnaKolicina >= 10)
            {
                popust = 18;
            }
            else if (ukupnaKolicina >= 5)
            {
                popust = 12;
            }
            else if (ukupnaKolicina >= 3)
            {
                popust = 7;
            }

            if (brojRazlicitihProizvoda >= 3 && popust > 0)
            {
                popust += 3;
            }

            if (korisnik != null && ukupnaKolicina >= 5)
            {
                popust += 2;
            }

            if (popust > 25)
            {
                popust = 25;
            }

            return popust;
        }

        public double IzracunajPopustPostotak1(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            if (stavke == null)
            {
                return 0;
            }

            int ukupnaKolicina = 0;
            int brojRazlicitihProizvoda = 0;

            foreach (var stavka in stavke)
            {
                if (stavka == null)
                    continue;

                int kolicina = stavka.Kolicina;
                if (kolicina > 0)
                {
                    ukupnaKolicina += kolicina;
                    brojRazlicitihProizvoda++;
                }
            }

            if (ukupnaKolicina == 0)
            {
                return 0;
            }

            double popust = 0;

            if (ukupnaKolicina >= 10)
            {
                popust = 18;
            }
            else if (ukupnaKolicina >= 5)
            {
                popust = 12;
            }
            else if (ukupnaKolicina >= 3)
            {
                popust = 7;
            }

            if (brojRazlicitihProizvoda >= 3 && popust > 0)
            {
                popust += 3;
            }

            if (korisnik != null && ukupnaKolicina >= 5)
            {
                popust += 2;
            }

            if (popust > 25)
            {
                popust = 25;
            }

            return popust;
        }

        public double IzracunajPopustPostotak2(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            if (stavke == null)
            {
                return 0;
            }

            int ukupnaKolicina = 0;
            int brojRazlicitihProizvoda = 0;

            if (stavke is StavkaKorpe[] niz)
            {
                for (int i = 0; i < niz.Length; i++)
                {
                    var stavka = niz[i];
                    if (stavka == null)
                        continue;

                    int kolicina = stavka.Kolicina;
                    if (kolicina > 0)
                    {
                        ukupnaKolicina += kolicina;
                        brojRazlicitihProizvoda++;
                    }
                }
            }
            else
            {
                foreach (var stavka in stavke)
                {
                    if (stavka == null)
                        continue;

                    int kolicina = stavka.Kolicina;
                    if (kolicina > 0)
                    {
                        ukupnaKolicina += kolicina;
                        brojRazlicitihProizvoda++;
                    }
                }
            }

            if (ukupnaKolicina == 0)
            {
                return 0;
            }

            double popust = 0;

            if (ukupnaKolicina >= 10)
            {
                popust = 18;
            }
            else if (ukupnaKolicina >= 5)
            {
                popust = 12;
            }
            else if (ukupnaKolicina >= 3)
            {
                popust = 7;
            }

            if (brojRazlicitihProizvoda >= 3 && popust > 0)
            {
                popust += 3;
            }

            if (korisnik != null && ukupnaKolicina >= 5)
            {
                popust += 2;
            }

            if (popust > 25)
            {
                popust = 25;
            }

            return popust;
        }

        public double IzracunajPopustPostotak3(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            if (stavke == null)
            {
                return 0;
            }

            int ukupnaKolicina = 0;
            int brojRazlicitihProizvoda = 0;

            if (stavke is StavkaKorpe[] niz)
            {
                for (int i = 0; i < niz.Length; i++)
                {
                    var stavka = niz[i];
                    if (stavka == null)
                        continue;

                    int kolicina = stavka.Kolicina;
                    if (kolicina > 0)
                    {
                        ukupnaKolicina += kolicina;
                        brojRazlicitihProizvoda++;
                    }
                }
            }
            else
            {
                foreach (var stavka in stavke)
                {
                    if (stavka == null)
                        continue;

                    int kolicina = stavka.Kolicina;
                    if (kolicina > 0)
                    {
                        ukupnaKolicina += kolicina;
                        brojRazlicitihProizvoda++;
                    }
                }
            }

            if (ukupnaKolicina < 3)
            {
                return 0;
            }

            double popust = 0;

            if (ukupnaKolicina >= 10)
            {
                popust = 18;
            }
            else if (ukupnaKolicina >= 5)
            {
                popust = 12;
            }
            else if (ukupnaKolicina >= 3)
            {
                popust = 7;
            }

            if (brojRazlicitihProizvoda >= 3)
            {
                popust += 3;
            }

            if (korisnik != null && ukupnaKolicina >= 5)
            {
                popust += 2;
            }

            return popust;
        }
    }
}
