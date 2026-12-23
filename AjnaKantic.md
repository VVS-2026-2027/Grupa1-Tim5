# Izvještaj – Projektni zadatak II

**Verifikacija i validacija softvera**

Ime i prezime studenta: Ajna Kantić

Broj indeksa: 19572

Tim / Grupa: Grupa 1 – Tim 5

Analizirana metoda: `KolicinaPopustStrategija.IzracunajPopustPostotak()`

## 0. Proširenje metode

Metoda je proširena pragom od 10 komada i dodatnim popustom za najmanje tri važeće stavke i za prisutnog korisnika. Dodana je provjera za null kolekciju, a stavke s količinom manjom ili jednakom nuli se preskaču. Broje se važeće stavke, pa se isti proizvod može brojati više puta ako se pojavi u više stavki.

## 1. McCabe metrika i kontrolni graf

Početni Git commit hash (baseline)  
`03fc452458c66c39aee84d4fe3c1d7c475d22226`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručno | Code Metrics | Napomena |
| --- | --- | --- | --- |
| Ciklomatska kompleksnost V(G) | 14 | 14 | Rezultati su isti. |
| Broj linija koda (LOC) | – | 56 | Lines of Source Code za metodu. |
| Indeks održavanja (MI) | – | 50 | Vrijednost za metodu. |
| Dubina nasljeđivanja / povezivanje | – | DIT klase 1, coupling metode 4 | Coupling klase je 5. |

Za graf s 25 čvorova i 37 grana vrijedi V(G) = E − N + 2 = 37 − 25 + 2 = 14. Graf ima jednu povezanu cjelinu.

### 1.2. Kontrolni graf i Code Metrics
**Rukom nacrtan kontrolni graf (CFG)**

![Ručno nacrtan kontrolni graf](dodatak_izvjestaju/ajna_kantic/cfg_baseline.jpg)

**Screenshot IDE Code Metrics alata**

![Code Metrics](dodatak_izvjestaju/ajna_kantic/code_metrics_baseline.png)


U grafu su oznake Da i Ne ishodi odluka. Zbog petlje postoji neograničeno mnogo konkretnih putanja po broju stavki. Sljedeći zapis opisuje sve putanje pomoću ponavljanja i uslova nad zbirnom količinom q i brojem važećih stavki n. Pretpostavlja se da nema prekoračenja opsega cijelih brojeva.

* Ako su stavke null, putanja je 1 → 2 → 3 → 25.
* Za ostale ulaze početak je 1 → 2 → 4. Ponavlja se jedan od nizova 5 → 4 (null stavka), 5 → 6 → 4 (količina ≤ 0) ili 5 → 6 → 7 → 4 (pozitivna količina). Nakon petlje slijedi čvor 8.
* Ako je q = 0, slijedi 8 → 9 → 25. Ako je q > 0, nakon čvora 8 slijedi jedna od putanja u tabeli.

| q | n | Korisnik | Nastavak od čvora 8 |
| --- | --- | --- | --- |
| 1–2 | 1–2 uz n ≤ q | null | 8 → 10 → 12 → 14 → 16 → 19 → 22 → 24 → 25 |
| 1–2 | 1–2 uz n ≤ q | postoji | 8 → 10 → 12 → 14 → 16 → 19 → 20 → 22 → 24 → 25 |
| 3–4 | 1–2 | null | 8 → 10 → 12 → 14 → 15 → 16 → 19 → 22 → 24 → 25 |
| 3–4 | 1–2 | postoji | 8 → 10 → 12 → 14 → 15 → 16 → 19 → 20 → 22 → 24 → 25 |
| 3–4 | 3–4 uz n ≤ q | null | 8 → 10 → 12 → 14 → 15 → 16 → 17 → 18 → 19 → 22 → 24 → 25 |
| 3–4 | 3–4 uz n ≤ q | postoji | 8 → 10 → 12 → 14 → 15 → 16 → 17 → 18 → 19 → 20 → 22 → 24 → 25 |
| 5–9 | 1–2 | null | 8 → 10 → 12 → 13 → 16 → 19 → 22 → 24 → 25 |
| 5–9 | 1–2 | postoji | 8 → 10 → 12 → 13 → 16 → 19 → 20 → 21 → 22 → 24 → 25 |
| 5–9 | 3 ili više uz n ≤ q | null | 8 → 10 → 12 → 13 → 16 → 17 → 18 → 19 → 22 → 24 → 25 |
| 5–9 | 3 ili više uz n ≤ q | postoji | 8 → 10 → 12 → 13 → 16 → 17 → 18 → 19 → 20 → 21 → 22 → 24 → 25 |
| 10 ili više | 1–2 | null | 8 → 10 → 11 → 16 → 19 → 22 → 24 → 25 |
| 10 ili više | 1–2 | postoji | 8 → 10 → 11 → 16 → 19 → 20 → 21 → 22 → 24 → 25 |
| 10 ili više | 3 ili više uz n ≤ q | null | 8 → 10 → 11 → 16 → 17 → 18 → 19 → 22 → 24 → 25 |
| 10 ili više | 3 ili više uz n ≤ q | postoji | 8 → 10 → 11 → 16 → 17 → 18 → 19 → 20 → 21 → 22 → 24 → 25 |

