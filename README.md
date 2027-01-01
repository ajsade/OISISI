# Sajam knjiga

Desktop aplikacija za referenta sajma knjiga. (C#, MVC, WPF)
Projekat iz predmeta Osnovi informacionih sistema i softverskog inzenjerstva.

## Struktura projekta
- `Core` - modeli, servisi, DAO, interfejsi, Observer i pomocne klase (zajednicko)
- `ConsoleClient` - konzolni klijent
- `WpfClient` - graficki klijent (WPF)
  - `Controllers` - kontroleri (rade sa pravim objektima modela)
  - `DTO` - klase koje koristi samo graficki sloj (`PosetilacDTO`, `AutorDTO`, `KnjigaDTO`)
  - `Views` - tabovi (`PosetiociView`, `AutoriView`, `KnjigeView`), prikaz izdavaca (`IzdavaciView`),
    dijalozi za dodavanje i izmjenu i dodatni prozori (posetioci autora, poredjenje posetilaca)
  - `Localization` - lokalizacija (`TranslationSource`, `Resources.resx` za srpski, `Resources.en-US.resx` za engleski)

## Model podataka

- Svaki entitet (`Posetilac`, `Autor`, `Knjiga`, `Kupovina`, `Izdavac`) ima `int Id` kao kljuc.
  Sifra izdavaca i ISBN knjige su obicni atributi, a njihova jedinstvenost se provjerava u servisu.
- Entiteti su medjusobno povezani pravim objektima, a ne ID-jevima:
  - `Posetilac`: lista kupovina (`List<Kupovina>`) i lista zelja (`List<Knjiga>`)
  - `Kupovina`: `Posetilac` i `Knjiga`
  - `Knjiga`: autori (`List<Autor>`), `Izdavac`, posetioci koji su je kupili i posetioci koji je imaju na listi zelja
  - `Autor`: lista knjiga (`List<Knjiga>`)
  - `Izdavac`: sef (`Autor`), knjige (`List<Knjiga>`); spisak autora se racuna iz knjiga izdavaca
- U tekstualnim fajlovima se cuvaju samo `Id`-jevi veza. Svaka veza se cuva na jednoj strani
  (kupovina pamti posetioca i knjigu, knjiga pamti autore i izdavaca, posetilac pamti listu zelja),
  a suprotna strana se sastavlja pri ucitavanju.
- Pri pokretanju programa klasa `Povezivac` jednom zamijeni ID-jeve pravim objektima.

## Graficki klijent (KT2)

- **MVC**: tabovi i dijalozi (View) razgovaraju samo sa kontrolerima, kontroleri sa servisima, a servisi sa DAO klasama.
  Kontroleri primaju i vracaju prave objekte modela, a DTO klase postoje samo u grafickom sloju.
- **Observer**: `Subject` i `IObserver` (`Core/Observer`). DAO klase obavjestavaju prijavljene prozore nakon
  dodavanja, izmjene i brisanja, pa se tabele osvjezavaju same.
- **DTO i validacija**: DTO klase implementiraju `INotifyPropertyChanged` i `IDataErrorInfo`.
  Dijalozi prikazuju gresku ispod polja, a dugme "Potvrdi" je aktivno samo kad je unos ispravan.
- **Glavni prozor**: meni (File, Edit, Help) sa ikonicama i akceleratorima (`Komande.cs`), toolbar, tabovi
  Posetioci, Autori i Knjige i status bar (datum, vrijeme, naziv aplikacije, naziv otvorenog taba).
- Dodavanje, izmjena i brisanje rade preko toolbara, menija i precica.
  Brisanje se potvrdjuje dijalogom (Da/Ne).

Preuzeti dijelovi koda (Observer, DTO sa validacijom, kontroleri, prozori) rade se po uzoru na primjere sa vjezbi
i oznaceni su komentarom iznad koda.

## Zavrsna faza

- **Posetioci**: tab "Kupljene" (tabela, prosjecna ocjena, potrosnja, ponistavanje kupovine) i tab "Zelje"
  (tabela i dodavanje knjige na listu zelja) u dijalogu izmjene posetioca; pretraga
  (`Prezime`, `Prezime,Ime` ili `Broj karte,Ime,Prezime`), sortiranje klikom na zaglavlje kolone i
  paginacija (16 posetilaca po stranici). Pretraga, sortiranje i stranice rade zajedno u `PosetilacService.PrikaziStranicu`.
- **Autori**: tab "Knjige" u dijalogu izmjene autora sa dodavanjem i uklanjanjem knjige (veza se azurira sa obje strane).
- **Izdavaci**: poseban prozor (File > Open > Izdavaci) sa izdavacima, autorima izabranog izdavaca i dugmetom
  "Postavi za sefa izdavaca" (sef mora biti autor izdavaca sa najmanje 5 godina iskustva).
- **Posetioci autora** (Edit > Posetioci autora, Ctrl+P): posetioci koji na listi zelja imaju bar jednu knjigu izabranog autora.
- **Poredjenje posetilaca po knjigama** (Edit > Poredjenje posetilaca po knjigama, Ctrl+K): za dvije izabrane knjige
  prikazuje posetioce koji obje imaju na listi zelja i posetioce koji su kupili prvu, a nisu drugu (`PoredjenjeService`).
- **Lokalizacija** (spec 8.32): srpski i engleski, jezik se mijenja u bilo kom trenutku iz menija Jezik
  (Ctrl+Shift+S srpski, Ctrl+Shift+E engleski), bez restarta. Radi po uzoru na `LocalizationExample` sa vjezbi 8:
  - `TranslationSource` cuva trenutni jezik i vraca prevod po kljucu iz `Resources.resx` / `Resources.en-US.resx`.
  - U XAML-u se tekst veze izrazom `{ns:Loc Kljuc}` (`LocExtension`), pa se sam promijeni sa jezikom.
    Tako su prevedeni meniji, tooltipovi, zaglavlja tabela, oznake, dugmad, tabovi i naslovi prozora.
  - U C# kodu se poruke i naslovi dijaloga uzimaju sa `T("Kljuc")` i `F("Kljuc", vrijednosti)`.
  - Poruke gresaka koje vracaju servisi (`Core`) ostaju na srpskom, a `TranslationSource.Prevedi` ih prevodi tek pri prikazu,
    pa `Core` i `ConsoleClient` nisu mijenjani. Poruka bez prevoda se prikazuje kakva jeste.
  - Svaki novi prozor mora koristiti isti obrazac: novi tekstovi se dodaju u oba `.resx` fajla sa istim kljucem.
  - Podaci iz fajlova (npr. status `Redovan`/`Vip`, datumi) se ne prevode.

## Podjela posla

### Vanja Samardzic

- Modeli :  `Posetilac`, `Kupovina`, `Izdavac`, `StatusPosetioca`
- Interfejsi i DAO: `IPosetilacDao`, `PosetilacDao`, `IIzdavacDao`, `IzdavacDao`, `IKupovinaDao`, `KupovinaDao`
- Servisi: `PosetilacService`, `IzdavacService`, `Povezivac` (povezivanje entiteta pri ucitavanju)
- Cuvanje podataka: `ISerializable`, `Serializer`, `Storage` (tekstualni format sa separatorom `|`, po uzoru na 3. vjezbe), pomocna klasa `Ids`
- Konzola: glavni meni, `PosetilacController`, `IzdavacController`, `Unos`
- Funkcionalnosti: dodavanje, izmjena, brisanje i prikaz posjetilaca i izdavaca,
  cuvanje i ucitavanje podataka iz tekstualnih fajlova
- KT2:
  - Observer (`Subject`, `IObserver`) i obavjestavanje u `PosetilacDao`
  - kostur glavnog prozora: meni sa ikonicama i akceleratorima (`Komande.cs`), status bar, tabovi (`MainWindow`, `Views`)
  - prikaz posetilaca: `PosetilacDTO`, `PosetilacController`, `PosetiociView`
  - dodavanje, izmjena i brisanje posetilaca sa validacijom: `DodajPosetioca`
  - dodavanje i izmjena knjige: `DodajKnjigu`, prosirenje `KnjigaDTO` (validacija, izdavac, autori) i `KnjigaController`
- Zavrsna faza:
  - prikaz kupljenih knjiga i ponistavanje kupovine (`PonistiKupovinuDijalog`)
  - dodavanje knjige na listu zelja (`DodajNaListuZeljaDijalog`), a tabela liste zelja je napravljena kao osnova za dio kolege
  - pretraga i sortiranje posetilaca sa paginacijom (`PosetilacService.PrikaziStranicu`)
  - knjige autora: prikaz, dodavanje i uklanjanje (`AutorService`), tab "Knjige" u `DodajAutora`
  - postavljanje sefa izdavaca (`IzdavacService.PostaviSefa`, `IzdavaciView`, `IzdavacController`)
  - posetioci autora (`PosetiociAutoraProzor`) i poredjenje posetilaca (`PoredjenjeService`, `PoredjenjePosetilacaProzor`)
  - Save i About u glavnom prozoru
  - lokalizacija: infrastruktura (`Localization`) i prevod svih postojecih prozora (zajednicka funkcionalnost)

### Ajsa Demirovic

- Modeli: `Autor`, `Knjiga`, `Adresa`
- Interfejsi i DAO: `IAutorDao`, `AutorDao`, `IKnjigaDao`, `KnjigaDao`
- Servisi: `AutorService`, `KnjigaService`
- Cuvanje podataka: implementirane metode ToCSV i FromCSV
  za klase Autor i Knjiga, uz koriscenje postojeceg sistema Serializer i Storage (tekstualni format sa separatorom |)
- Serijalizacija i deserijalizacija autora i knjiga
- Konzola: `AutorController`, `KnjigaController`
- Funkcionalnosti: dodavanje, izmena, brisanje i prikaz autora i knjiga, cuvanje i ucitavanje podataka iz tekstualnih datoteka
- KT2:
  - toolbar (dugmad sa ikonicama i tooltip-ovima, polje za pretragu)
  - prikaz autora: `AutorDTO`, `AutorController`, `AutoriView`
  - dodavanje i izmjena autora sa validacijom: `DodajAutora`
  - prikaz knjiga: `KnjigaDTO`, `KnjigaController`, `KnjigeView`
  - povezivanje entiteta pri pokretanju WPF aplikacije

## Pokretanje

- Konzolna aplikacija: postaviti `ConsoleClient` kao startup projekat i pokrenuti.
- Graficka aplikacija: postaviti `WpfClient` kao startup projekat i pokrenuti.

Podaci se cuvaju u folderu `Data` u korijenu projekta
(`posetioci.txt`, `izdavaci.txt`, `autori.txt`, `knjige.txt`, `kupovine.txt`).