using Core.DAO;
using Core.Services;
using ConsoleClient.Controllers;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1) svaki DAO ucita svoj fajl (u fajlovima su samo ID-jevi veza)
var posetilacDao = new PosetilacDao();
var izdavacDao = new IzdavacDao();
var autorDao = new AutorDao();
var knjigaDao = new KnjigaDao();
var kupovinaDao = new KupovinaDao();

// 2) Povezivac ID-jeve zamijeni pravim objektima (jednom, odmah nakon ucitavanja)
Povezivac.PoveziSve(
    autorDao.GetAll(),
    knjigaDao.GetAll(),
    izdavacDao.GetAll(),
    posetilacDao.GetAll(),
    kupovinaDao.GetAll());

// 3) servisi dobijaju DAO kroz konstruktor
var posetilacService = new PosetilacService(posetilacDao, knjigaDao, kupovinaDao);
var izdavacService = new IzdavacService(izdavacDao);
var autorService = new AutorService(autorDao, izdavacDao, knjigaDao);
var knjigaService = new KnjigaService(knjigaDao, izdavacDao, autorDao, kupovinaDao);
// 4) kontroleri dobijaju servis
var posetilacController = new PosetilacController(posetilacService);
var izdavacController = new IzdavacController(izdavacService);
var autorController = new AutorController(autorService);
var knjigaController = new KnjigaController(knjigaService);

bool kraj = false;
while (!kraj)
{
    Console.WriteLine();//preglednosti radi
    Console.WriteLine("=== SAJAM KNJIGA ===");
    Console.WriteLine("1. Posetioci");
    Console.WriteLine("2. Izdavaci");
    Console.WriteLine("3. Autori");
    Console.WriteLine("4. Knjige");
    Console.WriteLine("0. Izlaz");
    Console.Write("Izbor: ");
    string? izbor = Console.ReadLine();
    //ceka da korisnik unese red i pritisne enter, pa vraca ono sto je ukucao

    switch (izbor)
    {
        case "1":
            posetilacController.Meni();
            break;
        case "2":
            izdavacController.Meni();
            break;
        case "3":
            autorController.Meni();
            break;
        case "4":
            knjigaController.Meni();
            break;
        case "0":
            kraj = true;
            break;
        default:
            Console.WriteLine("Nepoznata opcija.");
            break;
    }
}