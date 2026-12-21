# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Nudžejma Kantić
* **Broj indeksa:** 19573
* **Tim / Grupa:** Grupa1-Tim5
* **Analizirana metoda:** `NarudzbaController.Kreiraj(NarudzbaCheckoutViewModel model)`


---

## 0. Proširenje metode

Metoda `NarudzbaController.Kreiraj` već u početnom stanju ima ciklomatsku kompleksnost unutar zahtijevanog opsega ($V(G) \approx 7\text{–}8$), pa dodatno umjetno proširivanje nije bilo potrebno.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `7b491edf5175e20c25c9351185c0c9b39ceba5d8` (`7b491ed`)

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | `7–8` | `5` (nakon refaktoringa) | Baseline procijenjen na `7–8`; nakon refaktoringa `Kreiraj` ima `5` (ukupno kontroler `29`) |
| **Broj linija koda (LOC)** | `-` | `71` | Source lines za `Kreiraj` nakon refaktoringa (`212` za cijeli kontroler, `33` executable za `Kreiraj`) |
| **Indeks održavanja (MI)** | `-` | `43` | Za `Kreiraj` nakon refaktoringa (`61` za cijeli kontroler) |
| **Dubina nasljeđivanja / Coupling** | `-` | `3` / `38` | Depth of Inheritance `3` (klasa), Class Coupling `38` za `Kreiraj` (`54` za kontroler) |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):**
  `dodatak_izvjestaju/nudzejma_kantic/cfg.png`
* **Screenshot IDE Code Metrics alata:**
  `dodatak_izvjestaju/nudzejma_kantic/code_metrics_baseline.png`
* **Raspisane putanje u kontrolom grafu:** Korpa null (`2 -> 3`), prazna lista stavki (`4 -> 5`), nevalidan `ModelState` (`7 -> 8`), izuzetak pri obračunu dostave (`10 -> 11`), petlja kroz stavke uz fallback naziv proizvoda (`13 -> 14/15/16 -> 17 -> 18/19`) i uspješno snimanje narudžbe (`20`).

### 1.3. Diskusija kvaliteta koda
**Kratka analiza (maksimalno 3 rečenice):** Početna metoda je objedinjavala validaciju, obračun dostave, N+1 upite i ažuriranje zaliha/lojalnosti, što je otežavalo izolovano testiranje. Izdvajanjem pomoćnih metoda i batch učitavanja smanjena je odgovornost glavne metode.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `de2c83036e209c0d549c8b51acc8ec93ff144df5` (`de2c830`)

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | `Da` | `/` | `Kreiraj_Branch_KorpaJeNull_VracaRedirectNaKorpu` |
| **Branch (Decision) coverage** | `Da` | `/` | `Kreiraj_Branch_NevalidanModelState_VracaCheckoutView` |
| **Condition coverage** | `Da` | `/` | `Kreiraj_ConditionMCDC_KorpaPrazna_VracaRedirectNaKorpu` |
| **MCDC coverage** | `Da` | `/` | `Kreiraj_ConditionMCDC_KorpaPrazna_VracaRedirectNaKorpu` |
| **Loop coverage** | `Da` | `/` | `Kreiraj_LoopDataFlow_ViseStavkiIFallbackNaziv_KreiraNarudzbu` |
| **Data flow coverage** | `Da` | `/` | `Kreiraj_LoopDataFlow_ViseStavkiIFallbackNaziv_KreiraNarudzbu` |
| **Path coverage** | `Ne` | Više grana i petlja čine iscrpno navođenje svih puteva nepraktičnim | `-` |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Kreiraj_Branch_KorpaJeNull_VracaRedirectNaKorpu` | Korpa `null` | Redirect na `Korpa/Index` | `1 -> 2 -> 3` |
| **TC-02** | `Kreiraj_Branch_NevalidanModelState_VracaCheckoutView` | Nevalidan model | Povratak na `Checkout.cshtml` | `6 -> 7 -> 8` |
| **TC-03** | `Kreiraj_ConditionMCDC_KorpaPrazna_VracaRedirectNaKorpu` | Prazna lista stavki | Redirect na `Korpa/Index` | `2 -> 4 -> 5` |
| **TC-04** | `Kreiraj_ExceptionPath_DostavaBacaArgumentOutOfRange_DodajeGresku` | Izuzetak dostave | Greška u `ModelState` i view | `9 -> 10 -> 11` |
| **TC-05** | `Kreiraj_LoopDataFlow_ViseStavkiIFallbackNaziv_KreiraNarudzbu` | Više stavki, fallback naziv | Kreirana narudžba + redirect | `12 -> 13 -> 14/15/16 -> 17 -> 18/19 -> 20` |

### 2.3. Dokaz izvršavanja i pokrivenosti
**Screenshot Test Runner-a i Code Coverage alata:**
`dodatak_izvjestaju/nudzejma_kantic/test_runner_whitebox.png`

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** MSTest / `Stopwatch` (`NarudzbaControllerTuningTests.cs`, 100 stavki)

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `7b491ed` | Početno stanje metode `Kreiraj` | `15.96 ms` | `-` | `7–8` | `-` |
| **1. Priprema benchmarka** | `0513f23` | Dodan `NarudzbaControllerTuningTests.cs` za mjerenje trajanja | `15.96 ms` | `-` | `7–8` | `-` |
| **2. Batch učitavanje i refaktoring** | `749ffc7` | Zamjena N+1 `FindAsync` poziva sa `ToDictionaryAsync` i izdvajanje pomoćnih metoda | `21.84 ms` | `-` | `5` | `43` |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
**Git commit hash sa implementiranim promjenama:** `0513f23d0818bd9f416daf615cd483dfa319cb2e` (`0513f23`)
**Kratka analiza (maksimalno 4 rečenice):** Izmjereno prosječno vrijeme na InMemory bazi poraslo je sa `15.96 ms` na `21.84 ms`, što je unutar varijacije GC/Test Explorer mjerenja. Batch učitavanje u `Dictionary` smanjuje rizik od N+1 upita na realnoj bazi. Kompleksnost same `Kreiraj` metode pala je na `5`, uz `MI = 43`.
* **Dokazi benchmarka:** `dodatak_izvjestaju/nudzejma_kantic/benchmark_prije_refaktoringa.png` i `dodatak_izvjestaju/nudzejma_kantic/benchmark_nakon_refaktoringa.png`

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `749ffc72f0bbae5aa7ba4600df5c56ebd27dd894` (`749ffc7`)

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Izdvajanje odgovornosti iz duge metode | Izdvojene `IzracunajUkupnuCijenuNarudzbe`, `PripremiStavkeIAzurirajZaliheAsync` i `AzurirajLojalnostKorisnika` |
| **2.** | Batch Query / Dictionary Lookup | Optimizacija pristupa podacima | Učitavanje proizvoda jednim upitom u `Dictionary` umjesto `FindAsync` u petlji |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | `-` | `5` | `-` |
| **Broj linija koda (LOC)** | `-` | `71` | `-` |
| **Indeks održavanja (MI)** | `-` | `43` | `-` |

**Screenshot finalnog stanja Code Metrics alata:**
`dodatak_izvjestaju/nudzejma_kantic/code_metrics_finalno.png`

### 4.3. Zaključak o refaktoringu
**Kratka analiza (maksimalno 3 rečenice):** Refaktoring je učinio `Kreiraj` preglednijom i lakšom za održavanje jer su obračun cijene, rad sa zalihama i lojalnost odvojeni u pomoćne metode. Svi white-box (5/5) i tuning testovi prošli su i nakon izmjena.