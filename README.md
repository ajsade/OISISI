# Sajam knjiga

Desktop aplikacija za referenta sajma knjiga. (C#,MVC,WPF)
Projekat iz predmeta Osnovi informacionih sistema i softverskog inzenjerstva.

## Struktura projekta
- `Core` - modeli, servisi, DAO, interfejsi i pomocne klase (zajednicko)
- `ConsoleClient` - konzolni klijent
- `WpfClient` - graficki klijent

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

## Podjela posla

### Vanja Samardzic

- Modeli :  `Posetilac`, `Kupovina`, `Izdavac`, `StatusPosetioca`
- Interfejsi i DAO: `IPosetilacDao`, `PosetilacDao`, `IIzdavacDao`, `IzdavacDao`, `IKupovinaDao`, `KupovinaDao`
- Servisi: `PosetilacService`, `IzdavacService`, `Povezivac` (povezivanje entiteta pri ucitavanju)
- Cuvanje podataka: `ISerializable`, `Serializer`, `Storage` (tekstualni format sa separatorom `|`, po uzoru na 3. vjezbe), pomocna klasa `Ids`
- Konzola: glavni meni, `PosetilacController`, `IzdavacController`, `Unos`
- Funkcionalnosti: dodavanje, izmjena, brisanje i prikaz posjetilaca i izdavaca,
  cuvanje i ucitavanje podataka iz tekstualnih fajlova


### Ajsa Demirovic

- Modeli: `Autor`, `Knjiga`, `Adresa`
- Interfejsi i DAO: `IAutorDao`, `AutorDao`, `IKnjigaDao`, `KnjigaDao`
- Servisi: `AutorService`, `KnjigaService`
- Cuvanje podataka: implementirane metode ToCSV i FromCSV
  za klase Autor i Knjiga, uz koriscenje postojeceg sistema Serializer i Storage (tekstualni format sa separatorom |)
- Serijalizacija i deserijalizacija autora i knjiga
- Konzola: `AutorController`, `KnjigaController`
- Funkcionalnosti: dodavanje, izmena, brisanje i prikaz autora i knjiga, cuvanje i ucitavanje podataka iz tekstualnih datoteka


## Pokretanje

Postaviti `ConsoleClient` kao startup projekat i pokrenuti. Podaci se cuvaju u folderu `Data` u korijenu projekta
(`posetioci.txt`, `izdavaci.txt`, `autori.txt`, `knjige.txt`, `kupovine.txt`).