Čvor 17 s ishodom Ne nije dostižan uz navedenu pretpostavku jer tri pozitivne stavke daju q ≥ 3 i osnovni popust. Čvor 23 nije dostižan jer je najveći zbir 18 + 3 + 2 = 23. Teorijske grane ostaju uključene u ručni graf i računanje kompleksnosti.


### 1.3. Diskusija kvaliteta koda

Kompleksnost metode iznosi 14, što pokazuje da metoda ima više odluka i putanja. Indeks održavanja iznosi 50. Izdvajanjem dijelova metode u pomoćne metode može se poboljšati čitljivost koda.

## 2. White-box testiranje

Git commit hash sa testovima  
`375bc4af675b358a2cd109dfe1939be26e559c40`

### 2.1. Primijenjene tehnike i pokrivenost

| Tehnika | Primjenjiva | Obrazloženje | Primjer testa |
| --- | --- | --- | --- |
| Statement coverage | Da | Provjerene su dostižne naredbe. | `IzracunajPopustPostotak_StavkeNull_Vraca0` |
| Branch coverage | Da | Provjereni su dostižni ishodi odluka. | `IzracunajPopustPostotak_PragDeset_Vraca20` |
| Condition coverage | Da | Provjereni su pojedinačni dijelovi složenih uslova. | `IzracunajPopustPostotak_NullStavka_Vraca0` |
| MC/DC | Djelimično | Neki ishodi nisu nezavisno dostižni. Ako postoje tri važeće stavke, osnovni popust je već veći od nule. | `IzracunajPopustPostotak_PragPetBezKorisnika_Vraca12` i `IzracunajPopustPostotak_PragPetSKorisnikom_Vraca14` |
| Loop coverage | Da | Provjereno je nula, jedan, dva i više prolaza. | `IzracunajPopustPostotak_PraznaLista_Vraca0`, `IzracunajPopustPostotak_DvaKomada_Vraca0` |
| Data flow coverage | Da | Prati se kako se zbir, brojač i popust mijenjaju i koriste. | `IzracunajPopustPostotak_NajveciDostizanPopust_Vraca23` |
| Path coverage | Djelimično | Broj mogućih prolaza petlje nije ograničen. Testirane su važne putanje i granice. | Testovi u tabeli 2.2 |

### 2.2. Dizajnirani testni slučajevi

