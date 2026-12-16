using LostFound.Demo;
using LostFound.Domain.Services;
using LostFound.Domain.Strategies;
using LostFound.DomainApi.Models;
using LostFound.DomainApi.Ports;

// ---- Përgatitja ----
var uow = new InMemoryUnitOfWork();
uow.Categories.Add(new Category { Name = "Telefon" });   // Id = 1
uow.Categories.Add(new Category { Name = "Çelësa" });    // Id = 2

var strategies = new List<IMatchStrategy>
{
    new CategoryMatchStrategy(),
    new LocationMatchStrategy(),
    new KeywordMatchStrategy()
};

var matching = new MatchingService(uow, strategies);
matching.Attach(new ConsoleObserver());          // regjistrojmë Observer-in
var itemService = new ItemService(uow, matching);
var claimService = new ClaimService(uow);

// ---- Test 1: përdoruesi 1 raporton telefon të humbur ----
Console.WriteLine("1) Raportohet telefon i humbur...");
itemService.Report(new Item
{
    Title = "iPhone i zi",
    Description = "Humba telefonin iPhone me mbulesë të zezë",
    Location = "Qendra e Vushtrrisë",
    CategoryId = 1,
    Type = ItemType.Lost,
    UserId = 1
});
Console.WriteLine("   (asnjë njoftim, s'ka ende send të gjetur)\n");

// ---- Test 2: përdoruesi 2 gjen çelësa (NUK duhet të përputhen) ----
Console.WriteLine("2) Gjenden çelësa...");
itemService.Report(new Item
{
    Title = "Çelësa shtëpie",
    Description = "Çelësa me byzylyk blu",
    Location = "Stacioni i autobusëve",
    CategoryId = 2,
    Type = ItemType.Found,
    UserId = 2
});
Console.WriteLine("   (asnjë njoftim, nuk përputhen)\n");

// ---- Test 3: përdoruesi 2 gjen telefon (DUHET të përputhet) ----
Console.WriteLine("3) Gjendet një iPhone...");
var found = itemService.Report(new Item
{
    Title = "Telefon iPhone",
    Description = "E gjeta këtë iPhone në park",
    Location = "Qendra",
    CategoryId = 1,
    Type = ItemType.Found,
    UserId = 2
});
Console.WriteLine();

// ---- Test 4: kërkimi ----
Console.WriteLine("4) Kërkimi për 'iphone':");
foreach (var item in itemService.Search("iphone", null, null))
    Console.WriteLine($"   - {item.Title} ({item.Type})");
Console.WriteLine();

// ---- Test 5: kërkesa për pronësi ----
Console.WriteLine("5) Përdoruesi 1 kërkon pronësinë e iPhone-it të gjetur...");
var claim = claimService.Submit(found.Id, userId: 1, message: "Është imi, ka mbulesë të zezë.");
Console.WriteLine($"   Kërkesa: {claim.Status}");

claimService.Approve(claim.Id);
Console.WriteLine($"   Pas miratimit: kërkesa = {uow.Claims.GetById(claim.Id)!.Status}, " +
                  $"sendi = {uow.Items.GetById(found.Id)!.Status}");