using Microsoft.EntityFrameworkCore;
using OCULIS.Data;
using OCULIS.Models;
using OCULIS.Models.ViewModels;

namespace OCULIS.Services.Popust
{
    public interface IPopustKalkulatorService
    {
        Task<PopustRezultatViewModel> IzracunajPopustAsync(
            string korisnikId, int korpaId);
    }

    public class PopustKalkulatorService : IPopustKalkulatorService
    {
        private readonly ApplicationDbContext _context;
        private readonly IEnumerable<IPopustStrategija> _strategije;

        public PopustKalkulatorService(
            ApplicationDbContext context,
            IEnumerable<IPopustStrategija> strategije)
        {
            _context = context;
            _strategije = strategije;
        }

        public async Task<PopustRezultatViewModel> IzracunajPopustAsync(
            string korisnikId, int korpaId)
        {
            // Validacija ulaznih parametara.
            if (string.IsNullOrWhiteSpace(korisnikId))
            {
                throw new ArgumentException(
                    "Identifikator korisnika nije ispravan.",
                    nameof(korisnikId));
            }

            if (korpaId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(korpaId),
                    "Identifikator korpe mora biti pozitivan.");
            }

            var korisnik = await _context.Users.FindAsync(korisnikId)
                ?? throw new InvalidOperationException(
                    "Korisnik nije pronađen.");

            var stavke = await _context.StavkaKorpe
                .Include(s => s.Proizvod)
                .Where(s => s.IdKorpa == korpaId)
                .ToListAsync();

            var akcije = await _context.Akcija.ToListAsync();

            // Validacija stavki i računanje osnovne cijene.
            double osnovnaCijena = 0;

            foreach (var stavka in stavke)
            {
                if (stavka.Kolicina < 1 || stavka.Kolicina > 100)
                {
                    throw new InvalidOperationException(
                        "Količina proizvoda mora biti između 1 i 100.");
                }

                if (stavka.Cijena < 0 || !double.IsFinite(stavka.Cijena))
                {
                    throw new InvalidOperationException(
                        "Cijena proizvoda nije ispravna.");
                }

                osnovnaCijena += stavka.Cijena * stavka.Kolicina;
            }

            var primijenjeniPopusti = new List<string>();
            var maxPopust = 0.0;

            foreach (var strategija in _strategije)
            {
                var postotak = strategija.IzracunajPopustPostotak(
                    korisnik, stavke, akcije);

                // Validacija rezultata strategije.
                if (!double.IsFinite(postotak) ||
                    postotak < 0 || postotak > 100)
                {
                    throw new InvalidOperationException(
                        "Strategija je vratila neispravan postotak popusta.");
                }

                if (postotak > 0)
                {
                    primijenjeniPopusti.Add(
                        $"{strategija.Naziv}: {postotak}%");

                    maxPopust = Math.Max(maxPopust, postotak);
                }
            }

            var popustIznos = Math.Round(
                osnovnaCijena * maxPopust / 100, 2);

            var ukupnaCijena = Math.Round(
                osnovnaCijena - popustIznos, 2);

            return new PopustRezultatViewModel
            {
                OsnovnaCijena = osnovnaCijena,
                PopustPostotak = maxPopust,
                PopustIznos = popustIznos,
                UkupnaCijena = ukupnaCijena,
                PrimijenjeniPopusti = primijenjeniPopusti
            };
        }

        // Code Tuning 1 - Lazy Evaluation
        public async Task<PopustRezultatViewModel> IzracunajPopustAsync1(
            string korisnikId, int korpaId)
        {
            if (string.IsNullOrWhiteSpace(korisnikId))
            {
                throw new ArgumentException(
                    "Identifikator korisnika nije ispravan.",
                    nameof(korisnikId));
            }

            if (korpaId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(korpaId),
                    "Identifikator korpe mora biti pozitivan.");
            }

            var korisnik = await _context.Users.FindAsync(korisnikId)
                ?? throw new InvalidOperationException(
                    "Korisnik nije pronađen.");

