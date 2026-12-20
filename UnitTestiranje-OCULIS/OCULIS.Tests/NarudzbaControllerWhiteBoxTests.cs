using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using OCULIS.Controllers;
using OCULIS.Data;
using OCULIS.Models;
using OCULIS.Models.ViewModels;
using OCULIS.Services.Dostava;
using OCULIS.Services.Obavijest;
using OCULIS.Services.Popust;

namespace OCULIS.Tests
{
    [TestClass]
    public class NarudzbaControllerWhiteBoxTests
    {
        private ApplicationDbContext CreateDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        private Mock<UserManager<Korisnik>> CreateUserManagerMock()
        {
            var store = new Mock<IUserStore<Korisnik>>();
            return new Mock<UserManager<Korisnik>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        }

        private NarudzbaController CreateController(
            ApplicationDbContext context,
            Mock<UserManager<Korisnik>> userManagerMock,
            Mock<IPopustKalkulatorService> popustMock,
            Mock<IObavijestServis> obavijestMock,
            Mock<IDostavaServis> dostavaMock,
            string userId)
        {
            var controller = new NarudzbaController(
                context,
                userManagerMock.Object,
                popustMock.Object,
                obavijestMock.Object,
                dostavaMock.Object);

            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.NameIdentifier, userId) },
                "TestAuth"));

            var httpContext = new DefaultHttpContext { User = claimsPrincipal };
            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            return controller;
        }

        // White-box tehnika: Statement & Branch (Decision) coverage
        // Specifičan slučaj: Korpa ne postoji (korpa == null) -> prekid i redirect na Korpa/Index
        [TestMethod]
        public async Task Kreiraj_Branch_KorpaJeNull_VracaRedirectNaKorpu()
        {
            using var context = CreateDbContext(nameof(Kreiraj_Branch_KorpaJeNull_VracaRedirectNaKorpu));
            var user = new Korisnik { Id = "u1", UserName = "kupac1@test.ba" };

            var userManager = CreateUserManagerMock();
            userManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);

            var controller = CreateController(
                context,
                userManager,
                new Mock<IPopustKalkulatorService>(),
                new Mock<IObavijestServis>(),
                new Mock<IDostavaServis>(),
                user.Id);

            var result = await controller.Kreiraj(new NarudzbaCheckoutViewModel { KorpaId = 999 });

            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Korpa", redirect.ControllerName);
            Assert.AreEqual("Korpa je prazna.", controller.TempData["Error"]);
        }

        // White-box tehnika: Condition / MC/DC coverage (drugi dio uslova: !korpa.Stavke.Any())
        // Specifičan slučaj: Korpa postoji, ali nema stavki -> redirect na Korpa/Index
        [TestMethod]
        public async Task Kreiraj_ConditionMCDC_KorpaPrazna_VracaRedirectNaKorpu()
        {
            using var context = CreateDbContext(nameof(Kreiraj_ConditionMCDC_KorpaPrazna_VracaRedirectNaKorpu));
            var user = new Korisnik { Id = "u2", UserName = "kupac2@test.ba" };
            context.Korpa.Add(new Korpa { Id = 10, IdKorisnik = user.Id, Stavke = new List<StavkaKorpe>() });
            await context.SaveChangesAsync();

            var userManager = CreateUserManagerMock();
            userManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);

            var controller = CreateController(
                context,
                userManager,
                new Mock<IPopustKalkulatorService>(),
                new Mock<IObavijestServis>(),
                new Mock<IDostavaServis>(),
                user.Id);

            var result = await controller.Kreiraj(new NarudzbaCheckoutViewModel { KorpaId = 10 });

            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual("Index", redirect.ActionName);
            Assert.AreEqual("Korpa", redirect.ControllerName);
            Assert.AreEqual("Korpa je prazna.", controller.TempData["Error"]);
        }

        // White-box tehnika: Branch coverage
        // Specifičan slučaj: ModelState nije validan -> vraća Checkout view i ne snima narudžbu
        [TestMethod]
        public async Task Kreiraj_Branch_NevalidanModelState_VracaCheckoutView()
        {
            using var context = CreateDbContext(nameof(Kreiraj_Branch_NevalidanModelState_VracaCheckoutView));
            var user = new Korisnik { Id = "u3", UserName = "kupac3@test.ba" };
            var proizvod = new Proizvod { Id = 1, Naziv = "Okvir", DostupnaKolicina = 5 };
            context.Proizvod.Add(proizvod);
            context.Korpa.Add(new Korpa
            {
                Id = 20,
                IdKorisnik = user.Id,
                Stavke = new List<StavkaKorpe>
                {
                    new StavkaKorpe { IdProizvod = 1, Proizvod = proizvod, Kolicina = 1, Cijena = 50 }
                }
            });
            await context.SaveChangesAsync();

            var userManager = CreateUserManagerMock();
            userManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);

            var popustMock = new Mock<IPopustKalkulatorService>();
            popustMock.Setup(p => p.IzracunajPopustAsync(user.Id, 20))
                .ReturnsAsync(new PopustRezultatViewModel { OsnovnaCijena = 50, PopustPostotak = 0, PopustIznos = 0, UkupnaCijena = 50 });

            var controller = CreateController(
                context,
                userManager,
                popustMock,
                new Mock<IObavijestServis>(),
                new Mock<IDostavaServis>(),
                user.Id);
            controller.ModelState.AddModelError("AdresaIsporuke", "Obavezno");

            var result = await controller.Kreiraj(new NarudzbaCheckoutViewModel { KorpaId = 20 });

            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            Assert.AreEqual("~/Views/Korpa/Checkout.cshtml", viewResult.ViewName);
            Assert.AreEqual(0, await context.Narudzba.CountAsync());
        }

        // White-box tehnika: Path / Exception handling coverage
        // Specifičan slučaj: IzracunajCijenuDostave baca ArgumentOutOfRangeException -> greška na Popust i Checkout view
        [TestMethod]
        public async Task Kreiraj_ExceptionPath_DostavaBacaArgumentOutOfRange_DodajeGresku()
        {
            using var context = CreateDbContext(nameof(Kreiraj_ExceptionPath_DostavaBacaArgumentOutOfRange_DodajeGresku));
            var user = new Korisnik { Id = "u4", UserName = "kupac4@test.ba" };
            var proizvod = new Proizvod { Id = 2, Naziv = "Stakla", DostupnaKolicina = 5 };
            context.Proizvod.Add(proizvod);
            context.Korpa.Add(new Korpa
            {
                Id = 30,
                IdKorisnik = user.Id,
                Stavke = new List<StavkaKorpe>
                {
                    new StavkaKorpe { IdProizvod = 2, Proizvod = proizvod, Kolicina = 1, Cijena = 40 }
                }
            });
            await context.SaveChangesAsync();

            var userManager = CreateUserManagerMock();
            userManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);

            var popustMock = new Mock<IPopustKalkulatorService>();
            popustMock.Setup(p => p.IzracunajPopustAsync(user.Id, 30))
                .ReturnsAsync(new PopustRezultatViewModel { OsnovnaCijena = 40, PopustPostotak = 0, PopustIznos = 0, UkupnaCijena = 40 });

            var dostavaMock = new Mock<IDostavaServis>();
            dostavaMock.Setup(d => d.IzracunajCijenuDostave(It.IsAny<double>()))
                .Throws(new ArgumentOutOfRangeException());

            var controller = CreateController(context, userManager, popustMock, new Mock<IObavijestServis>(), dostavaMock, user.Id);

            var result = await controller.Kreiraj(new NarudzbaCheckoutViewModel { KorpaId = 30 });

            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);
            Assert.IsTrue(controller.ModelState.ContainsKey(nameof(NarudzbaCheckoutViewModel.Popust)));
        }

        // White-box tehnika: Loop & Data-flow coverage (def-use za Proizvod?.Naziv ?? "Proizvod" i DostupnaKolicina)
        // Specifičan slučaj: Više stavki u korpi, jedna bez navigacionog Proizvod objekta (fallback) i zaliha spuštena na max(0, ...)
        [TestMethod]
        public async Task Kreiraj_LoopDataFlow_ViseStavkiIFallbackNaziv_KreiraNarudzbu()
        {
            using var context = CreateDbContext(nameof(Kreiraj_LoopDataFlow_ViseStavkiIFallbackNaziv_KreiraNarudzbu));
            var user = new Korisnik { Id = "u5", UserName = "kupac5@test.ba", BrojNarudzbi = 1, LojalnostBodovi = 5 };
            var p1 = new Proizvod { Id = 10, Naziv = "Sočiva", DostupnaKolicina = 1 };
            var p2 = new Proizvod { Id = 11, Naziv = "Okvir B", DostupnaKolicina = 10 };
            context.Proizvod.AddRange(p1, p2);

            var korpa = new Korpa
            {
                Id = 40,
                IdKorisnik = user.Id,
                UkupnaCijena = 125,
                Stavke = new List<StavkaKorpe>
                {
                    new StavkaKorpe { IdProizvod = 10, Proizvod = p1, Kolicina = 3, Cijena = 25 },
                    new StavkaKorpe { IdProizvod = 11, Proizvod = null, Kolicina = 2, Cijena = 50 }
                }
            };
            context.Korpa.Add(korpa);
            await context.SaveChangesAsync();

            var userManager = CreateUserManagerMock();
            userManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
            userManager.Setup(u => u.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

            var popustMock = new Mock<IPopustKalkulatorService>();
            popustMock.Setup(p => p.IzracunajPopustAsync(user.Id, 40))
                .ReturnsAsync(new PopustRezultatViewModel { OsnovnaCijena = 125, PopustPostotak = 0, PopustIznos = 0, UkupnaCijena = 125 });

            var dostavaMock = new Mock<IDostavaServis>();
            dostavaMock.Setup(d => d.IzracunajCijenuDostave(125)).Returns(7.5);

            var obavijestMock = new Mock<IObavijestServis>();

            var controller = CreateController(context, userManager, popustMock, obavijestMock, dostavaMock, user.Id);
            var model = new NarudzbaCheckoutViewModel
            {
                KorpaId = 40,
                AdresaIsporuke = "Zmaja od Bosne",
                Grad = "Sarajevo",
                PostanskiBroj = "71000",
                Telefon = "061000000"
            };

            var result = await controller.Kreiraj(model);

            var redirect = result as RedirectToActionResult;
            Assert.IsNotNull(redirect);
            Assert.AreEqual(nameof(NarudzbaController.Details), redirect.ActionName);

            var narudzba = await context.Narudzba.Include(n => n.Stavke).FirstOrDefaultAsync();
            Assert.IsNotNull(narudzba);
            Assert.AreEqual(132.5, narudzba.UkupnaCijena);
            Assert.AreEqual(2, narudzba.Stavke.Count);

            var stavkaSaFallbackom = narudzba.Stavke.FirstOrDefault(s => s.IdProizvod == 11);
            Assert.IsNotNull(stavkaSaFallbackom);
            Assert.AreEqual("Okvir B", stavkaSaFallbackom.NazivProizvoda);

            Assert.AreEqual(0, (await context.Proizvod.FindAsync(10))!.DostupnaKolicina);
            Assert.AreEqual(8, (await context.Proizvod.FindAsync(11))!.DostupnaKolicina);
            Assert.AreEqual(2, user.BrojNarudzbi);
            Assert.AreEqual(17, user.LojalnostBodovi);
            Assert.AreEqual(0, await context.StavkaKorpe.CountAsync());
            obavijestMock.Verify(o => o.PosaljiObavijestNarudzbaAsync(user.Id, narudzba.Id), Times.Once);
        }
    }
}