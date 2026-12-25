# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Amina Rustemović
* **Broj indeksa:** 19601
* **Tim / Grupa:** Tim 5 / Grupa 1 (član 1)
* **Analizirana metoda:** `AkcijaPopustStrategija.IzracunajPopustPostotak()`

---

## 0. Proširenje metode

Početna implementacija metode imala je ciklomatsku kompleksnost 5, što je manje od tražene vrijednosti 7. LINQ operacije za izdvajanje aktivnih akcija, formiranje skupa identifikatora proizvoda i izdvajanje relevantnih popusta zamijenjene su eksplicitnim `foreach` petljama i `if` grananjima, dok je završno određivanje maksimuma ostalo nepromijenjeno. Kompleksnost je povećana na 10, a nakon izmjene uspješno je izvršeno svih 29 odabranih postojećih regresijskih testova.

[Početne metrike prije proširenja](dodatak_izvjestaju/AminaRustemovic/01_OriginalneMetrike.png) · [Regresijski testovi nakon proširenja](dodatak_izvjestaju/AminaRustemovic/03_BaselineRegresijskiTestovi.png)

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `63a75c6ad54d231b0b8aa7867bb6b6f5d35144fe`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 10 | Identičan rezultat |
| **Broj linija koda (LOC)** | - | 41 | 14 izvršnih linija prema IDE alatu |
| **Indeks održavanja (MI)** | - | 55 | - |
| **Dubina nasljeđivanja / Coupling** | - | 1 / 9 | Dubina nasljeđivanja odnosi se na klasu; coupling na metodu. |

Ručni proračun:

- Broj čvorova: $N=18$
- Broj grana: $E=26$
- Broj predikatnih čvorova: $P=9$ (tri `foreach` petlje, tri `if` iskaza, dva operatora `&&` i jedan operator `\|\|`).
- $V(G)=E-N+2=26-18+2=10$
- $V(G)=P+1=9+1=10$
- $V(G)=R=10$ (broj regija, uključujući vanjsku regiju).

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**

  ![Kontrolni graf metode](dodatak_izvjestaju/AminaRustemovic/04_KontrolniGraf_AkcijaPopustStrategija.png)

* **Screenshot IDE Code Metrics alata:**

  ![Code Metrics – baseline](dodatak_izvjestaju/AminaRustemovic/02_BaselineMetrike.png)

**Oznake čvorova kontrolnog grafa:**

| Čvor | Naredba ili uslov | Čvor | Naredba ili uslov |
| :---: | :--- | :---: | :--- |
| 1 | Inicijalizacija vremena i liste aktivnih akcija | 10 | Postoji sljedeća stavka korpe? |
| 2 | Postoji sljedeća akcija? | 11 | Dodavanje ID-a proizvoda u skup |
| 3 | Akcija je aktivna? | 12 | Inicijalizacija liste relevantnih popusta |
| 4 | Datum početka ≤ trenutno vrijeme? | 13 | Postoji sljedeća aktivna akcija? |
| 5 | Datum završetka ≥ trenutno vrijeme? | 14 | ID proizvoda akcije je `null`? |
| 6 | Dodavanje akcije u listu aktivnih akcija | 15 | Skup sadrži ID proizvoda akcije? |
| 7 | Lista aktivnih akcija je prazna? | 16 | Dodavanje procenta popusta u listu |
| 8 | `return 0` | 17 | `return relevantne.DefaultIfEmpty(0).Max()` |
| 9 | Inicijalizacija skupa ID-eva proizvoda | 18 | Izlaz iz metode |

* **Raspisane putanje u kontrolnom grafu:**

Zbog petlji broj svih mogućih izvršnih putanja nije konačan. Raspisan je bazni skup od deset strukturnih putanja; osam je izvodivo, a dvije su neizvodive zbog zavisnosti uslova i petlji. Dodatni testovi provjeravaju ponovljene iteracije petlji i različite kombinacije akcija.