U tabeli su očekivane putanje prema CFG-u iz 1.2. Brojevi u petlji se ponavljaju za svaki element. „Korisnik da“ znači da je proslijeđen objekat korisnika.

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Putanja CFG |
| --- | --- | --- | --- | --- |
| TC-01 | `IzracunajPopustPostotak_StavkeNull_Vraca0` | null, korisnik da | 0% | 1 → 2 → 3 → 25 |
| TC-02 | `IzracunajPopustPostotak_PraznaLista_Vraca0` | [], korisnik da | 0% | 1 → 2 → 4 → 8 → 9 → 25 |
| TC-03 | `IzracunajPopustPostotak_NullStavka_Vraca0` | [null], korisnik da | 0% | 1 → 2 → 4 → 5 → 4 → 8 → 9 → 25 |
| TC-04 | `IzracunajPopustPostotak_NultaKolicina_Vraca0` | [0], korisnik da | 0% | 1 → 2 → 4 → 5 → 6 → 4 → 8 → 9 → 25 |
| TC-05 | `IzracunajPopustPostotak_NegativnaKolicina_Vraca0` | [-1], korisnik da | 0% | 1 → 2 → 4 → 5 → 6 → 4 → 8 → 9 → 25 |
| TC-06 | `IzracunajPopustPostotak_JedanKomad_Vraca0` | [1], korisnik da | 0% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 16 → 19 → 20 → 22 → 24 → 25 |
| TC-07 | `IzracunajPopustPostotak_DvaKomada_Vraca0` | [1, 1], korisnik da | 0% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 16 → 19 → 20 → 22 → 24 → 25 |
| TC-08 | `IzracunajPopustPostotak_IspodPragaTri_Vraca0` | [2], korisnik da | 0% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 16 → 19 → 20 → 22 → 24 → 25 |
| TC-09 | `IzracunajPopustPostotak_PragTri_Vraca7` | [3], korisnik da | 7% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 15 → 16 → 19 → 20 → 22 → 24 → 25 |
| TC-10 | `IzracunajPopustPostotak_IspodPragaPet_Vraca7` | [4], korisnik da | 7% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 15 → 16 → 19 → 20 → 22 → 24 → 25 |
| TC-11 | `IzracunajPopustPostotak_PragPetBezKorisnika_Vraca12` | [5], korisnik ne | 12% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 13 → 16 → 19 → 22 → 24 → 25 |
| TC-12 | `IzracunajPopustPostotak_PragPetSKorisnikom_Vraca14` | [5], korisnik da | 14% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 13 → 16 → 19 → 20 → 21 → 22 → 24 → 25 |
| TC-13 | `IzracunajPopustPostotak_IspodPragaDeset_Vraca14` | [9], korisnik da | 14% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 13 → 16 → 19 → 20 → 21 → 22 → 24 → 25 |
| TC-14 | `IzracunajPopustPostotak_PragDeset_Vraca20` | [10], korisnik da | 20% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 11 → 16 → 19 → 20 → 21 → 22 → 24 → 25 |
| TC-15 | `IzracunajPopustPostotak_TriStavkeBezKorisnika_Vraca10` | [1, 1, 1], korisnik ne | 10% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 15 → 16 → 17 → 18 → 19 → 22 → 24 → 25 |
| TC-16 | `IzracunajPopustPostotak_TriStavkeSKorisnikom_Vraca17` | [2, 2, 1], korisnik da | 17% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 13 → 16 → 17 → 18 → 19 → 20 → 21 → 22 → 24 → 25 |
| TC-17 | `IzracunajPopustPostotak_NajveciDostizanPopust_Vraca23` | [4, 3, 3], korisnik da | 23% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 11 → 16 → 17 → 18 → 19 → 20 → 21 → 22 → 24 → 25 |
| TC-18 | `IzracunajPopustPostotak_MjesoviteStavke_Vraca14` | [null, 0, 2, 3], korisnik da | 14% | 1 → 2 → 4 → 5 → 4 → 5 → 6 → 4 → 5 → 6 → 7 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 13 → 16 → 19 → 20 → 21 → 22 → 24 → 25 |
| TC-19 | `IzracunajPopustPostotak_IspodPragaPetSKorisnikom_Vraca7` | [4], korisnik da | 7% | 1 → 2 → 4 → 5 → 6 → 7 → 4 → 8 → 10 → 12 → 14 → 15 → 16 → 19 → 20 → 22 → 24 → 25 |

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a**

![Uspješno izvršenih 19 white-box testova](dodatak_izvjestaju/ajna_kantic/whitebox_test_runner.png)

**Screenshot Code Coverage alata**

![Pokrivenost metode – 93,2% linija i 97,4% blokova](dodatak_izvjestaju/ajna_kantic/whitebox_code_coverage.png)

## 3. Code Tuning

Alat za mjerenje je MSTest uz Stopwatch i GC.GetAllocatedBytesForCurrentThread. Svaka verzija ima 10.000 poziva za zagrijavanje i pet krugova po 200.000 poziva. U tabeli su medijani vremena i alocirane memorije po pozivu.

