using VadiDostum.Models;

namespace VadiDostum.Services;

/// <summary>All fixed game content in one place: characters, plants, trash, animals and events.</summary>
public static class Catalog
{
    public const string Sprout = "sprout";
    public const string Turtle = "turtle";
    public const string Bee = "bee";

    public const string Paper = "Kağıt";
    public const string Plastic = "Plastik";
    public const string Glass = "Cam";
    public const string Organic = "Organik";

    public static readonly List<PetSpecies> Species =
    [
        new(Sprout, "Kiki", "Meraklı ve iyimser. Sabah güneşini görmeden güne başlamaz.", "Bitkiler 1 tohum ucuz"),
        new(Turtle, "Toru", "Sakin ve sabırlı. Temiz bir nehir kadar hiçbir şeyi sevmez.", "Mutluluğu yavaş azalır"),
        new(Bee, "Vızvız", "Yerinde duramaz. Çiçek görünce sözünü yarıda bırakır.", "Oyunlardan 2 tohum fazla")
    ];

    public static readonly List<LookOption> Colors =
    [
        new(Pet.NaturalColor, "Doğal"),
        new("rose", "Gül"),
        new("lavender", "Lavanta"),
        new("mint", "Nane")
    ];

    public static readonly List<LookOption> Accessories =
    [
        new(Pet.NoAccessory, "Yok"),
        new("crown", "Çiçek tacı"),
        new("mushroom", "Mantar"),
        new("bow", "Kurdele")
    ];

    public static readonly List<PlantType> Plants =
    [
        new("papatya", "Papatya", Price: 4, HealthBonus: 5, Size: 60),
        new("cali", "Çalı", Price: 7, HealthBonus: 8, Size: 78),
        new("agac", "Ağaç", Price: 11, HealthBonus: 12, Size: 112)
    ];

    public static readonly List<TrashType> Trash =
    [
        new("sise", "Plastik şişe", Plastic),
        new("yogurt", "Yoğurt kabı", Plastic),
        new("kavanoz", "Kavanoz", Glass),
        new("camsise", "Cam şişe", Glass),
        new("gazete", "Gazete", Paper),
        new("karton", "Karton kutu", Paper),
        new("muz", "Muz kabuğu", Organic),
        new("elma", "Elma koçanı", Organic)
    ];

    public static readonly List<AnimalType> Animals =
    [
        new("kelebek", "Kelebek", "2 papatya büyüt.", "Kelebekler çiçekten çiçeğe konarken polen taşır."),
        new("kirpi", "Kirpi", "1 çalı büyüt.", "Kirpiler çalı diplerine saklanır, geceleri böcek avlar."),
        new("kus", "Mavi kuş", "1 ağaç büyüt.", "Kuşlar yuva kurar ve tohumları uzağa taşır."),
        new("balik", "Balık", "Vadi sağlığını 60 yap.", "Balıklar yaşamak için temiz ve oksijenli suya ihtiyaç duyar."),
        new("kurbaga", "Kurbağa", "Vadi sağlığını 80 yap.", "Kurbağaların derisi hassastır, kirli suda yaşayamazlar."),
        new("tavsan", "Tavşan", "Zinciri 3 güne çıkar.", "Tavşanlar otlarla beslenir, güvenli yuvalara yerleşir.")
    ];

    public static readonly List<ValleyEvent> Events =
    [
        new("Fırtına çıktı", "Gece rüzgar vadideki dalları kırdı. Kırık dallar ne olsun?",
        [
            new("Kirpilere yuva yap", "Sağlık +6, enerji -15", Health: 6, Energy: -15),
            new("Odun olarak sat", "6 tohum, sağlık -8", Seeds: 6, Health: -8),
            new("Yerine fidan dik", "5 tohum harcar, sağlık +12", Seeds: -5, Health: 12)
        ]),
        new("Yağmur yağmıyor", "Toprak kurudu, bitkiler solmaya başladı.",
        [
            new("Yağmur suyu deposu kur", "4 tohum harcar, sağlık +10", Seeds: -4, Health: 10),
            new("Kovayla su taşı", "Enerji -25, sağlık +8", Energy: -25, Health: 8),
            new("Yağmuru bekle", "Sağlık -6", Health: -6)
        ]),
        new("Vadiye ziyaretçiler geldi", "Kalabalık bir grup nehir kenarında piknik yapmak istiyor.",
        [
            new("Rehberlik et", "Enerji -15, mutluluk +10, sağlık +4", Energy: -15, Happiness: 10, Health: 4),
            new("Bilet sat", "8 tohum, sağlık -10", Seeds: 8, Health: -10),
            new("Vadiyi bugün kapat", "Mutluluk -5, sağlık +3", Happiness: -5, Health: 3)
        ]),
        new("Yaralı bir kuş var", "Kanadı incinmiş, uçamıyor.",
        [
            new("Birlikte bakın", "5 tohum harcar, mutluluk +20", Seeds: -5, Happiness: 20),
            new("Uzmana götür", "Enerji -20, mutluluk +15", Energy: -20, Happiness: 15),
            new("Uzaktan izle", "Mutluluk -8", Happiness: -8)
        ])
    ];

    public static PlantType Plant(string code) => Plants.First(p => p.Code == code);

    public static TrashType TrashOf(string code) => Trash.First(t => t.Code == code);

    public static AnimalType Animal(string code) => Animals.First(a => a.Code == code);
}