| Putanja | Redoslijed čvorova | Slučaj |
| :--- | :--- | :--- |
| P1 | 1 → 2 → 7 → 8 → 18 | Nema akcija |
| P2 | 1 → 2 → 3 → 2 → 7 → 8 → 18 | Neaktivna akcija |
| P3 | 1 → 2 → 3 → 4 → 2 → 7 → 8 → 18 | Akcija još nije počela |
| P4 | 1 → 2 → 3 → 4 → 5 → 2 → 7 → 8 → 18 | Istekla akcija |
| P5 | 1 → 2 → 7 → 9 → 10 → 12 → 13 → 17 → 18 | Neizvodiva: prazna lista aktivnih akcija uzrokuje rani povrat na čvoru 8. |
| P6 | 1 → 2 → 3 → 4 → 5 → 6 → 2 → 7 → 9 → 10 → 12 → 13 → 17 → 18 | Neizvodiva: neprazna lista aktivnih akcija zahtijeva najmanje jednu iteraciju treće petlje. |
| P7 | 1 → 2 → 3 → 4 → 5 → 6 → 2 → 7 → 9 → 10 → 12 → 13 → 14 → 16 → 13 → 17 → 18 | Globalna akcija i prazna korpa |
| P8 | 1 → 2 → 3 → 4 → 5 → 6 → 2 → 7 → 9 → 10 → 11 → 10 → 12 → 13 → 14 → 16 → 13 → 17 → 18 | Globalna akcija i jedna stavka korpe |
| P9 | 1 → 2 → 3 → 4 → 5 → 6 → 2 → 7 → 9 → 10 → 11 → 10 → 12 → 13 → 14 → 15 → 16 → 13 → 17 → 18 | Akcija za proizvod u korpi |
| P10 | 1 → 2 → 3 → 4 → 5 → 6 → 2 → 7 → 9 → 10 → 11 → 10 → 12 → 13 → 14 → 15 → 13 → 17 → 18 | Akcija za proizvod izvan korpe |

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** Ciklomatska kompleksnost 10 pokazuje da metoda ima više tačaka grananja koje treba obuhvatiti testovima. Indeks održavanja 55 ukazuje na prostor za poboljšanje čitljivosti i održavanja. Eksplicitne petlje i uslovi omogućavaju direktno praćenje toka izvršavanja i dizajniranje white-box testnih slučajeva.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `34d85fde4cfbf9fdc5993427b38424e9f29a27ea`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | `StatementCoverage_BezAkcija_VracaNulu`, `BranchCoverage_RazliciteAkcije_VracaNajveciRelevantniPopust` |
| **Branch (Decision) coverage** | Da | / | `StatementCoverage_BezAkcija_VracaNulu`, `BranchCoverage_RazliciteAkcije_VracaNajveciRelevantniPopust` |
| **Condition coverage** | Da | Provjereni pojedinačni uslovi aktivnosti i relevantnosti. | `MCDCCoverage_UsloviAktivnosti`, `MCDCCoverage_UsloviRelevantnosti` |
| **MCDC coverage** | Da | Za relevantnost je primijenjen masking MC/DC zbog short-circuit evaluacije `\|\|` i nullable ID-a proizvoda. | `MCDCCoverage_UsloviAktivnosti`, `MCDCCoverage_UsloviRelevantnosti` |
| **Loop coverage** | Da | Provjereno 0, 1, 2 i 5 iteracija gdje je izvodivo; maksimalan broj nije definisan. | `LoopCoverage_BrojIteracija` |
| **Data flow coverage** | Da | Provjereni reprezentativni tokovi od definicije do upotrebe kolekcija. | `DataFlowCoverage_PopunjeneKolekcije_VracaMaksimum`, `DataFlowCoverage_PraznaListaRelevantnih_VracaNulu` |
| **Path coverage** | Da | Provjereni izvodivi putevi baznog skupa; potpuna pokrivenost svih putanja nije moguća zbog petlji. | `PathCoverage_BazniPutevi` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

