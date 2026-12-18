# Sajam knjiga

Desktop aplikacija za referenta sajma knjiga. (C#, MVC, WPF)
Projekat iz predmeta Osnovi informacionih sistema i softverskog inzenjerstva.

## Struktura projekta
- `Core` - modeli, servisi, DAO, interfejsi, Observer i pomocne klase (zajednicko)
- `ConsoleClient` - konzolni klijent
- `WpfClient` - graficki klijent (WPF)
  - `Controllers` - kontroleri (rade sa pravim objektima modela)
  - `DTO` - klase koje koristi samo graficki sloj (`PosetilacDTO`, `AutorDTO`, `KnjigaDTO`)
  - `Views` - tabovi (`PosetiociView`, `AutoriView`, `KnjigeView`) i dijalozi za dodavanje i izmjenu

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