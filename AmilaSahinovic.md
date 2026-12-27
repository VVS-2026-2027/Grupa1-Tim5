# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Amila Sahinovic
* **Broj indeksa:** 19737
* **Tim / Grupa:** Tim 5 - Grupa 1
* **Analizirana metoda:** `LojalnostPopustStrategija.IzracunajPopustPostotak()`

---

## 0. Proširenje metode

Originalna metoda imala je ciklomatsku kompleksnost 6, zbog čega je bilo potrebno izvršiti njeno proširenje. Složeni uslovi zamijenjeni su pojedinačnim uslovima, uvedena je lista nivoa popusta i foreach petlja za pronalazak najvišeg nivoa. Nakon proširenja ciklomatska kompleksnost iznosi 7, pri čemu je zadržana funkcionalnost originalne metode.

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `eb84dda`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 7 | 7 | Identično |
| **Broj linija koda (LOC)** | - | 24 | - |
| **Indeks održavanja (MI)** | - | 60 | - |
| **Dubina nasljeđivanja / Coupling** | - | 6 (Coupling) | - |

Ručni proračun: V(G) = 7 (broj regija); V(G) = 22 − 17 + 2 = 7; V(G) = 6 + 1 = 7.

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**
  ![Kontrolni graf](dodatak_izvjestaju/Amila_Sahinovic/kontrolni-graf.jpeg)
* **Screenshot IDE Code Metrics alata:**

  ![IDE Code Metrics](dodatak_izvjestaju/Amila_Sahinovic/01_metrike-prosirena.png)
* **Raspisane putanje u kontrolom grafu:**

  - P01: 1 → 2 → 3 → 5 → 7 → 9 → 11 → 13 → 14 → 16 → 17
  - P02: 1 → 2 → 3 → 5 → 7 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 16 → 17
  - P03: 1 → 2 → 3 → 5 → 7 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P04: 1 → 2 → 3 → 4 → 5 → 7 → 9 → 11 → 13 → 14 → 15 → 14 → 16 → 17
  - P05: 1 → 2 → 3 → 4 → 5 → 7 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P06: 1 → 2 → 3 → 4 → 5 → 7 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P07: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 9 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P08: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P09: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P10: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P11: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17
  - P12: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17

### 1.3. Diskusija kvaliteta koda

**Kratka analiza:** Ciklomatska kompleksnost 7 ukazuje na umjerenu složenost metode. Indeks održavanja 60 pokazuje da je kod dovoljno održiv, ali postoji prostor za poboljšanje. Za temeljito testiranje metode potrebno je obuhvatiti sva grananja i različite brojeve iteracija petlje.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `a58df3d`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | / | `Lojalnost_SviPragovi_VracaPetnaest` |
| **Branch (Decision) coverage** | Da | / | `Lojalnost_IspodPragova_VracaNulu`, `Lojalnost_SviPragovi_VracaPetnaest` |
| **Condition coverage** | Da | / | `Lojalnost_IspodPragova_VracaNulu`, `Lojalnost_DvijeStotineBodova_VracaDeset`, `Lojalnost_DvijeNarudzbe_VracaPet`, `Lojalnost_BodoviIzmedjuPragova_VracaDeset`, `Lojalnost_BodoviNaGornjojGranici_VracaPetnaest`, `Lojalnost_PetNarudzbi_VracaDeset`, `Lojalnost_DesetNarudzbi_VracaPetnaest` |
| **MCDC coverage** | Ne | Nema složenih logičkih uslova. | / |
| **Loop coverage** | Da | / | `Lojalnost_IspodPragova_VracaNulu`, `Lojalnost_DvijeNarudzbe_VracaPet`, `Lojalnost_PetNarudzbi_VracaDeset`, `Lojalnost_DesetNarudzbi_VracaPetnaest`, `Lojalnost_BodoviNadmasujuNarudzbe_VracaPetnaest`, `Lojalnost_SviPragovi_VracaPetnaest` |
| **Data flow coverage** | Da | / | `Lojalnost_PetStotinaBodova_VracaPetnaest`, `Lojalnost_JednakiNivoi_VracaDeset`, `Lojalnost_NiziNivoNaKraju_VracaPetnaest` |
| **Path coverage** | Da | / | Sve testne metode TC-01 – TC-12 (tabela 2.2.) |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | `Lojalnost_IspodPragova_VracaNulu` | Narudžbe = 1, Bodovi = 199 | 0% | P01: 1 → 2 → 3 → 5 → 7 → 9 → 11 → 13 → 14 → 16 → 17 |
| **TC-02** | `Lojalnost_DvijeStotineBodova_VracaDeset` | Narudžbe = 1, Bodovi = 200 | 10% | P02: 1 → 2 → 3 → 5 → 7 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 16 → 17 |
| **TC-03** | `Lojalnost_PetStotinaBodova_VracaPetnaest` | Narudžbe = 1, Bodovi = 500 | 15% | P03: 1 → 2 → 3 → 5 → 7 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-04** | `Lojalnost_DvijeNarudzbe_VracaPet` | Narudžbe = 2, Bodovi = 199 | 5% | P04: 1 → 2 → 3 → 4 → 5 → 7 → 9 → 11 → 13 → 14 → 15 → 14 → 16 → 17 |
| **TC-05** | `Lojalnost_BodoviIzmedjuPragova_VracaDeset` | Narudžbe = 4, Bodovi = 499 | 10% | P05: 1 → 2 → 3 → 4 → 5 → 7 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-06** | `Lojalnost_BodoviNaGornjojGranici_VracaPetnaest` | Narudžbe = 4, Bodovi = 500 | 15% | P06: 1 → 2 → 3 → 4 → 5 → 7 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-07** | `Lojalnost_PetNarudzbi_VracaDeset` | Narudžbe = 5, Bodovi = 199 | 10% | P07: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 9 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-08** | `Lojalnost_JednakiNivoi_VracaDeset` | Narudžbe = 9, Bodovi = 200 | 10% | P08: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-09** | `Lojalnost_BodoviNadmasujuNarudzbe_VracaPetnaest` | Narudžbe = 9, Bodovi = 500 | 15% | P09: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-10** | `Lojalnost_DesetNarudzbi_VracaPetnaest` | Narudžbe = 10, Bodovi = 199 | 15% | P10: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-11** | `Lojalnost_NiziNivoNaKraju_VracaPetnaest` | Narudžbe = 10, Bodovi = 200 | 15% | P11: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |
| **TC-12** | `Lojalnost_SviPragovi_VracaPetnaest` | Narudžbe = 10, Bodovi = 500 | 15% | P12: 1 → 2 → 3 → 4 → 5 → 6 → 7 → 8 → 9 → 10 → 11 → 12 → 13 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 15 → 14 → 16 → 17 |

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a:**