Oznake ulaza: `K` je niz ID-eva proizvoda u korpi, a `A` je niz akcija oblika `(Aktivna, početak, kraj, popust, ID proizvoda)`. Početak i kraj izraženi su u danima u odnosu na trenutno vrijeme; `G` označava globalnu akciju (`IdProizvod = null`), `T` i `F` označavaju `true` i `false`. U svim slučajevima koristi se `new Korisnik()`; izlaz je procenat popusta. P1–P10 odnose se na redoslijed čvorova iz poglavlja 1.2.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :---: | :--- |
| **TC-01** | `StatementCoverage_BezAkcija_VracaNulu` | K = []; A = [] | 0 | P1; 7 → 8 |
| **TC-02** | `BranchCoverage_RazliciteAkcije_VracaNajveciRelevantniPopust` | K = [1,2]; A = [(F,-1,1,50,G), (T,1,2,60,G), (T,-2,-1,70,G), (T,-1,1,10,G), (T,-1,1,15,1), (T,-1,1,90,3)] | 15 | 3 → 2/4; 4 → 2/5; 5 → 2/6; 7 → 9; 14 → 15/16; 15 → 13/16; 17 → 18 |
| **TC-03** | `MCDCCoverage_UsloviAktivnosti` | K = []; A = [(T,-2,2,20,G)] | 20 | P7; TTT |
| **TC-04** | `MCDCCoverage_UsloviAktivnosti` | K = []; A = [(F,-2,2,20,G)] | 0 | P2; FTT |
| **TC-05** | `MCDCCoverage_UsloviAktivnosti` | K = []; A = [(T,1,2,20,G)] | 0 | P3; TFT |
| **TC-06** | `MCDCCoverage_UsloviAktivnosti` | K = []; A = [(T,-2,-1,20,G)] | 0 | P4; TTF |
| **TC-07** | `MCDCCoverage_UsloviRelevantnosti` | K = [1]; A = [(T,-1,1,20,G)] | 20 | P8; 14 → 16 |
| **TC-08** | `MCDCCoverage_UsloviRelevantnosti` | K = [1]; A = [(T,-1,1,20,1)] | 20 | P9; 14 → 15 → 16 |
| **TC-09** | `MCDCCoverage_UsloviRelevantnosti` | K = [1]; A = [(T,-1,1,20,3)] | 0 | P10; 14 → 15 → 13 |
| **TC-10** | `LoopCoverage_BrojIteracija` | 0 akcija, 2 stavke | 0 | P1; 0 iteracija prve petlje, druge dvije nisu dosegnute |
| **TC-11** | `LoopCoverage_BrojIteracija` | 1 akcija, 0 stavki | 10 | P7; petlje: 1, 0, 1 |
| **TC-12** | `LoopCoverage_BrojIteracija` | 1 akcija, 1 stavka | 10 | P8; petlje: 1, 1, 1 |
| **TC-13** | `LoopCoverage_BrojIteracija` | 1 akcija, 2 stavke | 10 | 10 → 11 → 10 (2 puta); petlje: 1, 2, 1 |
| **TC-14** | `LoopCoverage_BrojIteracija` | 1 akcija, 5 stavki | 10 | 10 → 11 → 10 (5 puta); petlje: 1, 5, 1 |
| **TC-15** | `LoopCoverage_BrojIteracija` | 2 akcije, 2 stavke | 20 | petlje čvorova 2, 10 i 13: 2, 2, 2 iteracije |
| **TC-16** | `LoopCoverage_BrojIteracija` | 5 akcija, 2 stavke | 50 | petlje čvorova 2, 10 i 13: 5, 2, 5 iteracija |
| **TC-17** | `DataFlowCoverage_PopunjeneKolekcije_VracaMaksimum` | K = [1,1,2]; A = [(T,-1,1,10,G), (T,-1,1,25,1), (T,-1,1,90,3), (T,-1,1,15,2)] | 25 | 1 → 6 → 7/13; 9 → 11 → 15; 12 → 16 → 17 (tokovi podataka) |
| **TC-18** | `DataFlowCoverage_PraznaListaRelevantnih_VracaNulu` | K = [1]; A = [(T,-1,1,30,9)] | 0 | P10; definicija liste u 12 i upotreba u 17 bez dodavanja u 16 |
| **TC-19** | `PathCoverage_BazniPutevi` (P1) | K = []; A = [] | 0 | P1 |
| **TC-20** | `PathCoverage_BazniPutevi` (P2) | K = []; A = [(F,-2,2,20,G)] | 0 | P2 |
| **TC-21** | `PathCoverage_BazniPutevi` (P3) | K = []; A = [(T,1,2,20,G)] | 0 | P3 |
| **TC-22** | `PathCoverage_BazniPutevi` (P4) | K = []; A = [(T,-2,-1,20,G)] | 0 | P4 |
| **TC-23** | `PathCoverage_BazniPutevi` (P7) | K = []; A = [(T,-2,2,20,G)] | 20 | P7 |
| **TC-24** | `PathCoverage_BazniPutevi` (P8) | K = [1]; A = [(T,-2,2,20,G)] | 20 | P8 |
| **TC-25** | `PathCoverage_BazniPutevi` (P9) | K = [1]; A = [(T,-2,2,20,1)] | 20 | P9 |
| **TC-26** | `PathCoverage_BazniPutevi` (P10) | K = [1]; A = [(T,-2,2,20,9)] | 0 | P10 |

