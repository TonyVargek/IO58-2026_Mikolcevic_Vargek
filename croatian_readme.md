# 🎲 Catan 3D — Dokumentacija i vodič za razvoj Unity igre

Potpuna 3D implementacija klasične strateške društvene igre **Naseljenici Katana (Settlers of Catan)**, izrađena u **Unityju (Universal Render Pipeline - URP)** i **C#**.

---

## 📖 Sadržaj
1. [Pregled igre](#-pregled-igre)
   - [Snimke zaslona igranja](#️-snimke-zaslona-igranja)
2. [Kako pokrenuti igru](#-kako-pokrenuti-igru)
3. [Upravljanje kamerom](#-upravljanje-kamerom)
4. [Modeli, prefabi i označavanje bojama](#-modeli-prefabi-i-oznacavanje-bojama)
   - [Modeli terena i heksagonalni prefabi](#1-modeli-terena-i-prefabi-heksagonalne-plocice)
   - [Figure igrača i prilagođeni 3D modeli](#2-figure-igraca-i-prilagodeni-3d-modeli)
   - [Model razbojnika](#3-model-razbojnika)
   - [Modeli luka i pristaništa](#4-modeli-luka-i-pristanista)
   - [Interaktivni prefabi grafa i sučelje](#5-interaktivni-prefabi-grafa-i-sucelje)
5. [Vremenska crta razvoja i pregled značajki](#-vremenska-crta-razvoja-i-pregled-znacajki)
   - [Faza 1: 3D resursi i postavljanje terena](#faza-1-3d-resursi-i-postavljanje-terena)
   - [Faza 2: Generiranje ploče i topologija grafa](#faza-2-generiranje-ploce-i-topologija-grafa)
   - [Faza 3: Pravila postavljanja naselja i cesta](#faza-3-pravila-postavljanja-naselja-i-cesta)
   - [Faza 4: Sustav poteza, hotseat višeigračko i bacanje kockica](#faza-4-sustav-poteza-hotseat-viseigracko-i-bacanje-kockica)
   - [Faza 5: Upravljanje resursima i proizvodnja temeljena na kockicama](#faza-5-upravljanje-resursima-i-proizvodnja-temeljena-na-kockicama)
   - [Faza 6: Faza početnog postavljanja (Snake Draft) i početne karte](#faza-6-faza-pocetnog-postavljanja-snake-draft-i-pocetne-karte)
   - [Faza 7: Razbojnik i bacanje broja 7](#faza-7-razbojnik-i-bacanje-broja-7)
   - [Faza 8: Nadogradnja gradova i proizvodnja visoke razine](#faza-8-nadogradnja-gradova-i-proizvodnja-visoke-razine)
   - [Faza 9: Pobjednički bodovi, najduža cesta i uvjeti pobjede](#faza-9-pobjednicki-bodovi-najduza-cesta-i-uvjeti-pobjede)
   - [Faza 10: Sustav trgovine između igrača](#faza-10-sustav-trgovine-izmedu-igraca)
   - [Faza 11: Razvojne karte (Vitezovi, Gradnja ceste, Godina obilja, Monopol, Pobjednički bodovi)](#faza-11-razvojne-karte)
   - [Faza 12: 3D sustav orbitalne kamere](#faza-12-3d-sustav-orbitalne-kamere)
   - [Faza 13: Trgovina s bankom i pomorskim lukama](#faza-13-trgovina-s-bankom-i-pomorskim-lukama)
   - [Faza 14: Prilagođeni 3D modeli igrača i prefabi u bojama](#faza-14-prilagodeni-3d-modeli-igraca-i-prefabi-u-bojama)
   - [Faza 15: Prilagođeni 3D model lika razbojnika](#faza-15-prilagodeni-3d-model-lika-razbojnika)
   - [Faza 16: Visokokvalitetni 3D modeli terenskih pločica](#faza-16-visokokvalitetni-3d-modeli-terenskih-plocica)
   - [Faza 17: 3D pristaništa luka, trgovački brodovi i sustav pristajanja](#faza-17-3d-pristanista-luka-trgovacki-brodovi-i-sustav-pristajanja)
   - [Faza 18: Brzi info-panel u igri i migracija scene](#faza-18-brzi-info-panel-u-igri-i-migracija-scene)
6. [Sažetak osnovnih pravila](#-sazetak-osnovnih-pravila)
7. [Struktura projekta](#-struktura-projekta)

---

## 🌟 Pregled igre
U ovoj adaptaciji Katana, 4 igrača natječu se na modularnom heksagonalnom otoku kako bi prikupljali resurse (**drvo, ciglu, vunu, žito, rudu**), gradili naselja, nadograđivali ih u gradove, gradili ceste, trgovali s drugim igračima i bankom, igrali taktičke razvojne karte i utrkivali se do pobjedničkih bodova.

---

## 🖼️ Snimke zaslona igranja
Prikaz cijele igraće sesije, od pokretanja do pobjede.

| | |
| :---: | :---: |
| **Početni zaslon**<br>Glavni izbornik prikazan pri pokretanju igre.<br>![Početni zaslon](Screenshots/01_starting_screen.png) | **Početno postavljanje ploče**<br>Novogenerirana heksagonalna ploča tijekom faze postavljanja (Snake Draft).<br>![Početno postavljanje ploče](Screenshots/02_initial_board_setup.png) |
| **Prvo bacanje kockica**<br>Upravitelj kockica generira prvo bacanje u igri.<br>![Prvo bacanje kockica](Screenshots/03_first_dice_roll.png) | **Info zaslon**<br>Sklopivi panel s pravilima i cijenama gradnje unutar igre.<br>![Info zaslon](Screenshots/04_info_screen.png) |
| **Bacanje broja 7 — pomicanje razbojnika**<br>Pao je broj 7, pa aktivni igrač ulazi u stanje `MoveRobber`.<br>![Bacanje broja 7 - pomicanje razbojnika](Screenshots/05_last_roll_7_move_bandit.png) | **Kupljena razvojna karta**<br>Igrač kupuje kartu iz špila razvojnih karata.<br>![Kupljena razvojna karta](Screenshots/06_bought_dev_card.png) |
| **Zahtjev za trgovinu s igračem**<br>Trgovački panel koristi se za slanje ponude resursa drugom igraču.<br>![Zahtjev za trgovinu s igračem](Screenshots/07_request_player_trading.png) | **Prihvaćanje ponude za trgovinu**<br>Igrač koji prima ponudu je pregledava i prihvaća.<br>![Prihvaćanje ponude](Screenshots/08_accept_offer.png) |
| **Nevažeće postavljanje ceste**<br>Pokušaj gradnje ceste na nedozvoljenom bridu — označeno crvenom bojom.<br>![Nevažeće postavljanje ceste](Screenshots/09_invalid_building_road.png) | **Ispravno postavljanje ceste**<br>Dozvoljeni brid označen zelenom bojom, spreman za gradnju.<br>![Ispravno postavljanje ceste](Screenshots/10_valid_building_road.png) |
| **Nevažeće postavljanje naselja**<br>Naselje blokirano pravilom udaljenosti — označeno crvenom bojom.<br>![Nevažeće postavljanje naselja](Screenshots/11_invalid_building_settlement.png) | **Izgrađena najduža cesta i naselje**<br>Igrač proširuje svoju mrežu cesta i osvaja bonus za najdužu cestu.<br>![Izgradnja najduže ceste i naselja](Screenshots/12_build_longest_road_and_settlement.png) |
| **Uspješno izgrađen grad**<br>Naselje nadograđeno u grad, čime se udvostručuje prinos resursa.<br>![Izgrađen grad](Screenshots/13_valid_city_built.png) | **Povoljna trgovina u luci 3:1**<br>Korištenje generičke luke za trgovinu 3 ista resursa za 1 po izboru.<br>![Povoljna trgovina - vlasnik luke 3:1](Screenshots/14_beneficial_trade_dock_owner_3_1.png) |
| **Povoljna trgovina u luci 2:1**<br>Korištenje specifične luke za resurs za povoljnu razmjenu s bankom 2:1.<br>![Povoljna trgovina - resurs 2:1](Screenshots/15_beneficial_trade_resource_2_1.png) | **Zaslon pobjede**<br>`WinnerPanel` prikazuje pobjedničkog igrača nakon dosezanja praga pobjedničkih bodova.<br>![Zaslon pobjede](Screenshots/16_victory_screen.png) |

---

## 🚀 Kako pokrenuti igru

1. **Preduvjeti**: Unity Editor 6 / 2022+ s podrškom za Universal Render Pipeline (URP).
2. **Otvaranje projekta**: Otvorite mapu projekta u Unity Hubu.
3. **Otvaranje glavne scene**: U prozoru Project idite na `Assets/Scenes/Scene.unity` i dvaput kliknite za učitavanje.
4. **Pokretanje**: Kliknite gumb **Play** (`▶`) na vrhu Unity editora.
5. **Tijek igre**:
   - Igra automatski počinje u **fazi početnog postavljanja (Snake Draft)**.
   - Igrači naizmjenično postavljaju svoja početna 2 naselja i 2 ceste.
   - Nakon završetka postavljanja počinju standardni ciklusi poteza (Bacanje kockica ➔ Trgovina ➔ Gradnja / Kupnja karata ➔ Kraj poteza).

---

## 🎥 Upravljanje kamerom
Scena uključuje interaktivni kontroler kamere (`CameraController.cs`):

| Radnja | Kontrola |
| :--- | :--- |
| **Pomicanje kamere** | Držite **srednju tipku miša** i povucite |
| **Orbitiranje / Rotacija** | Držite **desnu tipku miša** i povucite (vodoravna orbita i vertikalni nagib 25°–89°) |
| **Zumiranje** | Kotačić miša (ograničeno između 5 i 20 jedinica) |
| **Resetiranje pogleda** | **Dvostruki desni klik** |

---

## 🎨 Modeli, prefabi i označavanje bojama

### 1. Modeli terena i prefabi (heksagonalne pločice)
Ploča sadrži prilagođene 3D low-poly mreže terena (`mountain_tile`) mapirane na vrste resursa:

| 3D model | Prefab pločice | Vrsta terena | Proizvedeni resurs | Vizual pločice / obilježja |
| :--- | :--- | :--- | :--- | :--- |
| `Catan_Forest_1m.obj` | `forest.prefab` | **Šuma** | 🌲 **Drvo** (Lumber) | Gusto zeleno crnogorično/listopadno drveće |
| `hills.obj` | `hills.prefab` | **Brežuljci** | 🧱 **Cigla** (Clay) | Terasasti crvenkasto-smeđi brežuljci gline |
| `pasture.obj` | `pasture.prefab` | **Pašnjak** | 🐑 **Vuna** (Sheep) | Bujna zelena livada i valoviti pašnjaci |
| `field.obj` | `field.prefab` | **Polja** | 🌾 **Žito** (Grain) | Zlatna izorana pšenična polja |
| `Catan_Mountain_1m.obj` | `mountain.prefab` | **Planine** | 🪨 **Ruda** (Stone) | Uzdignuti kameniti planinski vrhovi |
| `desert.obj` | `desert.prefab` | **Pustinja** | 🚫 *Nijedan* | Pusti pješčani sipar / početna pozicija razbojnika |

### 2. Figure igrača i prilagođeni 3D modeli
Igra podržava 4 hotseat igrača (`PlayerColor.cs`) s prilagođeno modeliranim 3D strukturama i prefabima specifičnima za boju:

- **Boje igrača**:
  - **Igrač 1**: Crvena (`Color.red` / `crvena`)
  - **Igrač 2**: Plava (`Color.blue` / `plava`)
  - **Igrač 3**: Bijela (`Color.white` / `bijela`)
  - **Igrač 4**: Narančasta (`new Color(1f, 0.5f, 0f)` / `narancasta`)

- **Prilagođeni 3D modeli struktura (`Assets/Prefabs/blender_models/`)**:
  - **Naselja (`selo.fbx`)**: Detaljni modeli seoskih kućica postavljeni na vrhove heksagona (Vrijednost: 1 pobjednički bod, proizvodi 1 resurs).
    - Prefabi: `selo_crvena.prefab`, `selo_plava.prefab`, `selo_bijela.prefab`, `selo_narancasta.prefab`.
  - **Gradovi (`grad.fbx`)**: Modeli utvrđenih dvoraca koji zamjenjuju naselja (Vrijednost: 2 pobjednička boda, proizvodi 2 resursa).
    - Prefabi: `grad_crvena.prefab`, `grad_plava.prefab`, `grad_bijela.prefab`, `grad_narancasta.prefab`.
  - **Ceste (`most.fbx`)**: Segmentirane drvene mostovne/cestovne strukture postavljene duž bridova heksagona.
    - Prefabi: `most_crvena.prefab`, `most_plava.prefab`, `most_bijela.prefab`, `most_narancasta.prefab`.

### 3. Model razbojnika
- **`Robber_brook.prefab` (`brook.fbx`)**: Stilizirana 3D figura lika s prilagođenim teksturama i materijalima (`body_brook`, `face_brook`, `wear_brook`, `pl_brook_cake01_diff`). Postavlja se na heksagonalne pločice kako bi blokirao resurse i krao od igrača.

### 4. Modeli luka i pristaništa
- **`Port.prefab` (`ship_7.fbx`)**: 3D trgovački brod usidren uz obalu s plutajućim 3D TextMeshPro natpisima za tečajeve razmjene.
- **`pier.prefab` (`pier.fbx`)**: 3D drveni dokovi koji izravno povezuju parove obalnih vrhova s trgovačkim brodom.

### 5. Interaktivni prefabi grafa i sučelje
- **`Vertex.prefab`**: Interaktivni čvor kuta s isticanjem pri prelasku mišem (zeleno/crveno) i detekcijom klika za gradnju naselja/grada.
- **`Edge.prefab`**: Interaktivni kolizijski brid s isticanjem pri prelasku mišem (zeleno/crveno) i detekcijom klika za gradnju cesta.
- **`InfoPanel`**: Sklopivi pregled unutar igre koji pruža pravila igre i sažetke cijena.

---

## 🛠 Vremenska crta razvoja i pregled značajki
*(Poredano prema službenoj povijesti commitova sustava Unity Version Control / Plastic SCM)*

```mermaid
timeline
    title Vremenska crta implementacije Katana
    Faza 1 : 3D FBX modeli terena i prefabi
    Faza 2 : Topologija grafa ploče (vrhovi i bridovi)
    Faza 3 : Pravila postavljanja naselja i cesta
    Faza 4 : Petlja poteza, hotseat igrači i upravitelj kockica
    Faza 5 : Dodjela resursa i proizvodni sustav
    Faza 6 : Postavljanje Snake Draft i cijene gradnje
    Faza 7 : Aktivacija razbojnika i mehanika bacanja broja 7
    Faza 8 : Nadogradnje gradova
    Faza 9 : Pobjednički bodovi i algoritam najduže ceste
    Faza 10 : Trgovina između igrača
    Faza 11 : Razvojne karte (cijeli špil i efekti)
    Faza 12 : 3D sustav orbitalne i pomične kamere
    Faza 13 : Pomorska luka i trgovina s bankom
    Faza 14 : Prilagođeni 3D modeli igrača i prefabi u bojama
    Faza 15 : Prilagođeni 3D model lika razbojnika
    Faza 16 : Visokokvalitetni 3D modeli terenskih pločica
    Faza 17 : 3D pristaništa luka, trgovački brodovi i sustav pristajanja
    Faza 18 : Sučelje brzog info-panela i migracija scene
```

---

### Faza 1: 3D resursi i postavljanje terena
- Uvezeni 3D modeli terena i izrađeni početni predlošci heksagonalne ploče.
- Izrađene prefabricirane heksagonalne pločice s integriranim TextMeshPro brojčanim žetonima i 3D kolizijama.
- Dodana pozadina oceanske ravnine za uspostavu okruženja otoka.

---

### Faza 2: Generiranje ploče i topologija grafa
- **Generiranje aksijalne heksagonalne mreže (`HexBoard.cs`)**:
  - Raspoređuje 19 heksagonalnih pločica u raspored radijusa 2 koristeći mapiranje aksijalnih koordinata:
    $$\text{World } X = \text{width} \cdot (q + 0.5 \cdot r)$$
    $$\text{World } Z = \text{height} \cdot 0.75 \cdot r$$
  - Fiksni sastav pločica promiješan na početku: 4 šume, 4 pašnjaka, 4 polja, 3 brežuljka, 3 planine, 1 pustinja.
  - Brojčani žetoni promiješani i postavljeni na sve pločice osim pustinje: `[2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12]`.
- **Topološka mreža grafa (`BoardGraph.cs`)**:
  - Procjenjuje 6 kutova svake heksagonalne pločice.
  - Koristi zaokružene hashove koordinata (`Vector3Int` s preciznošću od milimetra) za spajanje preklapajućih kutova u **54 jedinstvene instance `HexVertex`** i **72 jedinstvene instance `HexEdge`**.
  - Unakrsno povezuje susjedne pločice, susjedne vrhove i povezane bridove.

---

### Faza 3: Pravila postavljanja naselja i cesta
- **Interaktivni sustav prelaska mišem i klika**:
  - `HexVertex.cs` i `HexEdge.cs` upravljaju prelaskom mišem i odabirom.
  - Ističe **zeleno** ako je valjano, **crveno** ako nije, i bljeska crveno pri pokušaju nedozvoljene radnje.
- **Provedba pravila udaljenosti**:
  - Naselje se može izgraditi samo ako **nijedan** od izravno susjednih vrhova ne sadrži naselje ili grad.
- **Provjera povezanosti**:
  - Tijekom uobičajenih poteza, naselja i ceste moraju biti povezani s postojećom mrežom cesta igrača.

---

### Faza 4: Sustav poteza, hotseat višeigračko i bacanje kockica
- **Stanje igrača i upravljanje potezima (`GameManager.cs`)**:
  - Upravlja s 4 lokalna igrača (`Player 1` do `Player 4`).
  - Implementira stroj stanja (`TurnState`): `InitialSettlement` ➔ `InitialRoad` ➔ `WaitingForRoll` ➔ `Building` ➔ `Trading` ➔ `MoveRobber` ➔ `ChoosingVictim` ➔ `RoadBuilding`.
- **Sustav kockica (`DiceManager.cs`)**:
  - Baca dvije šesterostrane kockice ($1\text{--}6 + 1\text{--}6 = 2\text{--}12$).
  - Provodi pravilo 1 bacanja po potezu prije ulaska u faze trgovine i gradnje.

---

### Faza 5: Upravljanje resursima i proizvodnja temeljena na kockicama
- **Proizvodni sustav (`ResourceManager.cs`)**:
  - Kada padne broj ($2\text{--}6, 8\text{--}12$), sustav pretražuje sve pločice koje odgovaraju tom broju.
  - Ako pločica **nije blokirana razbojnikom**, sva naselja na susjednim vrhovima primaju **1 resurs**, a gradovi primaju **2 resursa** te vrste pločice.

---

### Faza 6: Faza početnog postavljanja (Snake Draft) i početne karte
- **Redoslijed Snake Draft**:
  1. **Krug 1 (naprijed)**: Igrač 1 ➔ Igrač 2 ➔ Igrač 3 ➔ Igrač 4 (1 naselje + 1 povezana cesta).
  2. **Krug 2 (unatrag)**: Igrač 4 ➔ Igrač 3 ➔ Igrač 2 ➔ Igrač 1 (1 naselje + 1 povezana cesta).
- **Početni resursi**:
  - Odmah nakon postavljanja svog **drugog naselja** u krugu 2, igrač prima 1 početnu kartu resursa za svaku susjednu heksagonalnu pločicu koja nije pustinja (`GiveStartingResources`).
- **Standardne cijene gradnje**:
  | Stavka | Drvo | Cigla | Vuna | Žito | Ruda |
  | :--- | :---: | :---: | :---: | :---: | :---: |
  | **Cesta** | 1 | 1 | - | - | - |
  | **Naselje** | 1 | 1 | 1 | 1 | - |
  | **Nadogradnja u grad** | - | - | - | 2 | 3 |
  | **Razvojna karta** | - | - | 1 | 1 | 1 |

---

### Faza 7: Razbojnik i bacanje broja 7
- **Inicijalizacija razbojnika**: Počinje na pustinjskoj pločici.
- **Okidač bacanja broja 7**:
  - Nikakvi resursi se ne proizvode pri bacanju 7.
  - Aktivira `TurnState.MoveRobber`.
- **Premještanje razbojnika**:
  - Trenutni igrač klikne bilo koju heksagonalnu pločicu kako bi postavio razbojnika.
  - Pločica se označava kao `hasRobber = true`, onemogućujući sve buduće isplate resursa s te pločice dok se razbojnik ne pomakne.
- **Odabir žrtve i pljačka**:
  - Sustav identificira sve protivnike s resursima koji posjeduju naselja/gradove uz novu pločicu razbojnika.
  - Ako je 0 žrtava: prelazi u fazu gradnje.
  - Ako je 1 žrtva: automatski krade 1 nasumični resurs od nje.
  - Ako ima više žrtava: otvara `VictimSelectionPanel` kako bi igrač odabrao metu.

---

### Faza 8: Nadogradnja gradova i proizvodnja visoke razine
- **Mehanika nadogradnje grada (`Settlement.UpgradeToCity()`)**:
  - Igrači kliknu svoje postojeće naselje tijekom `TurnState.Building`.
  - Cijena: **3 rude + 2 žita**.
  - Zamjenjuje model naselja odgovarajućim prefabom grada igrača (`grad_*`).
  - Povećava vrijednost pobjedničkih bodova s 1 na **2 boda**.
  - Nadograđuje prinos žetve s 1 na **2 resursa po bacanju**.

---

### Faza 9: Pobjednički bodovi, najduža cesta i uvjeti pobjede
- **Sastav pobjedničkih bodova**:
  $$\text{Ukupno bodova} = \text{Naselja (1 svako)} + \text{Gradovi (2 svaki)} + \text{Najduža cesta (2)} + \text{Najveća vojska (2)} + \text{Razvojne karte s bodovima (1 svaka)}$$
- **Algoritam najduže ceste (`LongestRoadManager.cs`)**:
  - Koristi rekurzivno pretraživanje grafa u dubinu (DFS) po mreži cesta igrača.
  - Potrebno je minimalno 5 uzastopnih segmenata ceste za kvalifikaciju.
  - Protivnička naselja na presječnim vrhovima prekidaju kontinuitet ceste.
  - Dodjeljuje **2 pobjednička boda** vlasniku; dinamički se prenosi ako protivnik uspostavi strogo dužu cestu.
- **Uvjet pobjede i ponovna igra**:
  - `CheckForWinner()` provjerava je li neki igrač dosegnuo prag pobjede (trenutno postavljen na 3 boda za testiranje / proširiv na standardnih 10 bodova).
  - Aktivira `WinnerPanel` i nudi gumb `Replay` za resetiranje i ponovno generiranje ploče.

---

### Faza 10: Sustav trgovine između igrača
- **Tijek trgovine (`TradePanelUI.cs`, `TradeOfferPanelUI.cs`)**:
  1. Aktivni igrač otvara trgovački panel.
  2. Odabire resurse za **davanje** i resurse za **primanje** (pomoću gumba za povećanje/smanjenje).
  3. Objavljuje `TradeOffer`.
  4. Drugi igrači vide prozor s ponudom s opcijama **Prihvati** i **Odbij**.
  5. Igra provjerava zalihe na obje strane i izvršava atomarni prijenos.

---

### Faza 11: Razvojne karte
Nasumični špil od 25 karata (`DevelopmentCardDeck.cs`):

| Vrsta karte | Broj u špilu | Funkcionalnost |
| :--- | :---: | :--- |
| **Vitez** | 14 | Pomiče razbojnika, aktivira krađu i povećava `KnightsPlayed`. Prvi igrač koji odigra 3 viteza osvaja **Najveću vojsku** (2 boda). |
| **Pobjednički bod** | 5 | Odmah dodjeljuje **+1 trajni pobjednički bod**. |
| **Gradnja ceste** | 2 | Aktivira `TurnState.RoadBuilding`, omogućujući igraču postavljanje **2 besplatne ceste** bez troška resursa. |
| **Godina obilja** | 2 | Otvara `YearOfPlentyPanelUI` za odabir **bilo koja 2 besplatna resursa** iz banke. |
| **Monopol** | 2 | Otvara `MonopolyPanelUI` za imenovanje 1 vrste resursa; **svi ostali igrači moraju predati sve karte** tog resursa vama. |

*Ograničenje pravila: Igrači smiju odigrati samo 1 razvojnu kartu po potezu i ne mogu odigrati karte kupljene tijekom istog poteza.*

---

### Faza 12: 3D sustav orbitalne kamere
- Glatko upravljanje kamerom mišem s ograničenjem granica:
  - Povlačenje srednjim klikom: pomicanje po ploči ($X, Z \in [-12, 12]$).
  - Povlačenje desnim klikom: orbitiranje po azimutu i elevaciji ($25^\circ\text{--}89^\circ$).
  - Kotačić miša: udaljenost zumiranja ($5\text{--}20$ jedinica).
  - Dvostruki desni klik: trenutačno glatko vraćanje na zadani pregled.

---

### Faza 13: Trgovina s bankom i pomorskim lukama
- **Sustav luka (`BoardGraph.AssignPorts()`)**:
  - 9 fiksnih obalnih luka dodijeljenih parovima obalnih vrhova:
    - **4 generičke luke 3:1**: Trgovina bilo koja 3 ista resursa za 1 po izboru.
    - **5 specifičnih luka 2:1**: Trgovina 2 drva, 2 cigle, 2 vune, 2 žita ili 2 rude za 1 po izboru.
- **Pristup luci**:
  - Gradnja naselja na vrhu s lukom otključava tečaj razmjene te luke za igrača.
- **Sučelje trgovine s bankom (`BankTradePanelUI.cs`)**:
  - Dinamički izračunava najbolji dostupni tečaj razmjene igrača:
    - **2:1** ako posjeduje odgovarajuću specifičnu luku.
    - **3:1** ako posjeduje generičku luku 3:1.
    - **4:1** zadani tečaj razmjene s bankom.

---

### Faza 14: Prilagođeni 3D modeli igrača i prefabi u bojama
- Zamijenjeni osnovni primitivi prilagođenim low-poly 3D modelima izrađenima u Blenderu:
  - **Naselje (`selo.fbx`)**: Jedinstvena struktura kuće/sela.
  - **Grad (`grad.fbx`)**: Utvrda visoke razine s više kula.
  - **Cesta (`most.fbx`)**: Strukturirani kameno-drveni segment mosta.
- Izrađena četiri različita prefaba u bojama po vrsti figure (`_crvena`, `_plava`, `_bijela`, `_narancasta` u `Assets/Prefabs/blender_prefabs/`):
  - `Settlements/selo_*.prefab`
  - `Cities/grad_*.prefab`
  - `Roads/most_*.prefab`
- Ažurirani `HexVertex.cs`, `HexEdge.cs` i `Settlement.cs` s izravnim serijaliziranim mapiranjima prefaba za svaku boju igrača.

---

### Faza 15: Prilagođeni 3D model lika razbojnika
- Integriran potpuni 3D model lika (`Robber_brook.prefab` iz `brook.fbx`).
- Konfigurirane teksture i materijali s više podmreža (`body_brook`, `face_brook`, `hair_brook`, `met_brook`, `parts_brook`, `wear_brook`).
- Prilagođena skala, orijentacija i vertikalni pomak na heksagonalnim pločicama tijekom postavljanja na ploču i premještanja razbojnika.

---

### Faza 16: Visokokvalitetni 3D modeli terenskih pločica
- Nadograđene terenske pločice namjenskim 3D modeliranim heksagonalnim mrežama (`Assets/Prefabs/blender_models/mountain_tile/`):
  - `Catan_Forest_1m.obj` ➔ `forest.prefab`
  - `hills.obj` ➔ `hills.prefab`
  - `pasture.obj` ➔ `pasture.prefab`
  - `field.obj` ➔ `field.prefab`
  - `Catan_Mountain_1m.obj` ➔ `mountain.prefab`
  - `desert.obj` ➔ `desert.prefab`
- Integrirane kolizije pločica, nosači brojčanih žetona i veze resursa u `HexBoard.cs`.

---

### Faza 17: 3D pristaništa luka, trgovački brodovi i sustav pristajanja
- Zamijenjene ravne oznake luka dinamičkim 3D pomorskim sustavom luka (`PortView.cs`):
  - **Trgovački brodovi (`Port.prefab` / `ship_7.fbx`)**: Usidreni u dubokoj vodi okrenuti od centra otoka, prikazuju plutajuće 3D TextMeshPro natpise za tečajeve luke (`3:1`, `2:1 🌲`, `2:1 🧱`, itd.).
  - **Pristanišni dokovi (`pier.prefab` / `pier.fbx`)**: Dinamički instancirani drveni mostovi koji povezuju svaki od dva obalna vrha izravno s brodom na otvorenom moru.
  - Konfigurirana matematika orijentacije (`Quaternion.LookRotation`) za poravnanje dokova i vektore pristajanja broda.

---

### Faza 18: Brzi info-panel u igri i migracija scene
- **Brzi info-panel (`InfoPanel.cs`)**:
  - Dodan sklopivi referentni prozor unutar igre koji igračima omogućuje brzu provjeru faza poteza, recepata gradnje i pravila trgovine bez napuštanja partije.
- **Migracija scene i čišćenje**:
  - Promovirana i konfigurirana jedinstvena glavna scena na `Assets/Scenes/Scene.unity`.
  - Ažurirane postavke izgradnje (`EditorBuildSettings.asset`) i uklonjeni zastarjeli privremeni resursi.

---

## 📜 Sažetak osnovnih pravila

```
+---------------------------------------------------------------+
|                    SAŽETAK CIKLUSA POTEZA                     |
+---------------------------------------------------------------+
| 1. BACANJE KOCKICA                                             |
|    - Pao broj 2-12 (osim 7): sve odgovarajuće pločice          |
|      proizvode resurse.                                        |
|    - Pao broj 7: pomakni razbojnika, blokiraj pločicu,          |
|      ukradi 1 kartu.                                           |
|                                                               |
| 2. FAZA TRGOVINE                                               |
|    - Trgovina s igračima (predlaganje ponuda, pregovaranje).   |
|    - Trgovina s bankom (zadano 4:1, generičko 3:1,             |
|      specifično 2:1).                                          |
|                                                               |
| 3. FAZA GRADNJE / KUPNJE                                       |
|    - Cesta (1 drvo, 1 cigla)                                   |
|    - Naselje (1 drvo, 1 cigla, 1 vuna, 1 žito)                 |
|    - Nadogradnja u grad (3 rude, 2 žita)                       |
|    - Razvojna karta (1 vuna, 1 žito, 1 ruda)                   |
|                                                               |
| 4. KRAJ POTEZA                                                 |
|    - Potez prelazi u smjeru kazaljke na satu na sljedećeg      |
|      igrača.                                                   |
+---------------------------------------------------------------+
```

---

## 📂 Struktura projekta

```
Assets/
├── Prefabs/
│   ├── blender_models/         # Izvorni 3D FBX/OBJ resursi i teksture
│   │   ├── mountain_tile/      # Šuma, brežuljci, pašnjak, polje, planina, pustinja
│   │   ├── Port_plank/         # Model i teksture drvenog doka pristaništa
│   │   ├── Port_ship/          # Model i teksture trgovačkog broda
│   │   ├── Robber_brook/       # Model i teksture lika razbojnika
│   │   ├── grad.fbx            # Mreža strukture grada
│   │   ├── most.fbx            # Mreža strukture ceste/mosta
│   │   └── selo.fbx            # Mreža strukture naselja
│   ├── blender_prefabs/        # Konfigurirani prefabi za igru
│   │   ├── Cities/             # Prefabi gradova označeni bojom (crvena, plava, bijela, narančasta)
│   │   ├── Roads/               # Prefabi cesta označeni bojom (crvena, plava, bijela, narančasta)
│   │   ├── Settlements/        # Prefabi naselja označeni bojom (crvena, plava, bijela, narančasta)
│   │   ├── Tile_prefabs/       # 3D prefabi heksagonalnih pločica s kolizijama i TMP žetonima
│   │   ├── Materials_Colors/   # Materijali boja igrača
│   │   ├── pier.prefab         # Obalni pristanišni dok
│   │   ├── Port.prefab         # Obalni trgovački brod s PortView
│   │   └── Robber_brook.prefab # 3D prefab lika razbojnika
│   ├── DevelopmentCardButton.prefab
│   ├── Edge.prefab             # Interaktivni brid za postavljanje ceste
│   ├── PlayerOffer.prefab      # Prefab retka sučelja za ponude trgovine
│   ├── TradePlayerButton.prefab
│   ├── Vertex.prefab           # Interaktivni vrh za postavljanje naselja
│   └── VictimButton.prefab     # Gumb sučelja za odabir žrtve razbojnika
├── Scenes/
│   └── Scene.unity             # Glavna igriva scena Katana
└── Scripts/
    ├── Board/                  # Generiranje ploče, topologija grafa, kamera, upravitelj igre, sučelje
    │   ├── BankTradePanelUI.cs
    │   ├── BoardGraph.cs
    │   ├── CameraController.cs
    │   ├── DevelopmentCardDeck.cs
    │   ├── DevelopmentCardUI.cs
    │   ├── DiceManager.cs
    │   ├── GameManager.cs
    │   ├── GameUI.cs
    │   ├── HexBoard.cs
    │   ├── HexEdge.cs
    │   ├── HexTile.cs
    │   ├── HexVertex.cs
    │   ├── InfoPanel.cs
    │   ├── LongestRoadManager.cs
    │   ├── MonopolyPanelUI.cs
    │   ├── Player.cs
    │   ├── PlayerOfferUI.cs
    │   ├── PortView.cs
    │   ├── ResourceManager.cs
    │   ├── Road.cs
    │   ├── Settlement.cs
    │   ├── TerrainExtensions.cs
    │   ├── TradeOffer.cs
    │   ├── TradeOfferPanelUI.cs
    │   ├── TradePanelUI.cs
    │   ├── TradingUI.cs
    │   └── YearOfPlentyPanelUI.cs
    └── Data/                   # Enumeracije i podatkovni modeli (ResourceType, PlayerColor, PortType, TurnState, itd.)
```
