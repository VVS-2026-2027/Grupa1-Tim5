# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Naida Denić
* **Broj indeksa:** 19648
* **Tim / Grupa:** Grupa 1 – Tim 5
* **Analizirana metoda:** `PopustKalkulatorService.IzracunajPopustAsync()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

Početna ciklomatska kompleksnost odabrane metode iznosila je 4, zbog čega sam metodu proširila validacijom identifikatora korisnika i korpe, količine i cijene proizvoda te postotka popusta koji vraćaju strategije. LINQ izraz za računanje osnovne cijene zamijenila sam eksplicitnom foreach petljom unutar koje se vrši i validacija stavki korpe. Nakon proširenja ciklomatska kompleksnost iznosi 14, metoda se uspješno kompajlira i svi postojeći testovi analizirane metode prolaze.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `6b38042`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `14` | `14` | `Identično` |
| **Broj linija koda (LOC)** | - | `89` | - |
| **Indeks održavanja (MI)** | - | `45` | - |
| **Dubina nasljeđivanja / Coupling** | - | `N/P / 24` | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 
  [Prikaz rukom nacrtanog CFG dijagrama (PDF)](dodatak_izvjestaju/naida_denic/28_CFG_Baseline.pdf)
* **Screenshot IDE Code Metrics alata:**
  ![Baseline Code Metrics](dodatak_izvjestaju/naida_denic/05_Baseline_Code_Metrics.png)
* **Raspisane putanje u kontrolom grafu:** *(Iz nacrtanog kontrolnog grafa raspisati sve moguće putanje izvršenja koda na osnovu kojih će u nastavku biti kreirani testni slučajevi)*

  Broj čvorova: N = 29

  Broj grana: E = 41

  Broj čvorova odlučivanja: P = 13

  V(G) = E - N + 2 = 41 - 29 + 2 = 14

  V(G) = P + 1 = 13 + 1 = 14

  Nezavisne putanje:

  - P1: 1 -> 2 -> 3 -> 29
  - P2: 1 -> 2 -> 4 -> 5 -> 29
  - P3: 1 -> 2 -> 4 -> 6 -> 7 -> 8 -> 29
  - P4: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29
  - P5: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 19 -> 27 -> 28 -> 29
  - P6: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 27 -> 28 -> 29
  - P7: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 13 -> 29
  - P8: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 13 -> 29
  - P9: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29
  - P10: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 16 -> 29
  - P11: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 16 -> 29
  - P12: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 24 -> 29
  - P13: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 24 -> 29
  - P14: 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 29

  Zbog postojanja dvije petlje nije moguće konačno nabrojati sve putanje za proizvoljan broj iteracija, pa sam izdvojila 14 nezavisnih putanja, dok su dodatne putanje prikazane u tabeli testnih slučajeva.

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost od 14 ukazuje na povećanu složenost metode i potrebu za detaljnim testiranjem različitih putanja izvršavanja. Indeks održavanja od 45 pokazuje da postoji prostor za poboljšanje čitljivosti i organizacije koda. Vrijednost Class Coupling metrike od 24 ukazuje na povezanost metode sa većim brojem tipova, što može otežati njeno izolovano testiranje.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `dbac7e0`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `Da` | `/` | Sve testne metode klase `PopustKalkulatorWhiteBoxTests` (TC01–TC22) |
| **Branch (Decision) coverage** | `Da` | `/` | Sve testne metode klase `PopustKalkulatorWhiteBoxTests` (TC01–TC22) |
| **Condition coverage** | `Da` | `/` | TC07, TC08, TC09, TC11, TC12, TC05, TC15, TC17, TC18 |
| **MCDC coverage** | `Da` | `/` | TC07/TC09, TC08/TC09, TC11/TC09, TC12/TC09, TC15/TC05, TC17/TC05, TC18/TC05 |
| **Loop coverage** | `Da` | `/` | TC04, TC05, TC06, TC09, TC20, TC21 |
| **Data flow coverage** | `Da` | `/` | TC04, TC06, TC09, TC19, TC20, TC21, TC22 |
| **Path coverage** | `Da` | `Potpuna pokrivenost svih putanja nije ostvariva zbog petlji. Primijenjeno je pokrivanje 14 nezavisnih putanja.` | TC01–TC09, TC11, TC12, TC15, TC17, TC18 |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `TC01_NeispravanKorisnikId_BacaIzuzetak` | korisnikId = "", korpaId = 1 | ArgumentException | 1 -> 2 -> 3 -> 29 |
| **TC-02** | `TC02_NeispravanKorpaId_BacaIzuzetak` | korisnikId = "kupac", korpaId = 0 | ArgumentOutOfRangeException | 1 -> 2 -> 4 -> 5 -> 29 |
| **TC-03** | `TC03_KorisnikNePostoji_BacaIzuzetak` | korisnikId = "kupac", korpaId = 1, korisnik ne postoji u bazi | InvalidOperationException | 1 -> 2 -> 4 -> 6 -> 7 -> 8 -> 29 |
| **TC-04** | `TC04_PraznaKorpaBezStrategija_VracaNulu` | Prazna korpa, bez strategija | Sve novčane vrijednosti i postotak su 0, lista popusta prazna | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29 |
| **TC-05** | `TC05_JednaStrategijaBezPopusta_VracaNulu` | Prazna korpa, strategija vraća 0% | Postotak, iznos popusta i ukupna cijena su 0, lista popusta prazna | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 19 -> 27 -> 28 -> 29 |
| **TC-06** | `TC06_JednaPozitivnaStrategija_EvidentiraPopust` | Prazna korpa, strategija vraća 15% | Postotak 15%, iznos popusta i ukupna cijena 0 KM, evidentirana strategija | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 27 -> 28 -> 29 |
| **TC-07** | `TC07_KolicinaIspodMinimuma_BacaIzuzetak` | Količina = 0, cijena = 20 KM | InvalidOperationException zbog neispravne količine | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 13 -> 29 |
| **TC-08** | `TC08_KolicinaIznadMaksimuma_BacaIzuzetak` | Količina = 101, cijena = 20 KM | InvalidOperationException zbog neispravne količine | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 13 -> 29 |
| **TC-09** | `TC09_MinimalnaKolicina_IspravanRezultat` | Količina = 1, cijena = 20 KM, bez strategija | Osnovna i ukupna cijena 20 KM, popust 0 | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29 |
| **TC-10** | `TC10_MaksimalnaKolicina_IspravanRezultat` | Količina = 100, cijena = 20 KM, bez strategija | Osnovna i ukupna cijena 2000 KM | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29 |
| **TC-11** | `TC11_NegativnaCijena_BacaIzuzetak` | Količina = 1, cijena = -1 KM | InvalidOperationException zbog neispravne cijene | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 16 -> 29 |
| **TC-12** | `TC12_CijenaNaN_BacaIzuzetak` | Količina = 1, cijena = double.NaN | InvalidOperationException zbog neispravne cijene | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 16 -> 29 |
| **TC-13** | `TC13_BeskonacnaCijena_BacaIzuzetak` | Količina = 1, cijena = double.PositiveInfinity | InvalidOperationException zbog neispravne cijene | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 16 -> 29 |
| **TC-14** | `TC14_NultaCijena_IspravanRezultat` | Količina = 1, cijena = 0 KM, bez strategija | Sve novčane vrijednosti i postotak su 0, lista popusta prazna | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29 |
| **TC-15** | `TC15_PostotakNaN_BacaIzuzetak` | Strategija vraća double.NaN | InvalidOperationException zbog neispravnog postotka | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 24 -> 29 |
| **TC-16** | `TC16_BeskonacanPostotak_BacaIzuzetak` | Strategija vraća double.PositiveInfinity | InvalidOperationException zbog neispravnog postotka | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 24 -> 29 |
| **TC-17** | `TC17_NegativanPostotak_BacaIzuzetak` | Strategija vraća -1% | InvalidOperationException zbog neispravnog postotka | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 24 -> 29 |
| **TC-18** | `TC18_PostotakIznad100_BacaIzuzetak` | Strategija vraća 101% | InvalidOperationException zbog neispravnog postotka | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 24 -> 29 |
| **TC-19** | `TC19_Postotak100_UkupnaCijenaJeNula` | Količina = 2, cijena = 50 KM, strategija vraća 100% | Osnovna cijena 100 KM, iznos popusta 100 KM, ukupna cijena 0 KM | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 27 -> 28 -> 29 |
| **TC-20** | `TC20_ViseStavki_IspravnaOsnovnaCijena` | Stavka 1: 2 x 20 KM; stavka 2: 3 x 15 KM, bez strategija | Osnovna i ukupna cijena 85 KM, popust 0 | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 27 -> 28 -> 29 |
| **TC-21** | `TC21_ViseStrategija_BiraNajveciPopust` | Količina = 2, cijena = 50 KM, strategije vraćaju 10%, 25%, 15% i 0% | Osnovna cijena 100 KM, maksimalni popust 25%, iznos popusta 25 KM, ukupna cijena 75 KM, evidentirane tri pozitivne strategije | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 19 -> 27 -> 28 -> 29 |
| **TC-22** | `TC22_DecimalnaCijena_IspravnoZaokruzivanje` | Količina = 3, cijena = 19.99 KM, strategija vraća 15% | Osnovna cijena 59.97 KM, iznos popusta 9 KM, ukupna cijena 50.97 KM | 1 -> 2 -> 4 -> 6 -> 7 -> 9 -> 10 -> 11 -> 12 -> 14 -> 15 -> 17 -> 10 -> 18 -> 19 -> 20 -> 21 -> 22 -> 23 -> 25 -> 26 -> 19 -> 27 -> 28 -> 29 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**
  ![White-box Test Runner](dodatak_izvjestaju/naida_denic/07_WhiteBox_Test_Runner.png)

![White-box Code Coverage](dodatak_izvjestaju/naida_denic/08_WhiteBox_Code_Coverage.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** `Stopwatch i GC.GetTotalAllocatedBytes(true), Release konfiguracija, 100 iteracija zagrijavanja i 10.000 mjerenih iteracija po metodi u svakom od četiri kruga, uz rotiranje redoslijeda metoda; prikazane vrijednosti predstavljaju prosječno ukupno vrijeme i ukupnu alociranu memoriju na nivou procesa za 10.000 poziva, uz EF Core InMemory bazu i 100 stavki korpe, bez strategija i sa pet strategija.`


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `6b38042` | Početno stanje metode | Bez strategija: 4280.885 ms; sa strategijama: 4348.463 ms | Bez strategija: 1925392432 B; sa strategijama: 1928533944 B | `14` | `45` |
| **1. Lazy Evaluation** | `11f8e76` | Učitavanje akcija iz baze odgodila sam do prve iteracije petlje za obradu strategija. | Bez strategija: 3691.219 ms; sa strategijama: 3892.374 ms | Bez strategija: 1906881504 B; sa strategijama: 1928481968 B | `14` | `45` |
| **2. Loop Optimization** | `3acc367` | Foreach petlju zamijenila sam indeksiranom for petljom uz čuvanje broja stavki, količine i cijene u lokalnim varijablama. | Bez strategija: 3701.226 ms; sa strategijama: 3858.211 ms | Bez strategija: 1906881184 B; sa strategijama: 1928481936 B | `14` | `43` |
| **3. Reducing Memory Allocations** | `bea39e9` ([1](dodatak_izvjestaju/naida_denic/19_Tuning3_BezStrategija.png), [2](dodatak_izvjestaju/naida_denic/20_Tuning3_SaStrategijama.png), [3](dodatak_izvjestaju/naida_denic/21_Tuning3_Code_Metrics.png)) | Uklonila sam nepotrebno kreiranje dodatne liste popusta korištenjem liste koja je već inicijalizirana unutar rezultujućeg objekta. | Bez strategija: 3695.496 ms; sa strategijama: 3857.852 ms | Bez strategija: 1906561400 B; sa strategijama: 1928161936 B | `14` | `42` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `bea39e9`

 **Kratka analiza (maksimalno 4 rečenice):** Nakon sve tri optimizacije izmjereno prosječno vrijeme izvršavanja smanjeno je za 13,67% bez strategija i 11,28% sa strategijama u odnosu na baseline, ali zbog sporijeg prvog mjerenja baseline metode i korištenja InMemory baze ne mogu cjelokupno ubrzanje pripisati isključivo optimizacijama. Lazy Evaluation omogućio je izbjegavanje nepotrebnog učitavanja akcija kada nema strategija, dok Loop Optimization nije pokazao jednako poboljšanje u oba scenarija. Trećom optimizacijom smanjila sam alociranu memoriju za približno 32 B po pozivu u odnosu na drugu optimizaciju, uz zanemarivu promjenu vremena izvršavanja. McCabe kompleksnost ostala je 14 jer je zadržana postojeća logika odlučivanja, dok je indeks održavanja smanjen sa 45 na 42 zbog dodatnih varijabli i povećanja obima koda.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `dd278c0`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | `Replace Magic Numbers with Named Constants` | `Replace a magic number with a named constant` | Uvela sam imenovane konstante za granične vrijednosti količine, cijene i postotka popusta, faktor postotka i broj decimala. |
| **2.** | `Rename a Variable` | `Rename a variable with a clearer or more informative name` | Varijablu maxPopust preimenovala sam u najveciPostotakPopusta radi jasnijeg opisivanja njene namjene. |
| **3.** | `Extract Boolean Functions` | `Move a complex boolean expression into a well-named boolean function` | Složene logičke izraze izdvojila sam u metode JeNeispravnaKolicina, JeNeispravnaCijena i JeNeispravanPostotak. |
| **4.** | `Extract Routine` | `Extract a routine` | Validaciju parametara, računanje osnovne cijene i obradu strategija izdvojila sam u zasebne pomoćne metode. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `14` | `2` | `-12` |
| **Broj linija koda (LOC)** | `99` | `45` | `-54` |
| **Indeks održavanja (MI)** | `42` | `55` | `+13` |

 **Screenshot finalnog stanja Code Metrics alata:**
  ![Refactoring Code Metrics](dodatak_izvjestaju/naida_denic/26_Refactoring_Code_Metrics.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Primjenom četiri tehnike refaktoringa poboljšala sam čitljivost i organizaciju glavne metode, čija je ciklomatska kompleksnost smanjena sa 14 na 2, broj linija koda sa 99 na 45, a indeks održavanja povećan sa 42 na 55. Dio kompleksnosti premješten je u manje pomoćne metode, pri čemu su zadržane prethodne optimizacije i svih 22 regresijska testa uspješno su izvršena. Završnim testiranjem cijelog projekta dobila sam 648 uspješnih od ukupno 652 testa, pri čemu su četiri neuspješna testa identična onima evidentiranim prije mojih izmjena. ([Regresijski testovi](dodatak_izvjestaju/naida_denic/25_Refactoring4_Regression_Tests.png), [Završno testiranje projekta](dodatak_izvjestaju/naida_denic/27_Final_All_Tests.png))