Kod TC-10–TC-16 sve generisane akcije su aktivne i globalne, s periodom od -1 do +1 dana i popustima 10, 20, ... do `brojAkcija × 10`, a ID-evi stavki su od 1 do `brojStavki`.

MC/DC parovi za uslove aktivnosti su TC-03/TC-04, TC-03/TC-05 i TC-03/TC-06. Uslovi koji slijede iza netačnog operanda `&&` ne evaluiraju se zbog short-circuit evaluacije. Za relevantnost se porede TC-07/TC-09 (globalnost, drugi uslov maskiran) i TC-08/TC-09 (pripadnost proizvoda korpi).

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**

![26 uspješnih white-box testnih slučajeva](dodatak_izvjestaju/AminaRustemovic/05_WhiteBoxTestovi.png)

![Pokrivenost metode – Coverlet](dodatak_izvjestaju/AminaRustemovic/06_CodeCoverage.png)

Coverlet (`XPlat Code Coverage`) za baseline metodu pokazuje `line-rate = 1` i `branch-rate = 1`, odnosno 100% pokrivenosti linija i 100% pokrivenosti grana. Vrijednosti se odnose na analiziranu metodu, ne na cijeli projekat niti na sve moguće putanje.

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** `Stopwatch` i `GC.GetAllocatedBytesForCurrentThread()` u MSTest testnoj klasi `AkcijaPopustTuningTests`, u Release konfiguraciji. Za svaki scenarij izvršeno je 100 zagrijavajućih poziva, zatim pet serija po 2.000 mjerenih poziva (ukupno 10.000); u tabeli je prikazan medijan vremena po seriji i medijan alocirane memorije po jednom pozivu. Ulazni podaci pripremljeni su izvan mjerenja: 200 stavki korpe i 1.001 akcija, u dva scenarija (M – mješovite akcije, G – globalne akcije).

Testna klasa za mjerenje dodana je u commitu `7e7ce17a6b74ffed9c5514386b51a03264b36030`. Za poređenje su korišteni rezultati završnog zajedničkog pokretanja četiri mjerenja.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `63a75c6ad54d231b0b8aa7867bb6b6f5d35144fe` | Početno stanje metode | M: 233,603 ms; G: 47,190 ms | M: 38.096 B; G: 46.312 B | 10 | 55 |
| **1. Lazy evaluacija** (`IzracunajPopustPostotak1`) | `2586b94e7f2ff18e117e1823d54230d0f512d180` | Skup ID-eva proizvoda kreira se tek kada se prvi put pojavi aktivna akcija vezana za konkretan proizvod. | M: 182,249 ms; G: 29,596 ms | M: 38.096 B; G: 33.328 B | 11 | 52 |
| **2. Spajanje petlji (loop jamming)** (`IzracunajPopustPostotak2`) | `1a4c46571200f5cdb50510a80a2253c0f90ca44a` | Filtriranje aktivnih akcija i obrada njihove relevantnosti spojeni su u jednu petlju, bez zasebne liste aktivnih akcija. | M: 174,596 ms; G: 20,906 ms | M: 21.496 B; G: 16.728 B | 9 | 55 |
| **3. Smanjenje memorijskih alokacija** (`IzracunajPopustPostotak3`) | `04aa6bf18e8c9904cb4e52ffe1ba622125167afe` | Lista relevantnih popusta i naknadni poziv `Max()` zamijenjeni su ažuriranjem najvećeg popusta tokom prolaska kroz akcije. | M: 175,213 ms; G: 9,509 ms | M: 13.016 B; G: 32 B | 13 | 53 |

**Prilozi mjerenja:** [Baseline](dodatak_izvjestaju/AminaRustemovic/07_TuningBaseline.png), [Tuning 1](dodatak_izvjestaju/AminaRustemovic/08_Tuning1Performanse.png), [Tuning 2](dodatak_izvjestaju/AminaRustemovic/11_Tuning2Performanse.png), [Tuning 3](dodatak_izvjestaju/AminaRustemovic/14_Tuning3Performanse.png).

