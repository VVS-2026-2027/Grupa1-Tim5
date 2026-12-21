using OCULIS.Models;

namespace OCULIS.Services.Popust
{
    public class KolicinaPopustStrategija : IPopustStrategija
    {
        public string Naziv => "Količinski popust";

        private const int PragOsnovnogPopusta = 3;
        private const int PragSrednjegPopusta = 5;
        private const int PragNajvecegPopusta = 10;
        private const double OsnovniPopust = 7;
        private const double SrednjiPopust = 12;
        private const double NajveciPopust = 18;
        private const double DodatakZaStavke = 3;
        private const double DodatakZaKorisnika = 2;

        public double IzracunajPopustPostotak(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
            => IzracunajPopustPostotakRefaktorisano(korisnik, stavke, akcije);

        public double IzracunajPopustPostotakBaseline(Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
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

        public double IzracunajPopustPostotakRefaktorisano(
            Korisnik korisnik, IEnumerable<StavkaKorpe> stavke, IEnumerable<Akcija> akcije)
        {
            if (stavke == null)
                return 0;

            var (ukupnaKolicina, brojVazecihStavki) = SaberiVazeceStavke(stavke);
            if (ukupnaKolicina < PragOsnovnogPopusta)
                return 0;

            double popust = OdrediOsnovniPopust(ukupnaKolicina);
            if (brojVazecihStavki >= 3)
                popust += DodatakZaStavke;

            if (korisnik != null && ukupnaKolicina >= PragSrednjegPopusta)
                popust += DodatakZaKorisnika;

            return popust;
        }

        private static (int Ukupno, int Broj) SaberiVazeceStavke(IEnumerable<StavkaKorpe> stavke)
        {
            int ukupno = 0;
            int broj = 0;
            if (stavke is StavkaKorpe[] niz)
            {
                for (int i = 0; i < niz.Length; i++)
                    DodajVazecuStavku(niz[i], ref ukupno, ref broj);
            }
            else
            {
                foreach (var stavka in stavke)
                    DodajVazecuStavku(stavka, ref ukupno, ref broj);
            }
            return (ukupno, broj);
        }

        private static void DodajVazecuStavku(StavkaKorpe stavka, ref int ukupno, ref int broj)
        {
            if (stavka == null)
                return;

            int kolicina = stavka.Kolicina;
            if (kolicina <= 0)
                return;

            ukupno += kolicina;
            broj++;
        }

        private static double OdrediOsnovniPopust(int ukupnaKolicina)
        {
            if (ukupnaKolicina >= PragNajvecegPopusta)
                return NajveciPopust;
            if (ukupnaKolicina >= PragSrednjegPopusta)
                return SrednjiPopust;
            return OsnovniPopust;
        }
    }
}
