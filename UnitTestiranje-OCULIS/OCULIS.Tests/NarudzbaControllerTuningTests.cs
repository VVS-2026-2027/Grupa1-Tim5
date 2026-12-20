using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public class NarudzbaControllerTuningTests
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

        // Benchmark (Korak 3 - prije code tuninga): mjeri trajanje Kreiraj sa 100 stavki u korpi
        [TestMethod]
        public async Task Kreiraj_Benchmark_100Stavki_MjeriTrajanje()
        {
            const int brojStavki = 100;
            const int ponavljanja = 5;
            var vremenaMs = new List<double>(ponavljanja);

            for (int iter = 0; iter < ponavljanja; iter++)
            {
                using var context = CreateDbContext($"{nameof(Kreiraj_Benchmark_100Stavki_MjeriTrajanje)}_{iter}");
                var user = new Korisnik { Id = $"u_{iter}", UserName = $"kupac{iter}@test.ba", BrojNarudzbi = 0, LojalnostBodovi = 0 };

                var proizvodi = new List<Proizvod>(brojStavki);
                var stavke = new List<StavkaKorpe>(brojStavki);
                for (int i = 0; i < brojStavki; i++)
                {
                    var p = new Proizvod { Id = i + 1, Naziv = $"Artikal_{i + 1}", DostupnaKolicina = 50 };
                    proizvodi.Add(p);
                    stavke.Add(new StavkaKorpe { IdProizvod = p.Id, Proizvod = p, Kolicina = 1, Cijena = 10 });
                }

                context.Proizvod.AddRange(proizvodi);
                context.Korpa.Add(new Korpa
                {
                    Id = 1000 + iter,
                    IdKorisnik = user.Id,
                    UkupnaCijena = brojStavki * 10,
                    Stavke = stavke
                });
                await context.SaveChangesAsync();

                var userManager = CreateUserManagerMock();
                userManager.Setup(u => u.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
                userManager.Setup(u => u.UpdateAsync(user)).ReturnsAsync(IdentityResult.Success);

                var popustMock = new Mock<IPopustKalkulatorService>();
                popustMock.Setup(p => p.IzracunajPopustAsync(user.Id, 1000 + iter))
                    .ReturnsAsync(new PopustRezultatViewModel
                    {
                        OsnovnaCijena = brojStavki * 10,
                        PopustPostotak = 0,
                        PopustIznos = 0,
                        UkupnaCijena = brojStavki * 10
                    });

                var dostavaMock = new Mock<IDostavaServis>();
                dostavaMock.Setup(d => d.IzracunajCijenuDostave(brojStavki * 10)).Returns(0);

                var controller = CreateController(
                    context,
                    userManager,
                    popustMock,
                    new Mock<IObavijestServis>(),
                    dostavaMock,
                    user.Id);

                var model = new NarudzbaCheckoutViewModel
                {
                    KorpaId = 1000 + iter,
                    AdresaIsporuke = "Testna 1",
                    Grad = "Sarajevo",
                    PostanskiBroj = "71000",
                    Telefon = "061000000"
                };

                var sw = Stopwatch.StartNew();
                var result = await controller.Kreiraj(model);
                sw.Stop();
                vremenaMs.Add(sw.Elapsed.TotalMilliseconds);

                Assert.IsInstanceOfType(result, typeof(RedirectToActionResult));
            }

            double prosjek = 0;
            foreach (var v in vremenaMs) prosjek += v;
            prosjek /= vremenaMs.Count;

            TestContext?.WriteLine($"Baseline Kreiraj (100 stavki) prosjek: {prosjek:F2} ms");
            Assert.IsTrue(prosjek >= 0);
        }

        public TestContext? TestContext { get; set; }
    }
}