**Code Metrics:** [Tuning 1](dodatak_izvjestaju/AminaRustemovic/10_Tuning1Metrike.png), [Tuning 2](dodatak_izvjestaju/AminaRustemovic/13_Tuning2Metrike.png), [Tuning 3](dodatak_izvjestaju/AminaRustemovic/16_Tuning3Metrike.png).

**Završno zajedničko mjerenje:** [1](dodatak_izvjestaju/AminaRustemovic/17_ZavrsnoMjerenje1.png), [2](dodatak_izvjestaju/AminaRustemovic/18_ZavrsnoMjerenje2.png), [3](dodatak_izvjestaju/AminaRustemovic/19_ZavrsnoMjerenje3.png), [4](dodatak_izvjestaju/AminaRustemovic/20_ZavrsnoMjerenje4.png).

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `04aa6bf18e8c9904cb4e52ffe1ba622125167afe`

**Kratka analiza (maksimalno 4 rečenice):** Nakon treće optimizacije, u odnosu na baseline, izmjereno vrijeme smanjeno je za približno 25,0% kod mješovitih i 79,8% kod globalnih akcija. Alocirana memorija po pozivu smanjena je za približno 65,8% odnosno 99,93%, pri čemu je druga verzija u završnom mjerenju bila neznatno brža od treće kod mješovitih akcija. Kompleksnost se mijenjala zbog dodatnog grananja za odgođeno kreiranje skupa, uklanjanja petlji i uvođenja uslova za ažuriranje maksimuma. Završna tuning verzija ima kompleksnost 13 i MI 53, što pokazuje da poboljšanje performansi ne mora istovremeno značiti poboljšanje održavanja koda.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `1c4ac62aa2e900f4be4b2d20da1bf683cf0ebbef`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Routine-Level Refactorings: *Extract a routine* (slajd 24) | Izdvojene metode `KreirajSkupProizvoda` i `OdrediMaksimum` za formiranje skupa i određivanje najvećeg popusta. |
| **2.** | Extract Boolean Function | Statement-Level Refactorings: *Move a complex boolean expression into a well-named boolean function* (slajd 21) | Provjera aktivnosti akcije izdvojena u metodu `JeAktivnaAkcija`. |
| **3.** | Rename Variable | Data-Level Refactorings: *Rename a variable with a clearer or more informative name* (slajd 18) | Varijable `sada` i `proizvodIds` preimenovane u `vrijemeObracuna` i `idProizvodaUKorpi`. |

Refaktorisana implementacija nalazi se u metodi `IzracunajPopustPostotak4`; prethodne verzije zadržane su radi poređenja.

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 13 | 6 | -7 |
| **Broj linija koda (LOC)** | 52 | 32 | -20 |
| **Indeks održavanja (MI)** | 53 | 60 | +7 |

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics – refaktoring i prethodne verzije](dodatak_izvjestaju/AminaRustemovic/23_RefaktoringMetrike.png)

Metrike u tabeli odnose se na glavnu metodu; izdvojene pomoćne metode imaju kompleksnosti 3, 2 i 4.

[Mjerenje refaktorisane verzije](dodatak_izvjestaju/AminaRustemovic/21_RefaktoringPerformanse.png) pokazuje 83,585 ms i 13.016 B za mješovite akcije, odnosno 68,646 ms i 32 B za globalne akcije. Alokacije su ostale jednake trećoj tuning verziji, a vremena su izmjerena u zasebnom pokretanju i nisu direktan dokaz ubrzanja ili usporenja.

Završna regresijska provjera svih pet verzija metode: commit `7b491edf5175e20c25c9351185c0c9b39ceba5d8`. Svih 26 testnih slučajeva uspješno je prošlo, pri čemu pomoćna metoda `ProvjeriVerzije` poredi rezultate svake izmijenjene verzije s baseline rezultatom.

![Završni regresijski testovi – 26 od 26](dodatak_izvjestaju/AminaRustemovic/24_ZavrsniRegresijskiTestovi.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** Izdvajanjem pomoćnih metoda i preimenovanjem varijabli glavna metoda postala je kraća i preglednija, uz smanjenje ciklomatske kompleksnosti sa 13 na 6 i povećanje indeksa održavanja sa 53 na 60. Dio kompleksnosti prenesen je u manje pomoćne metode, čime su pojedinačne odgovornosti jasnije razdvojene. Svih 26 završnih regresijskih testnih slučajeva potvrđuje jednakost rezultata svih pet verzija za provjerene ulaze.