            var stavke = await _context.StavkaKorpe
                .Include(s => s.Proizvod)
                .Where(s => s.IdKorpa == korpaId)
                .ToListAsync();

            double osnovnaCijena = 0;

            foreach (var stavka in stavke)
            {
                if (stavka.Kolicina < 1 || stavka.Kolicina > 100)
                {
                    throw new InvalidOperationException(
                        "Količina proizvoda mora biti između 1 i 100.");
                }

                if (stavka.Cijena < 0 || !double.IsFinite(stavka.Cijena))
                {
                    throw new InvalidOperationException(
                        "Cijena proizvoda nije ispravna.");
                }

                osnovnaCijena += stavka.Cijena * stavka.Kolicina;
            }

            var primijenjeniPopusti = new List<string>();
            var maxPopust = 0.0;

            // Akcije se ne ucitavaju unaprijed.
            List<Akcija>? akcije = null;

            foreach (var strategija in _strategije)
            {
                // Ucitavanje samo pri prvoj iteraciji.
                akcije ??= await _context.Akcija.ToListAsync();

                var postotak = strategija.IzracunajPopustPostotak(
                    korisnik, stavke, akcije);

                if (!double.IsFinite(postotak) ||
                    postotak < 0 || postotak > 100)
                {
                    throw new InvalidOperationException(
                        "Strategija je vratila neispravan postotak popusta.");
                }

                if (postotak > 0)
                {
                    primijenjeniPopusti.Add(
                        $"{strategija.Naziv}: {postotak}%");

                    maxPopust = Math.Max(maxPopust, postotak);
                }
            }

            var popustIznos = Math.Round(
                osnovnaCijena * maxPopust / 100, 2);

            var ukupnaCijena = Math.Round(
                osnovnaCijena - popustIznos, 2);

