// Paralelne izmene istog podatka (optimistic concurrency)
//
// Eksperiment: 10 parova istovremenih PUT /api/sobe/{id} zahtjeva,
// ponovljeno 3 puta
//   menadzer      menja CENU   ,status ostavlja kakav je bila
//   recepcioner   menja STATUS , cijenu ostavlja kakva je bila
// Posle para citamo sobu iz baze i proveravamo da li je izmena nekog od njih
// izgubljena: server je vratio da je uspjesno sacuvao, a izmjene nema u bazi.
//
// prvo pokrecem hotel.api pa ovo
// Program sam prepoznaje varijantu: ako soba u odgovoru ima RowVersion -> "sa-zastitom".


using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

const string Adresa = "https://localhost:7080";
const string BrojSobe = "101";
const int BrojParova = 10;
const int BrojPonavljanja = 3;
const int KasnjenjeB_ms = 50; // recepcioner sacuva 50 ms posle menadzera , 0 je bez kasnjenja

var http = new HttpClient { BaseAddress = new Uri(Adresa) };

string tokenMenadzer = await Prijava("menadzer", "menadzer123");
string tokenRecepcioner = await Prijava("recepcioner", "recepcioner123");

int sobaId = await NadjiSobu(BrojSobe);

// ako API vraca RowVersion, zastita je ukljucena
var prvoCitanje = await CitajSobu(sobaId);
string varijanta = prvoCitanje.RowVersion == null ? "bez-zastite" : "sa-zastitom";

Console.WriteLine($"Soba {BrojSobe}, varijanta: {varijanta}, kasnjenje recepcionera: {KasnjenjeB_ms} ms");
Console.WriteLine();

var csv = new StringBuilder("Ponavljanje;Par;StatusA;StatusB;CenaPosle;StatusPosle;Izgubljeno\n");
var izgubljenoPoPonavljanju = new List<int>();

for (int ponavljanje = 1; ponavljanje <= BrojPonavljanja; ponavljanje++)
{
    await VratiNaPocetak(sobaId);
    int izgubljenih = 0;
    int konflikata = 0;

    Console.WriteLine($"=== Ponavljanje {ponavljanje} ===");

    for (int par = 1; par <= BrojParova; par++)
    {
        // oba zaposlena otvore istu verziju sobe
        var sobaA = await CitajSobu(sobaId);
        var sobaB = await CitajSobu(sobaId);

        // svako mijenja svoje polje
        sobaA.CenaPoNoci += 100;                                              // menadzer
        sobaB.Status = sobaB.Status == "Slobodna" ? "Ciscenje" : "Slobodna";  // recepcioner

        // oba sacuvaju (recepcioner kasni)
        Task<int> zahtevA = Sacuvaj(sobaA, tokenMenadzer, 0);
        Task<int> zahtevB = Sacuvaj(sobaB, tokenRecepcioner, KasnjenjeB_ms);
        int statusA = await zahtevA;
        int statusB = await zahtevB;

        // sta je stvarno ostalo u bazi
        var posle = await CitajSobu(sobaId);

        // izgubljena
        string izgubljeno = "-";
        if (statusA == 204 && posle.CenaPoNoci != sobaA.CenaPoNoci)
        {
            izgubljeno = "A (cena)";
        }
        if (statusB == 204 && posle.Status != sobaB.Status)
        {
            izgubljeno = "B (status)";
        }

        if (izgubljeno != "-") izgubljenih++;
        if (statusA == 409 || statusB == 409) konflikata++;

        Console.WriteLine($"Par {par}: A={statusA}, B={statusB}, u bazi: {posle.CenaPoNoci} / {posle.Status}, izgubljeno: {izgubljeno}");
        csv.AppendLine($"{ponavljanje};{par};{statusA};{statusB};{posle.CenaPoNoci};{posle.Status};{izgubljeno}");
    }

    Console.WriteLine($"Izgubljenih izmena: {izgubljenih}/{BrojParova}, parova sa 409: {konflikata}");
    Console.WriteLine();
    izgubljenoPoPonavljanju.Add(izgubljenih);
}

Console.WriteLine("=== Rezultati ===");
Console.WriteLine($"Prosecno izgubljenih po ponavljanju: {izgubljenoPoPonavljanju.Average():0.0}/{BrojParova}");

string putanja = Path.Combine(FolderRezultata(), $"rezultati_{varijanta}_{KasnjenjeB_ms}ms.csv");
File.WriteAllText(putanja, csv.ToString());
Console.WriteLine($"Rezultati sacuvani: {putanja}");

Console.WriteLine();
Console.WriteLine("Pritisni bilo koji taster za izlaz...");
Console.ReadKey();

//pomocne fje

async Task<string> Prijava(string korisnickoIme, string lozinka)
{
    var odgovor = await http.PostAsJsonAsync("api/auth/login", new { korisnickoIme, lozinka });
    odgovor.EnsureSuccessStatusCode();
    var prijava = await odgovor.Content.ReadFromJsonAsync<OdgovorPrijave>();
    return prijava!.Token;
}

async Task<int> NadjiSobu(string brojSobe)
{
    var zahtev = new HttpRequestMessage(HttpMethod.Get, "api/sobe");
    zahtev.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenMenadzer);
    var odgovor = await http.SendAsync(zahtev);
    odgovor.EnsureSuccessStatusCode();
    var sobe = await odgovor.Content.ReadFromJsonAsync<List<Soba>>();
    return sobe!.First(s => s.BrojSobe == brojSobe).Id;
}

async Task<Soba> CitajSobu(int id)
{
    var zahtev = new HttpRequestMessage(HttpMethod.Get, $"api/sobe/{id}");
    zahtev.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenMenadzer);
    var odgovor = await http.SendAsync(zahtev);
    odgovor.EnsureSuccessStatusCode();
    return (await odgovor.Content.ReadFromJsonAsync<Soba>())!;
}

async Task<int> Sacuvaj(Soba soba, string token, int kasnjenjeMs)
{
    await Task.Delay(kasnjenjeMs);
    var zahtev = new HttpRequestMessage(HttpMethod.Put, $"api/sobe/{soba.Id}");
    zahtev.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    zahtev.Content = JsonContent.Create(soba);
    var odgovor = await http.SendAsync(zahtev);
    return (int)odgovor.StatusCode;
}

// prije svakog ponavljanja soba se vraca u isto pocetno stanje
async Task VratiNaPocetak(int id)
{
    var soba = await CitajSobu(id);
    soba.CenaPoNoci = 4000;
    soba.Status = "Slobodna";
    await Sacuvaj(soba, tokenMenadzer, 0);
}

// trazi folder u kom je Hotel.slnx i pise u Hotel/Rezultati
string FolderRezultata()
{
    var folder = new DirectoryInfo(AppContext.BaseDirectory);
    while (!File.Exists(Path.Combine(folder.FullName, "Hotel.slnx")))
    {
        folder = folder.Parent!;
    }
    var rezultati = Path.Combine(folder.FullName, "Rezultati");
    Directory.CreateDirectory(rezultati);
    return rezultati;
}



class Soba
{
    public int Id { get; set; }
    public string BrojSobe { get; set; } = "";
    public int Sprat { get; set; }
    public decimal CenaPoNoci { get; set; }
    public string Status { get; set; } = "";
    public int TipSobeId { get; set; }
    public string? RowVersion { get; set; }  
}

class OdgovorPrijave
{
    public string Token { get; set; } = "";
}