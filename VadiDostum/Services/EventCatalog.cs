using VadiDostum.Models;

namespace VadiDostum.Services;

/// <summary>All events of the game. Every event has at least one option that costs nothing.</summary>
public static class EventCatalog
{
    public static ValleyEvent? Find(string code) => All.FirstOrDefault(e => e.Code == code);

    public static readonly List<ValleyEvent> All =
    [
        new("firtina", "event_firtina.png", "Fırtına çıktı", "Gece rüzgar vadideki dalları kırdı. Kırık dallar ne olsun?",
        [
            new("Kirpilere yuva yap", Trait.Kind, EnergyPrice: 15,
                Good: new("Yuva o kadar rahat oldu ki içinden horlama sesi geliyor.", Happiness: 8, Health: 6)),
            new("Odun olarak sat", Trait.Clever,
                Good: new("Kese doldu ama böcekler evsiz kaldı.", Seeds: 6, Health: -8)),
            new("Yerine fidan dik", Trait.Brave, SeedPrice: 5,
                Good: new("Minik fidan rüzgara dil çıkarıyor. Bakalım büyüyecek mi?", Health: 8, Later: "fidan_meyve", Days: 3))
        ]),
        new("kuraklik", "event_kuraklik.png", "Yağmur yağmıyor", "Toprak çatladı, bitkiler boynunu büktü.",
        [
            new("Yağmur suyu deposu kur", Trait.Clever, SeedPrice: 4,
                Good: new("Depo hazır, şimdi tek eksik yağmur.", Health: 4, Later: "depo_doldu", Days: 2)),
            new("Kovayla su taşı", Trait.Kind, EnergyPrice: 25,
                Good: new("Kolların ağrıdı ama papatyalar dimdik oldu.", Happiness: 6, Health: 10)),
            new("Yağmur dansı yap", Trait.Brave, Risk: 50,
                Good: new("Üçüncü dönüşte gök gürledi! Kurbağalar alkışlıyor.", Happiness: 14, Health: 8),
                Bad: new("Yağmur yağmadı, başın döndü ve çalıya düştün.", Happiness: 3, Health: -6))
        ]),
        new("piknik", "event_piknik.png", "Vadiye ziyaretçiler geldi", "Kalabalık bir grup nehir kenarında piknik yapmak istiyor.",
        [
            new("Rehberlik et", Trait.Kind, EnergyPrice: 15,
                Good: new("Herkes çöpünü toplayıp gitti. Bir çocuk sana el salladı.", Happiness: 12, Health: 4)),
            new("Bilet sat", Trait.Clever,
                Good: new("Kasan doldu ama çimenler ezildi.", Seeds: 8, Health: -10)),
            new("Hayalet sesi çıkar", Trait.Brave, Risk: 40,
                Good: new("Sepetlerini bırakıp kaçtılar. Sepette kurabiye varmış!", Energy: 20, Happiness: 8),
                Bad: new("Kimse korkmadı, üstelik sesinin videosunu çektiler.", Happiness: -8))
        ]),
        new("yarali_kus", "animal_kus.png", "Yaralı bir kuş var", "Kanadı incinmiş, uçamıyor.",
        [
            new("Kulübede bakın", Trait.Kind, SeedPrice: 5,
                Good: new("Ona minik bir yatak yaptın. Sabaha kadar cıvıldadı.", Happiness: 12, Later: "kus_dondu", Days: 3)),
            new("Uzmana götür", Trait.Clever, EnergyPrice: 20,
                Good: new("Yaban hayatı uzmanı kanadını sardı. En doğrusu buydu.", Happiness: 15)),
            new("Ona uçmayı göster", Trait.Brave, Risk: 45,
                Good: new("Kollarını çırptın, kuş gülmekten havalandı!", Happiness: 14),
                Bad: new("Daldan ikiniz birden yuvarlandınız. Kuş sana küstü.", Energy: -10, Happiness: -6))
        ]),
        new("gizemli_tohum", "event_tohum.png", "Parlayan bir tohum", "Nehir kıyısında geceleri ışık saçan bir tohum buldun.",
        [
            new("Hemen dik", Trait.Brave,
                Good: new("Toprağa girer girmez kıkırdadı. Bu normal mi?", Later: "isikli_cicek", Days: 2)),
            new("Gezgine sat", Trait.Clever,
                Good: new("Gezgin tohumu cebine koydu, cebi de parlamaya başladı.", Seeds: 9)),
            new("Olduğu yerde bırak", Trait.Kind,
                Good: new("Gece ateş böcekleri tohumun etrafında dans etti.", Happiness: 10, Health: 3))
        ]),
        new("arilar", "event_arilar.png", "Arılar yolunu şaşırdı", "Bir arı kovanı kulübenin bacasına yerleşmiş.",
        [
            new("Onlara kovan yap", Trait.Kind, EnergyPrice: 20,
                Good: new("Yeni evlerini beğendiler. Kapıya minik bir paspas bile koymuşlar.", Health: 6, Later: "bal", Days: 3)),
            new("Bacadan bal çal", Trait.Brave, Risk: 55,
                Good: new("Parmakların yapış yapış, keyfin yerinde!", Energy: 25, Happiness: 12),
                Bad: new("Arılar seni nehre kadar kovaladı. Balıklar çok güldü.", Energy: -15, Happiness: -4)),
            new("Bacayı bir süre kullanma", Trait.Clever,
                Good: new("Ev biraz soğuk ama arılar da çiçekler de mutlu.", Happiness: -4, Health: 6))
        ]),
        new("kayip_corap", "event_corap.png", "Bir çorap kayıp", "Çamaşır ipindeki çorabın teki yok. Çalıların arkasından kıkırdama geliyor.",
        [
            new("Çalıya dal", Trait.Brave, EnergyPrice: 10, Risk: 35,
                Good: new("Çorabın içinde uyuyan yavru bir fare buldun. Çorap artık onun.", Happiness: 14),
                Bad: new("Çalı dikenliymiş. Çorap ise kafandaymış.", Happiness: -5)),
            new("Diğer teki de hediye et", Trait.Kind,
                Good: new("Ertesi sabah kapında bir avuç tohum vardı.", Seeds: 4, Happiness: 6)),
            new("Kayıp ilanı as", Trait.Clever, SeedPrice: 1,
                Good: new("İlanı gören herkes kendi çorabını getirdi. Artık dokuz çorabın var.", Seeds: 3, Happiness: 5))
        ]),
        new("fabrika", "event_fabrika.png", "Nehrin rengi değişti", "Yukarıdaki reçel fabrikası atık suyunu nehre bırakıyor. Nehir çilek kokuyor.",
        [
            new("Belediyeye haber ver", Trait.Clever, EnergyPrice: 10,
                Good: new("Denetçiler yolda. Fabrika müdürü şimdiden terliyor.", Health: 4, Later: "filtre", Days: 2)),
            new("Pankartla kapıda bekle", Trait.Brave, Risk: 45,
                Good: new("Kapıya bütün vadi geldi, fabrika suyu hemen kesti!", Happiness: 10, Health: 14),
                Bad: new("Pankartı ters tutmuşsun. Kimse bir şey anlamadı.", Happiness: -5, Health: -4)),
            new("Balıklara temiz su taşı", Trait.Kind, EnergyPrice: 25,
                Good: new("Balıklar sana baloncuktan bir kalp yaptı.", Happiness: 12, Health: 6))
        ]),
        new("yarisma", "event_yarisma.png", "Bahçe yarışması", "Komşu vadi en güzel bahçeyi seçiyor. Katılacak mısın?",
        [
            new("Bütün gece hazırlan", Trait.Brave, EnergyPrice: 25, Risk: 35,
                Good: new("Birinci oldun! Kupa aslında bir çaydanlık.", Seeds: 14, Happiness: 12),
                Bad: new("Jüri tam senin bahçende uyuyakaldı. Sonuncu oldun.", Happiness: -4)),
            new("Komşularla birlikte katıl", Trait.Kind,
                Good: new("Kazanamadınız ama en çok gülen takım ödülünü aldınız.", Seeds: 3, Happiness: 12)),
            new("Yarışmada limonata sat", Trait.Clever, SeedPrice: 3,
                Good: new("Birinci bile senden limonata aldı.", Seeds: 9))
        ]),
        new("gece_sesi", "event_gece.png", "Gece bir ses var", "Kapının önünde biri tık tık vuruyor. Saat çok geç.",
        [
            new("Kapıyı aç", Trait.Brave, Risk: 40,
                Good: new("Yolunu kaybeden bir salyangozmuş. Üç saattir vuruyormuş.", Happiness: 12),
                Bad: new("Rüzgarmış. İçeri bir kova yaprak doldu.", Energy: -10)),
            new("Kapıya süt ve kurabiye bırak", Trait.Kind, SeedPrice: 2,
                Good: new("Sabah tabak boştu, yanında teşekkür notu vardı.", Happiness: 10, Later: "gizli_dost", Days: 2)),
            new("Yorganın altına gir", Trait.Clever,
                Good: new("Güzelce uyudun. Merakın ise hiç uyumadı.", Energy: 15, Happiness: -5))
        ]),
        new("plastik_ada", "event_ada.png", "Şişelerden bir ada", "Nehirde bir sürü plastik şişe birikmiş, üstünde bir kurbağa oturuyor.",
        [
            new("Şişelerden saksı yap", Trait.Clever, EnergyPrice: 15,
                Good: new("Vadinin ilk şişe bahçesi açıldı!", Seeds: 3, Happiness: 6, Health: 10)),
            new("Kurbağaya sor", Trait.Kind,
                Good: new("Kurbağa adayı sevmiş ama taşınmaya razı oldu. Birlikte topladınız.", Happiness: 8, Health: 6)),
            new("Adaya atla", Trait.Brave, Risk: 50,
                Good: new("Kaptan oldun! Adayı kıyıya kadar kürekle getirdin.", Happiness: 14, Health: 10),
                Bad: new("Ada battı, sen de ıslandın. Kurbağa kahkaha atıyor.", Energy: -15, Happiness: -3))
        ]),
        new("karanlik", "event_karanlik.png", "Elektrikler kesildi", "Bütün vadi karanlıkta kaldı. Komşular biraz tedirgin.",
        [
            new("Masal anlat", Trait.Kind, EnergyPrice: 10,
                Good: new("Masalın sonunu kimse duymadı, hepsi uyudu.", Happiness: 14)),
            new("Rüzgar gülü kur", Trait.Clever, SeedPrice: 8,
                Good: new("Dönmeye başladı ama biraz gıcırdıyor.", Health: 6, Later: "ruzgar_gulu", Days: 3)),
            new("Karanlıkta saklambaç oyna", Trait.Brave, Risk: 30,
                Good: new("Seni kimse bulamadı. Sen de kendini zor buldun.", Happiness: 16),
                Bad: new("Dolap sandığın yer çöp kutusuymuş.", Happiness: -4))
        ]),
        new("gezgin", "event_kutu.png", "Gezgin satıcı geldi", "Tuhaf şapkalı satıcı fısıldıyor: \"Kutunun içinde ne var, ben de bilmiyorum.\"",
        [
            new("Kutuyu al", Trait.Brave, SeedPrice: 5, Risk: 45,
                Good: new("Kutudan tam 15 tohum çıktı!", Seeds: 15),
                Bad: new("Kutudan daha küçük bir kutu çıktı. O da boş.", Happiness: -3)),
            new("Ona çay ikram et", Trait.Kind,
                Good: new("Satıcı duygulandı, ilk kez biri ona çay vermiş.", Happiness: 10, Later: "gezgin_hediye", Days: 3)),
            new("Pazarlık yap", Trait.Clever, EnergyPrice: 10,
                Good: new("O kadar iyi pazarlık ettin ki satıcı sana borçlu kaldı.", Seeds: 6))
        ]),
        new("yildiz", "event_yildiz.png", "Yıldız kayıyor", "Gökyüzünde kocaman bir yıldız kaydı. Çabuk, bir dilek tut!",
        [
            new("Vadi için dilek tut", Trait.Kind,
                Good: new("Sabah nehir her zamankinden daha parlaktı.", Health: 12)),
            new("Bol tohum dile", Trait.Clever,
                Good: new("Yıldız biraz kırıldı ama sözünü tuttu.", Seeds: 6, Happiness: -2)),
            new("Yıldızı yakalamaya koş", Trait.Brave, EnergyPrice: 15, Risk: 60,
                Good: new("İnanılmaz! Avucunda minik, sıcak bir yıldız tozu var.", Seeds: 10, Happiness: 20),
                Bad: new("Yıldız kaçtı. Ama güzel koştun.", Happiness: 4))
        ]),

        // ---- Results of earlier decisions ----

        new("fidan_meyve", "event_elma.png", "Fidan meyve verdi", "Fırtınadan sonra diktiğin fidan büyümüş, dalları elma dolu!",
        [
            new("Komşularla paylaş", Trait.Kind,
                Good: new("Vadide kocaman bir elma şenliği oldu.", Happiness: 18, Health: 4)),
            new("Pazarda sat", Trait.Clever,
                Good: new("Elmalar yarım saatte bitti.", Seeds: 12))
        ], IsFollowUp: true),
        new("depo_doldu", "event_depo.png", "Depo doldu", "Gece sağanak yağdı. Kurduğun depo ağzına kadar dolu!",
        [
            new("Bütün vadiyi sula", Trait.Kind,
                Good: new("Vadi bir gecede yemyeşil oldu.", Happiness: 6, Health: 16)),
            new("Depoyu havuz yap", Trait.Brave,
                Good: new("Kurbağalar havuza bayıldı. Sıra bekliyorlar.", Energy: 10, Happiness: 16))
        ], IsFollowUp: true),
        new("kus_dondu", "animal_kus.png", "Kuş geri döndü", "İyileştirdiğin kuş arkadaşlarıyla geldi. Gagasında bir kese var.",
        [
            new("Keseyi aç", Trait.Clever,
                Good: new("İçinden uzak ülkelerin tohumları çıktı.", Seeds: 12)),
            new("Onlara yuva kur", Trait.Kind,
                Good: new("Artık her sabah sana özel bir konser var.", Happiness: 20, Health: 5))
        ], IsFollowUp: true),
        new("isikli_cicek", "event_cicek.png", "Işıklı çiçek açtı", "Diktiğin tohumdan, geceyi aydınlatan bir çiçek çıktı. Fısıldıyor gibi.",
        [
            new("Ne dediğini dinle", Trait.Kind,
                Good: new("\"Teşekkür ederim\" dedi. Bütün gün gülümsedin.", Happiness: 20)),
            new("Ona dokun", Trait.Brave, Risk: 40,
                Good: new("Parmağından ışık aktı, içine enerji doldu!", Energy: 40, Happiness: 5),
                Bad: new("Hapşırdı ve üstün parıltı oldu. Üç gün çıkmaz.", Happiness: -3))
        ], IsFollowUp: true),
        new("bal", "event_bal.png", "Arılardan hediye", "Kovan yaptığın arılar kapına bir kavanoz bal bırakmış.",
        [
            new("Hemen kaşıkla", Trait.Brave,
                Good: new("Kavanozun dibini gördün. Hiç pişman değilsin.", Energy: 35, Happiness: 6)),
            new("Kış için sakla", Trait.Clever,
                Good: new("Yarısını sakladın, yarısını iyi fiyata sattın.", Seeds: 8, Energy: 10))
        ], IsFollowUp: true),
        new("filtre", "event_temiz_nehir.png", "Fabrika filtre taktı", "Haber verdiğin denetçiler işe yaradı. Nehir artık çilek kokmuyor.",
        [
            new("Müdüre teşekkür et", Trait.Kind,
                Good: new("Müdür utandı, vadiye fidan bağışladı.", Happiness: 6, Health: 18)),
            new("Kutlama partisi ver", Trait.Brave, SeedPrice: 3,
                Good: new("Balıklar bile zıplayarak eşlik etti.", Happiness: 22, Health: 8))
        ], IsFollowUp: true),
        new("gizli_dost", "event_atki.png", "Gizli dostun ortaya çıktı", "Kurabiyeleri yiyen, utangaç bir kirpiymiş. Sana kendi yaptığı atkıyı getirdi.",
        [
            new("Atkıyı hemen tak", Trait.Kind,
                Good: new("Biraz dikenli ama çok sıcak.", Energy: 10, Happiness: 18)),
            new("Ona da kurabiye öğret", Trait.Clever,
                Good: new("Birlikte bir kurabiye tezgahı açtınız.", Seeds: 9, Happiness: 6))
        ], IsFollowUp: true),
        new("ruzgar_gulu", "event_ruzgar.png", "Rüzgar gülü çalışıyor", "Kurduğun rüzgar gülü artık gıcırdamıyor, bütün vadiyi aydınlatıyor!",
        [
            new("Işık festivali yap", Trait.Kind,
                Good: new("Nehrin üstü yüzlerce minik fenerle doldu.", Happiness: 20, Health: 5)),
            new("Fazla elektriği sat", Trait.Clever,
                Good: new("Komşu vadi en iyi müşterin oldu.", Seeds: 12))
        ], IsFollowUp: true),
        new("gezgin_hediye", "event_paket.png", "Satıcıdan bir paket", "Çay ikram ettiğin satıcı sana bir paket göndermiş. Paket hafifçe zıplıyor.",
        [
            new("Yavaşça aç", Trait.Clever,
                Good: new("Zıplayan tohumlar! Hepsini tek tek yakaladın.", Seeds: 11)),
            new("Hızla yırt", Trait.Brave, Risk: 30,
                Good: new("İçinden konfeti ve bir avuç tohum fırladı!", Seeds: 14, Happiness: 8),
                Bad: new("Tohumların yarısı nehre kaçtı. Yarısı yine senin.", Seeds: 6))
        ], IsFollowUp: true)
    ];
}