![White Box testovi](dodatak_izvjestaju/Amila_Sahinovic/02-whitebox-testovi.png)

**Pokrivenost uslova (Condition Coverage):**

![Condition Coverage](dodatak_izvjestaju/Amila_Sahinovic/02_code-coverage.png)

**Screenshot Code Coverage alata (finalno stanje):**

![Code Coverage](dodatak_izvjestaju/Amila_Sahinovic/02-visual-studio-coverage.png)

Svih 12 White Box testova uspješno je izvršeno. Prikazana pokrivenost uslova iznosi 100%, a u finalnom stanju pokrivenost linija i blokova klase LojalnostPopustStrategija iznosi 100%.

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** Stopwatch za mjerenje vremena izvršavanja i GC.GetAllocatedBytesForCurrentThread() za mjerenje alocirane memorije. Za svaku verziju metode izvršeno je 10.000 iteracija zagrijavanja i 1.000.000 iteracija mjerenja.

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja (ms) | Alocirana memorija (B) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `eb84dda` | Početno stanje metode | 72,5072 | 128000000 | 7 | 60 |
| **1. Eliminacija dijelova izraza** | `bba3472` | Broj narudžbi i bodovi pohranjeni su u lokalne varijable kako bi se izbjegao ponovljeni pristup atributima objekta. | 66,7912 | 128000000 | 7 | 59 |
| **2. Prekid provjere u petlji** | `27208ee` | Petlja se prekida čim se dostigne najviši mogući nivo popusta. | 50,5917 | 128000000 | 8 | 57 |
| **3. Lazy evaluacija** | `51276b4` | Metoda odmah vraća nulu ako nije ispunjen nijedan minimalni prag za ostvarivanje popusta. | 39,6693 | 128000000 | 10 | 56 |

Prikazana vremena predstavljaju prosjek šest mjerenja, pri čemu je svako mjerenje obuhvatilo 1.000.000 iteracija za korisnika sa 10 narudžbi i 500 bodova.

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `51276b4`

**Kratka analiza:** Primjenom tuning tehnika prosječno izmjereno vrijeme izvršavanja smanjeno je sa 72,51 ms na 39,67 ms, dok je količina alocirane memorije ostala ista. Ciklomatska kompleksnost povećala se sa 7 na 10 zbog uvođenja dodatnih uslova za prekid petlje i rani povratak iz metode. Indeks održavanja smanjio se sa 60 na 56 zbog povećanja složenosti i broja linija koda. Rezultati konkretnog mjerenja pokazuju poboljšanje performansi uz nešto složeniji i teže održiv kod.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `5b32f21`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Preduga metoda | Logika određivanja nivoa popusta izdvojena je u pomoćne metode `NivoPoNarudzbama` i `NivoPoBodovima`. |
| **2.** | Replace Magic Number | Magični brojevi | Uvedene su konstante `PostotakPoNivou` i `NajvisiNivo`. |
| **3.** | Substitute Algorithm | Nepotrebna složenost koda | Uklonjene su lista i petlja, a najviši nivo popusta određuje se direktnim poređenjem nivoa pomoću `Math.Max`. |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 10 | 2 | -8 |
| **Broj linija koda (LOC)** | 41 | 14 | -27 |
| **Indeks održavanja (MI)** | 56 | 72 | +16 |

Poređenje se odnosi na glavne metode, bez izdvojenih pomoćnih metoda.

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics nakon refaktoringa](dodatak_izvjestaju/Amila_Sahinovic/03-Screenshot%20finalnog%20stanja%20Code%20Metrics%20alata.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza:** Refaktoringom je poboljšana čitljivost koda izdvajanjem pomoćnih metoda, uvođenjem konstanti i uklanjanjem nepotrebne liste i petlje. Ciklomatska kompleksnost glavne metode smanjena je sa 10 na 2, broj linija koda sa 41 na 14, dok je indeks održavanja povećan sa 56 na 72. Uspješnim izvršavanjem svih 72 testa potvrđeno je očuvanje funkcionalnosti za testirane slučajeve.