            return new PopustRezultatViewModel
            {
                OsnovnaCijena = osnovnaCijena,
                PopustPostotak = maxPopust,
                PopustIznos = popustIznos,
                UkupnaCijena = ukupnaCijena,
                PrimijenjeniPopusti = primijenjeniPopusti
            };
        }

        // Code Tuning 2 - Loop Optimization
        public async Task<PopustRezultatViewModel> IzracunajPopustAsync2(
            string korisnikId, int korpaId)
        {
            if (string.IsNullOrWhiteSpace(korisnikId))
            {
                throw new ArgumentException(
                    "Identifikator korisnika nije ispravan.",
                    nameof(korisnikId));
            }

            if (korpaId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(korpaId),
                    "Identifikator korpe mora biti pozitivan.");
            }

            var korisnik = await _context.Users.FindAsync(korisnikId)
                ?? throw new InvalidOperationException(
                    "Korisnik nije pronađen.");

            var stavke = await _context.StavkaKorpe
                .Include(s => s.Proizvod)
                .Where(s => s.IdKorpa == korpaId)
                .ToListAsync();

            double osnovnaCijena = 0;

            // Code Tuning 2 - Loop Optimization
            int brojStavki = stavke.Count;

            for (int i = 0; i < brojStavki; i++)
            {
                var stavka = stavke[i];

                int kolicina = stavka.Kolicina;
                double cijena = stavka.Cijena;

                if (kolicina < 1 || kolicina > 100)
                {
                    throw new InvalidOperationException(
                        "Količina proizvoda mora biti između 1 i 100.");
                }

                if (cijena < 0 || !double.IsFinite(cijena))
                {
                    throw new InvalidOperationException(
                        "Cijena proizvoda nije ispravna.");
                }

                osnovnaCijena += cijena * kolicina;
            }

            var primijenjeniPopusti = new List<string>();
            var maxPopust = 0.0;

            // Akcije se ne ucitavaju unaprijed.
            List<Akcija>? akcije = null;

            foreach (var strategija in _strategije)
            {
                // Ucitavanje samo pri prvoj iteraciji.
                akcije ??= await _context.Akcija.ToListAsync();

                var postotak = strategija.IzracunajPopustPostotak(
                    korisnik, stavke, akcije);

                if (!double.IsFinite(postotak) ||
                    postotak < 0 || postotak > 100)
                {
                    throw new InvalidOperationException(
                        "Strategija je vratila neispravan postotak popusta.");
                }

                if (postotak > 0)
                {
                    primijenjeniPopusti.Add(
                        $"{strategija.Naziv}: {postotak}%");

                    maxPopust = Math.Max(maxPopust, postotak);
                }
            }

            var popustIznos = Math.Round(
                osnovnaCijena * maxPopust / 100, 2);

            var ukupnaCijena = Math.Round(
                osnovnaCijena - popustIznos, 2);

            return new PopustRezultatViewModel
            {
                OsnovnaCijena = osnovnaCijena,
                PopustPostotak = maxPopust,
                PopustIznos = popustIznos,
                UkupnaCijena = ukupnaCijena,
                PrimijenjeniPopusti = primijenjeniPopusti
            };
        }

        // Code Tuning 3 - Reducing Memory Allocations
        public async Task<PopustRezultatViewModel> IzracunajPopustAsync3(
            string korisnikId, int korpaId)
        {
            if (string.IsNullOrWhiteSpace(korisnikId))
            {
                throw new ArgumentException(
                    "Identifikator korisnika nije ispravan.",
                    nameof(korisnikId));
            }

            if (korpaId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(korpaId),
                    "Identifikator korpe mora biti pozitivan.");
            }

            var korisnik = await _context.Users.FindAsync(korisnikId)
                ?? throw new InvalidOperationException(
                    "Korisnik nije pronađen.");

            var stavke = await _context.StavkaKorpe
                .Include(s => s.Proizvod)
                .Where(s => s.IdKorpa == korpaId)
                .ToListAsync();

            double osnovnaCijena = 0;

            // Code Tuning 2 - Loop Optimization
            int brojStavki = stavke.Count;

            for (int i = 0; i < brojStavki; i++)
            {
                var stavka = stavke[i];

                int kolicina = stavka.Kolicina;
                double cijena = stavka.Cijena;

                if (kolicina < 1 || kolicina > 100)
                {
                    throw new InvalidOperationException(
                        "Količina proizvoda mora biti između 1 i 100.");
                }

                if (cijena < 0 || !double.IsFinite(cijena))
                {
                    throw new InvalidOperationException(
                        "Cijena proizvoda nije ispravna.");
                }

                osnovnaCijena += cijena * kolicina;
            }

            // Code Tuning 3 - Reducing Memory Allocations
            var rezultat = new PopustRezultatViewModel();
            var primijenjeniPopusti = rezultat.PrimijenjeniPopusti;
            var maxPopust = 0.0;

            // Akcije se ne ucitavaju unaprijed.
            List<Akcija>? akcije = null;

            foreach (var strategija in _strategije)
            {
                // Ucitavanje samo pri prvoj iteraciji.
                akcije ??= await _context.Akcija.ToListAsync();

                var postotak = strategija.IzracunajPopustPostotak(
                    korisnik, stavke, akcije);

                if (!double.IsFinite(postotak) ||
                    postotak < 0 || postotak > 100)
                {
                    throw new InvalidOperationException(
                        "Strategija je vratila neispravan postotak popusta.");
                }

                if (postotak > 0)
                {
                    primijenjeniPopusti.Add(
                        $"{strategija.Naziv}: {postotak}%");

                    maxPopust = Math.Max(maxPopust, postotak);
                }
            }

            var popustIznos = Math.Round(
                osnovnaCijena * maxPopust / 100, 2);

            var ukupnaCijena = Math.Round(
                osnovnaCijena - popustIznos, 2);

            rezultat.OsnovnaCijena = osnovnaCijena;
            rezultat.PopustPostotak = maxPopust;
            rezultat.PopustIznos = popustIznos;
            rezultat.UkupnaCijena = ukupnaCijena;

            return rezultat;
        }
    }
}