### 3.1. Tehnike i rezultati mjerenja

| Faza | Git commit hash | Opis izmjene | Vrijeme | Memorija | V(G) | MI |
| --- | --- | --- | --- | --- | --- | --- |
| Baseline | `03fc452458c66c39aee84d4fe3c1d7c475d22226` | Početno stanje metode. | 0,1491 µs | 30 B | 14 | 50 |
| Tuning 1 | `56d550b3b86dcfe1bdcdee9a85ba9c881c8e0293` | Količina stavke čita se jednom i čuva u lokalnoj varijabli. | 0,1482 µs | 30 B | 14 | 49 |
| Tuning 2 | `f8927084983b09dbdbce22d4c59d1ccc5de858cf` | Niz se obrađuje pomoću for petlje, a ostale kolekcije pomoću foreach petlje. | 0,1047 µs | 16,67 B | 18 | 45 |
| Tuning 3 | `d45b3e9b9665cd0d39b0d979651df638641ab1ea` | Metoda ranije vraća rezultat za količinu manju od tri i uklanja suvišne provjere. | 0,1020 µs | 16,67 B | 16 | 46 |

Vrijeme je izraženo u µs/poziv, a memorija u B/poziv. Mjerenje koristi isti skup nizova i lista za sve verzije. Vrijednosti u tabeli su iz mjerenja svake pojedine faze, a baseline je iz prvog mjerenja.

### 3.2. Diskusija

Git commit hash sa implementiranim promjenama  
`d45b3e9b9665cd0d39b0d979651df638641ab1ea`

Prva izmjena nije smanjila alociranu memoriju. U drugoj fazi memorija je pala sa 30 na 16,67 B po pozivu, a kompleksnost je porasla zbog posebne obrade niza. Treća faza smanjila je kompleksnost sa 18 na 16 i podigla MI sa 45 na 46. Vrijeme se mijenjalo između krugova, pa malu razliku između druge i treće faze ne možemo smatrati sigurnim ubrzanjem.

## 4. Refaktoring

Finalni Git commit hash  
`2f3ad1a2bb9aabab83a4f48cc98f1a5565ce01eb`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene |
| --- | --- | --- | --- |
| 1. | Imenovane konstante | Replace a magic number with a named constant | Pragovi i iznosi popusta dobili su jasne nazive. |
| 2. | Izdvajanje metode | Extract a routine | Sabiranje stavki i određivanje osnovnog popusta izdvojeni su u pomoćne metode. |
| 3. | Uklanjanje ponavljanja | Consolidate fragments that are duplicated within different parts of a conditional | Obrada jedne stavke objedinjena je u metodi DodajVazecuStavku. |
| 4. | Preimenovanje varijable | Rename a variable with a clearer or more informative name | Brojač brojVazecihStavki opisuje šta se stvarno broji. |

### 4.2. Poređenje metrika

| Metrika | Poslije tuninga 3 | Poslije refaktoringa | Promjena |
| --- | --- | --- | --- |
| Ciklomatska kompleksnost V(G) | 16 | 6 | −10 |
| Broj linija koda (LOC) | 74 | 19 | −55 |
| Indeks održavanja (MI) | 46 | 65 | +19 |

Metrike se odnose na metode IzracunajPopustPostotak3 i IzracunajPopustPostotakRefaktorisano. Dio koda je nakon refaktoringa u pomoćnim metodama.

**Screenshot finalnog stanja Code Metrics alata:**

![Code Metrics nakon refaktoringa](dodatak_izvjestaju/ajna_kantic/code_metrics_refaktoring.png)

Medijan refaktorisane verzije bio je 0,0534 µs/poziv uz 16,67 B/poziv. Vrijeme je dosta variralo, pa ovo mjerenje ne potvrđuje pouzdano ubrzanje.

### 4.3. Zaključak o refaktoringu

Glavna metoda je kraća i lakše se čita jer su sabiranje i računanje popusta izdvojeni. Kompleksnost glavne metode pala je sa 16 na 6, a MI je porastao sa 46 na 65. Dio složenosti je prešao u pomoćne metode.
