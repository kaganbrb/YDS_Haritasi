using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace YDS_Haritasi.Data
{
    public static class DatabaseHelper
    {
        private static readonly string DbFilePath = Path.Combine(Application.StartupPath, "ydsharitasi.db");
        public static string ConnectionString => $"Data Source={DbFilePath};Default Timeout=5;";

        public static void VeritabaniOlustur()
        {
            using (var conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();

                using (var pragmaCmd = new SqliteCommand("PRAGMA journal_mode=WAL; PRAGMA busy_timeout=5000;", conn))
                {
                    pragmaCmd.ExecuteNonQuery();
                }

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        KullaniciAdi TEXT UNIQUE NOT NULL,
                        Sifre TEXT NOT NULL,
                        Rol TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Kategoriler (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KategoriAdi TEXT UNIQUE NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS OkumaParcalari (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Baslik TEXT NOT NULL,
                        Metin TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Sorular (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KategoriId INTEGER NOT NULL,
                        ParcaId INTEGER NULL,
                        SoruMetni TEXT NOT NULL,
                        SecenekA TEXT NOT NULL,
                        SecenekB TEXT NOT NULL,
                        SecenekC TEXT NOT NULL,
                        SecenekD TEXT NOT NULL,
                        SecenekE TEXT NOT NULL,
                        DogruCevap TEXT NOT NULL,
                        CozumAciklamasi TEXT,
                        ZorlukSeviyesi TEXT DEFAULT 'B2',
                        FOREIGN KEY (KategoriId) REFERENCES Kategoriler(Id),
                        FOREIGN KEY (ParcaId) REFERENCES OkumaParcalari(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Sinavlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Tarih TEXT NOT NULL,
                        ToplamSoru INTEGER NOT NULL,
                        DogruSayisi INTEGER NOT NULL,
                        YanlisSayisi INTEGER NOT NULL,
                        Puan REAL NOT NULL,
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
                    );

                    INSERT OR IGNORE INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre, Rol)
                    VALUES ('Yönetici', 'admin', '1234', 'Admin');

                    INSERT OR IGNORE INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre, Rol)
                    VALUES ('Ahmet Kaan Berber', 'ahmet', '1234', 'Ogrenci');

                    INSERT OR IGNORE INTO Kategoriler (KategoriAdi) VALUES
                    ('Vocabulary'), ('Grammar'), ('Cloze Test'),
                    ('Sentence Completion'), ('Translation'), ('Reading');

                    CREATE TABLE IF NOT EXISTS SinavDetaylari (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        SinavId INTEGER NOT NULL,
                        SoruId INTEGER NOT NULL,
                        VerilenCevap TEXT,
                        DogruMu INTEGER NOT NULL, -- 1=Doğru, 0=Yanlış/Boş
                        FOREIGN KEY (SinavId) REFERENCES Sinavlar(Id),
                        FOREIGN KEY (SoruId) REFERENCES Sorular(Id)
                    );

                    CREATE TABLE IF NOT EXISTS YanlisSorular (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        SoruId INTEGER NOT NULL,
                        UNIQUE(KullaniciId, SoruId),
                        FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id),
                        FOREIGN KEY (SoruId) REFERENCES Sorular(Id)
                    );
                ";

                using (var cmd = new SqliteCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Sorular tablosu boşsa 80 soruluk gerçekçi YDS setini yükle
                using (var countCmd = new SqliteCommand("SELECT COUNT(*) FROM Sorular", conn))
                {
                    long soruSayisi = (long)(countCmd.ExecuteScalar() ?? 0L);
                    if (soruSayisi == 0)
                    {
                        Ornek80SoruyuEkle(conn);
                    }
                }
            }
        }

        private static void Ornek80SoruyuEkle(SqliteConnection conn)
        {
            // Kategori Id'lerini çek: 1=Vocabulary, 2=Grammar, 3=Cloze Test, 4=Sentence Completion, 5=Translation, 6=Reading
            var sorular = new (int KatId, string Metin, string A, string B, string C, string D, string E, string Dogru, string Aciklama, string Zorluk)[]
            {
                // --- VOCABULARY (1-16) ---
                (1, "Because of the severe drought lasting over three years, the region's agricultural output has ---- decreased, forcing the government to import basic grains.", "ambiguously", "negligibly", "substantially", "incidentally", "reluctantly", "C", "Ciddi kuraklık nedeniyle tarımsal üretim 'önemli ölçüde' (substantially) azalmıştır.", "B2"),
                (1, "The new vaccine proved to be highly ---- in clinical trials, preventing severe symptoms in more than ninety percent of participants.", "vulnerable", "effective", "obsolete", "scarce", "reluctant", "B", "Klinik deneylerde ağır semptomları önlediği için aşı oldukça 'etkili' (effective) çıkmıştır.", "B1"),
                (1, "To ---- the negative impacts of deforestation, several environmental organizations have launched large-scale reforestation projects.", "accelerate", "mitigate", "deteriorate", "abandon", "provoke", "B", "Ormansızlaşmanın olumsuz etkilerini 'hafifletmek / azaltmak' için mitigate kullanılır.", "C1"),
                (1, "Although the initial findings were promising, scientists remain cautious and call for further research to ---- the theory completely.", "undermine", "validate", "neglect", "exaggerate", "postpone", "B", "Teoriyi tamamen 'doğrulamak' anlamında validate fiili uygundur.", "B2"),
                (1, "The rapid expansion of urban areas often comes at the ---- of natural habitats and biodiversity.", "expense", "advantage", "disposal", "request", "mercy", "A", "'at the expense of' kalıbı '...pahasına / ...zararına' anlamına gelir.", "B2"),
                (1, "Due to the ---- nature of the diplomatic negotiations, journalists were not allowed to enter the conference hall.", "trivial", "confidential", "flexible", "abundant", "hostile", "B", "Gazeteciler alınmadığına göre görüşmeler 'gizli' (confidential) niteliktedir.", "B2"),
                (1, "The archaeologists managed to ---- an ancient Roman villa that had been buried under volcanic ash for nearly two millennia.", "conceal", "unearth", "imitate", "forbid", "restrict", "B", "Toprağın altından 'gün yüzüne çıkarmak' anlamında unearth kullanılır.", "C1"),
                (1, "Economic analysts warn that high inflation can seriously ---- the purchasing power of low-income families.", "enhance", "erode", "preserve", "justify", "endorse", "B", "Yüksek enflasyon alım gücünü 'aşındırır / zayıflatır' (erode).", "C1"),
                (1, "Unlike his predecessor, who preferred strict central control, the new director has adopted a more ---- management style.", "rigid", "collaborative", "arbitrary", "pessimistic", "defensive", "B", "'Unlike' zıtlık bağlacı nedeniyle katı merkezi kontrolün zıttı 'iş birliğine dayalı' (collaborative) olmalıdır.", "B2"),
                (1, "The committee rejected the proposal on the grounds that it lacked ---- evidence to justify the massive budget.", "sufficient", "hazardous", "temporary", "vague", "redundant", "A", "Bütçeyi haklı çıkaracak 'yeterli' (sufficient) kanıt bulunmadığı için reddedilmiştir.", "B1"),
                (1, "Overexposure to ultraviolet radiation is a major ---- factor in the development of skin cancer.", "contributing", "relieving", "competing", "decreasing", "opposing", "A", "'contributing factor' ifadesi 'katkıda bulunan / rol oynayan etken' demektir.", "B2"),
                (1, "The treaty was designed to ---- long-term peace and economic cooperation between the two neighboring nations.", "disrupt", "foster", "condemn", "violate", "suspend", "B", "Barışı ve iş birliğini 'geliştirmek / teşvik etmek' için foster kullanılır.", "C1"),
                (1, "While some critics dismissed the novel as overly simplistic, others praised its ---- portrayal of human emotions.", "superficial", "profound", "misleading", "artificial", "awkward", "B", "'While' zıtlığıyla basit bulunan romanın diğerleri tarafından 'derin' (profound) tasviri övülmüştür.", "C1"),
                (1, "The company had to ---- its expansion plans temporarily due to unexpected fluctuations in global raw material prices.", "implement", "halt", "accelerate", "confirm", "expand", "B", "Beklenmedik fiyat dalgalanmaları yüzünden planlar geçici olarak 'durduruldu' (halt).", "B2"),
                (1, "Access to clean drinking water remains a ---- challenge in many arid regions of the world.", "persistent", "harmless", "negligible", "minor", "optional", "A", "Kurak bölgelerde temiz suya erişim 'kalıcı / süregelen' (persistent) bir sorundur.", "B2"),
                (1, "Before signing the contract, both parties must ---- to all the terms and conditions outlined in the document.", "object", "adhere", "decline", "retreat", "vanish", "B", "'adhere to' kalıbı 'kurallara / şartlara uymak, bağlı kalmak' demektir.", "B2"),

                // --- GRAMMAR (17-34) ---
                (2, "By the time the rescue team finally reached the remote village, the heavy snowstorm ---- all the main roads for three days.", "blocks", "is blocking", "had blocked", "has blocked", "will block", "C", "'By the time + V2' yapısı geçmişteki daha eski bir eylemi göstermek için Past Perfect (had V3) ister.", "B2"),
                (2, "---- the high cost of renewable energy installations in the past, recent technological advances have made them much more affordable.", "Because of", "Despite", "In case of", "As a result of", "Provided that", "B", "Geçmişte pahalı olmasına 'rağmen' (Despite) günümüzde daha uygun hale gelmiştir; zıtlık + isim öbeği.", "B2"),
                (2, "Scientists believe that if the polar ice caps ---- to melt at the current rate, coastal cities will face severe flooding by 2050.", "continue", "continued", "had continued", "will continue", "would continue", "A", "Type 1 Conditional: if + Present Simple (continue), ... will + V1.", "B1"),
                (2, "The manuscript ---- by the historian last month provides compelling new evidence about medieval trade routes.", "discovering", "discovered", "to discover", "having discovered", "discovers", "B", "Pasif kısaltma (which was discovered -> discovered) kullanılır.", "B2"),
                (2, "Not only ---- the company increase its annual revenue, but it also managed to reduce its carbon emissions significantly.", "it did", "did it", "it has", "does it", "had it", "B", "'Not only' cümle başında geldiğinde devrik yapı (inversion: did + özne + V1) gerekir.", "C1"),
                (2, "The professor insisted that every student ---- the research paper before the end of the semester.", "submits", "submitted", "submit", "would submit", "has submitted", "C", "'insist that' sonrası subjunctive kuralı gereği fiil yalın (submit) kullanılır.", "C1"),
                (2, "Rarely ---- such a remarkable combination of speed and endurance in a young athlete.", "we see", "do we see", "we saw", "we have seen", "did we saw", "B", "'Rarely' olumsuz zarfı cümle başında devrik yapı (do we see) gerektirir.", "C1"),
                (2, "The ancient city of Ephesus, ---- attracts millions of tourists every year, is located on the western coast of Türkiye.", "where", "who", "which", "whose", "whom", "C", "Non-defining relative clause'da cansız/yer öznesi (özne konumunda) için 'which' kullanılır.", "B1"),
                (2, "She regrets ---- the job offer in Berlin, as she realizes it would have been a great opportunity for her career.", "to turn down", "turning down", "turn down", "turned down", "having turn down", "B", "Geçmişte yapılan bir şeyden pişmanlık duymak için 'regret + Ving' kullanılır.", "B2"),
                (2, "---- hard they tried to persuade the board, the engineers could not secure the funding for the prototype.", "However", "Although", "Because", "Unless", "Whereas", "A", "'However + sıfat/zarf (hard)' kalıbı 'ne kadar zor/çok denerlerse denesinler' anlamı verir.", "C1"),
                (2, "The bridge ---- by the city council right now is expected to ease traffic congestion once it is completed.", "building", "being built", "to build", "built", "having built", "B", "'right now' ifadesi şimdiki zaman pasif kısaltmayı (being built) gerektirir.", "B2"),
                (2, "No sooner had the concert started ---- a sudden power outage plunged the entire stadium into darkness.", "when", "than", "then", "before", "while", "B", "'No sooner ... than' eşleşen bir bağlaç kalıbıdır.", "C1"),
                (2, "The researchers spent nearly two years ---- data from more than fifty different hospitals across the country.", "collect", "to collect", "collecting", "collected", "to collecting", "C", "'spend + zaman + Ving' kalıbı kullanılır.", "B1"),
                (2, "You ---- have seen Mark at the library yesterday because he has been in Ankara for a conference since Monday.", "must", "should", "can't", "might", "ought to", "C", "Geçmişte imkansız olduğu kesin çıkarım için 'can't have V3' kullanılır.", "B2"),
                (2, "---- the patient responds well to the initial treatment, the doctor will recommend a much less invasive procedure.", "Unless", "Whether", "Provided that", "Even though", "In spite of", "C", "'Provided that' '...şartıyla' anlamına gelir ve anlam bütünlüğünü sağlar.", "B2"),
                (2, "The more deeply you analyze the historical context, ---- you will understand the motivations behind the decision.", "the better", "better", "the best", "much better", "well", "A", "'The more ..., the more/better ...' ikili karşılaştırma kalıbıdır.", "B2"),
                (2, "Hardly ---- any significant progress made until the international committee stepped in to mediate the conflict.", "was", "is", "were", "are", "has", "A", "'Hardly' cümle başında devrik yapı ve tekil 'progress' için 'was' ister.", "C1"),
                (2, "It is essential that the software ---- regularly to protect sensitive user data against emerging cyber threats.", "is updated", "be updated", "updated", "was updated", "updating", "B", "'It is essential that' sonrası pasif subjunctive 'be + V3' kullanılır.", "C1"),

                // --- CLOZE TEST (35-44) ---
                (3, "[Cloze Test 1] Artificial intelligence has transformed many industries ---- recent years, enabling machines to perform complex tasks efficiently.", "on", "at", "in", "by", "from", "C", "'in recent years' zaman zarfında 'in' edatı kullanılır.", "B1"),
                (3, "[Cloze Test 1] From healthcare to finance, automated systems are increasingly being used ---- large volumes of data in seconds.", "analyze", "to analyze", "analyzing", "analyzed", "for analyze", "B", "Amaç bildirmek için pasif 'be used to + V1' (to analyze) kullanılır.", "B2"),
                (3, "[Cloze Test 1] However, experts emphasize that these technologies should complement human judgment rather ---- replace it entirely.", "from", "then", "than", "as", "to", "C", "'rather than' kalıbı '...den ziyade' anlamına gelir.", "B1"),
                (3, "[Cloze Test 1] Moreover, ethical guidelines must be established ---- privacy concerns and algorithmic bias can be properly addressed.", "so that", "despite", "unless", "in case of", "due to", "A", "Amaç/sonuç bildiren tam cümle önünde 'so that' (...sın diye) uygundur.", "B2"),
                (3, "[Cloze Test 1] As AI continues to evolve, its ---- impact on the global workforce remains a topic of intense debate.", "long-term", "short-sighted", "accidental", "temporary", "negligible", "A", "Küresel iş gücü üzerindeki 'uzun vadeli' (long-term) etkisi tartışılmaktadır.", "B2"),
                (3, "[Cloze Test 2] Sleep is a vital biological process ---- allows the brain to consolidate memories and repair body tissues.", "who", "whom", "whose", "which", "where", "D", "'process' cansız varlığını nitelemek için 'which' kullanılır.", "B1"),
                (3, "[Cloze Test 2] Chronic sleep deprivation has been linked ---- a higher risk of cardiovascular disease, diabetes, and impaired concentration.", "at", "to", "on", "for", "from", "B", "'be linked to' kalıbı '...ile bağlantılı olmak' demektir.", "B2"),
                (3, "[Cloze Test 2] Despite knowing these risks, many adults fail to get the recommended seven to eight hours of sleep ---- night.", "per", "on", "by", "over", "into", "A", "Gecede / her gece anlamında 'per night' kullanılır.", "B1"),
                (3, "[Cloze Test 2] Establishing a consistent bedtime routine and limiting screen exposure before bed can ---- improve sleep quality.", "barely", "significantly", "hardly", "rarely", "falsely", "B", "Uyku kalitesini 'önemli ölçüde' (significantly) artırabilir.", "B1"),
                (3, "[Cloze Test 2] ----, prioritizing rest should be viewed as an essential investment in overall health rather than a luxury.", "Nevertheless", "Therefore", "Otherwise", "Conversely", "Meanwhile", "B", "Önceki cümlelerden çıkarılan sonuç için 'Therefore' (Bu nedenle) uygundur.", "B2"),

                // --- SENTENCE COMPLETION (45-56) ---
                (4, "Although electric vehicles produce zero tailpipe emissions, ----.", "they are becoming more popular in European capitals", "their overall environmental impact still depends on how the electricity is generated", "many drivers appreciate their quiet and smooth performance", "governments have started offering generous tax incentives", "charging stations are being built along major highways", "B", "'Although' zıtlık bağlacı gereği olumlu bilgiye karşılık sınırlayıcı/olumsuz bir ifade (B) gelmelidir.", "B2"),
                (4, "Since renewable energy sources such as wind and solar are inherently intermittent, ----.", "fossil fuels have already been completely phased out worldwide", "efficient energy storage systems are crucial for ensuring a stable power grid", "electricity bills have dropped to zero in most developing nations", "countries no longer need to invest in modernizing infrastructure", "carbon emissions are expected to rise dramatically tomorrow", "B", "Rüzgar ve güneş kesintili (intermittent) olduğu için 'depolama sistemleri kritiktir' sonucu mantıklıdır.", "C1"),
                (4, "Unless effective measures are taken to reduce plastic waste in the oceans, ----.", "marine ecosystems will suffer irreversible damage over the coming decades", "sea turtles are expected to thrive in polluted coastal waters", "recycling rates have already reached ninety percent globally", "fishermen will enjoy significantly larger catches every season", "coastal tourism will automatically expand without any regulation", "A", "'Unless' (-medikçe) olumsuz şartına 'deniz ekosistemleri geri döndürülemez zarar görecektir' sonucu uyar.", "B2"),
                (4, "Just as regular physical exercise strengthens the human heart, ----.", "sedentary lifestyles lead to numerous chronic health issues", "mental challenges such as learning a new language help keep the brain agile", "unhealthy diets can cause severe fatigue and weight gain", "doctors often advise patients to avoid excessive caffeine", "injuries sometimes occur when athletes ignore proper warm-ups", "B", "'Just as' (tıpkı ... gibi) benzetme bağlacı fiziksel egzersiz ile zihinsel egzersizi paralel kurar.", "B2"),
                (4, "While traditional print newspapers have seen a sharp decline in circulation, ----.", "many printing presses have been shut down permanently", "digital news platforms continue to attract millions of daily readers", "paper prices have increased significantly over the last decade", "advertisers have stopped spending money on print editions", "fewer young people prefer carrying physical papers on the subway", "B", "'While' zıtlığıyla basılı gazete düşüşüne karşılık dijital platformların yükselişi verilmelidir.", "B1"),
                (4, "Because the ancient inscriptions were heavily weathered by centuries of wind and rain, ----.", "tourists could easily read every single line without help", "historians struggled to decipher the exact meaning of the text", "the monument was built in less than two months", "modern writers frequently copy the same architectural style", "the museum decided to sell the original stones immediately", "B", "Yazıtlar yıprandığı için tarihçilerin metni çözmekte zorlanması (B) doğrudan nedensel sonuçtur.", "B2"),
                (4, "Even though the experiment failed to confirm the original hypothesis, ----.", "the team immediately abandoned scientific research forever", "it provided valuable data that guided subsequent investigations", "nobody in the laboratory recorded any measurements", "the results were completely identical to what was predicted", "all the equipment had been destroyed before testing began", "B", "'Even though' zıtlığına rağmen başarısız deneyin değerli veri sağlaması (B) doğru tamamlayıcıdır.", "B2"),
                (4, "So rapidly did the population of the coastal town grow ----.", "that local schools and hospitals struggled to keep up with the demand", "because the climate was extremely harsh during the winter", "even though there were no jobs available in the region", "whereas agricultural production remained totally unchanged", "unless the municipality stopped building new roads", "A", "'So + zarf + devrik yapı ... that' sonuç bağlacı yapısıdır.", "C1"),
                (4, "Once a new antibiotic is approved by health authorities, ----.", "it is immediately banned from all hospitals and clinics", "it must still be monitored for rare side effects in the general population", "bacteria instantly lose their ability to mutate or evolve", "scientists no longer study infectious diseases", "patients are encouraged to take double doses without prescriptions", "B", "Onaylandıktan sonra bile nadir yan etkiler açısından izlenmeye devam edilmelidir (B).", "B2"),
                (4, "In order to maintain competitiveness in an increasingly globalized market, ----.", "companies must continuously innovate and adapt to changing consumer needs", "firms should ignore technological developments and stick to old methods", "businesses are advised to reduce product quality deliberately", "organizations have started closing their international departments", "managers avoid training employees on modern digital tools", "A", "Rekabet gücünü korumak için şirketlerin sürekli yenilik yapması ve uyum sağlaması (A) gerekir.", "B1"),
                (4, "Not until the final report was released by the independent auditors ----.", "did the shareholders realize the true scale of the financial crisis", "the company has already solved all of its debt problems", "employees were receiving huge bonuses every month", "everyone knew the exact figures from the very beginning", "the stock price stayed completely frozen for ten years", "A", "'Not until' cümle başında geldiğinde ana cümle devrik (did the shareholders realize) olur.", "C1"),
                (4, "Whereas some species rely on sharp vision to locate their prey, ----.", "others depend primarily on an acute sense of smell or hearing", "eagles can spot a small mouse from hundreds of meters in the air", "predators generally play a vital role in balancing ecosystems", "hawks often hunt during the brightest hours of the day", "eyesight is considered the most important sense for all birds", "A", "'Whereas' zıtlığıyla görmeye güvenen türlere karşılık koku/işitmeye güvenen diğerleri (A) verilir.", "B2"),

                // --- TRANSLATION (57-68) ---
                (5, "Although technology has made communication faster than ever before, it has not necessarily made human relationships deeper.", "Teknoloji iletişimi her zamankinden daha hızlı hale getirse de insan ilişkilerini mutlaka daha derin hale getirmemiştir.", "Teknoloji iletişimi hızlandırmıştır ancak insan ilişkilerini her zaman olumsuz etkilemiştir.", "İletişimin teknolojiyle hızlanması insan ilişkilerinin derinleşmesini tamamen engellemiştir.", "İnsan ilişkilerinin derinleşmesi için teknolojinin iletişimi daha da hızlandırması gerekmektedir.", "Teknoloji sayesinde iletişim hızlanmış olsa da insanlar yüz yüze görüşmeyi tamamen bırakmıştır.", "A", "'Although' (...sa da / -e rağmen) ve 'not necessarily' (mutlaka ... değildir) ifadelerini tam karşılayan seçenek A'dır.", "B2"),
                (5, "Regular reading not only expands one's vocabulary but also enhances critical thinking and empathy.", "Düzenli okuma yalnızca kişinin kelime dağarcığını geliştirmekle kalmaz, aynı zamanda eleştirel düşünme ve empatiyi de güçlendirir.", "Düzenli okumanın en önemli faydası kelime dağarcığını hızlı bir şekilde artırmasıdır.", "Eleştirel düşünme ve empati sadece düzenli kitap okuyan kişilerde görülen özelliklerdir.", "Kelime dağarcığını geliştirmek için düzenli okuma yapmak zorunlu bir adımdır.", "Düzenli okuma hem kelime bilgisini hem de yazma hızını doğrudan azaltmaktadır.", "A", "'not only ... but also' kalıbı 'yalnızca ... değil, aynı zamanda ...' olarak A seçeneğinde doğru verilmiştir.", "B1"),
                (5, "Bilim insanları, iklim değişikliğinin etkilerini azaltmak için yenilenebilir enerji kaynaklarına yapılan yatırımların artırılması gerektiğini vurguluyor.", "Scientists emphasize that investments in renewable energy sources must be increased to mitigate the effects of climate change.", "Scientists believe that renewable energy sources have already solved the problem of climate change.", "To increase investments in renewable energy, scientists are trying to stop climate change completely.", "Climate change has forced scientists to abandon all renewable energy investments immediately.", "Investments in renewable energy are considered unnecessary by scientists studying climate change.", "A", "Özne 'Scientists', yüklem 'emphasize that', gereklilik 'must be increased' tam olarak A'da yer alır.", "B2"),
                (5, "The discovery of penicillin in 1928 revolutionized modern medicine by allowing doctors to treat previously fatal bacterial infections.", "1928'de penisilinin keşfi, doktorların daha önce ölümcül olan bakteriyel enfeksiyonları tedavi etmesine olanak tanıyarak modern tıpta devrim yarattı.", "Modern tıp, 1928 yılında penisilinin keşfedilmesiyle birlikte tüm hastalıkları tamamen ortadan kaldırdı.", "Penisilin 1928'de keşfedildi ancak doktorlar onu bakteriyel enfeksiyonlarda kullanmayı reddetti.", "Daha önce ölümcül olan bakteriyel enfeksiyonlar sadece 1928'den önce tedavi edilebiliyordu.", "Doktorlar 1928'de modern tıpta devrim yaratmak için yeni bakteriyel enfeksiyonlar keşfettiler.", "A", "'revolutionized' (devrim yarattı) ve 'by allowing' (olanak tanıyarak) yapıları A seçeneğinde tam karşılanır.", "B2"),
                (5, "Yabancı bir dil öğrenmek, sadece kariyer fırsatlarını artırmakla kalmaz, aynı zamanda farklı kültürleri anlama becerimizi de geliştirir.", "Learning a foreign language not only increases career opportunities but also improves our ability to understand different cultures.", "Learning a foreign language is only useful for people who want to find a better career.", "To understand different cultures, one must learn at least two foreign languages fluently.", "Career opportunities have declined because fewer people are learning foreign languages today.", "Understanding different cultures makes it much easier to forget one's native language.", "A", "'sadece ... kalmaz, aynı zamanda ...' -> 'not only ... but also' tam karşılığı A'dır.", "B1"),
                (5, "Despite facing severe financial difficulties during his youth, he eventually became one of the most influential scientists of his generation.", "Gençliğinde ciddi maddi zorluklarla karşılaşmasına rağmen, sonunda kuşağının en etkili bilim insanlarından biri oldu.", "Gençliğinde çok zengin olduğu için kuşağının en etkili bilim insanı olmayı kolayca başardı.", "Maddi zorluklar nedeniyle bilim insanı olma hayalini genç yaşta tamamen terk etti.", "Kuşağının en etkili bilim insanı olmasına rağmen maddi zorluklardan hiç kurtulamadı.", "Gençlik yıllarında karşılaştığı maddi zorluklar onun bilim dünyasındaki etkisini azalttı.", "A", "'Despite facing' (karşılaşmasına rağmen) ve 'eventually became' (sonunda oldu) tam olarak A'da verilmiştir.", "B2"),
                (5, "Küreselleşme sayesinde bilgi ve teknoloji dünya genelinde her zamankinden çok daha hızlı yayılmaktadır.", "Thanks to globalization, information and technology are spreading much faster across the world than ever before.", "Globalization has prevented information and technology from spreading quickly across the world.", "Information and technology are the only reasons why globalization started in the first place.", "Across the world, technology is spreading much more slowly because of globalization.", "Without globalization, information would spread faster than technology across the world.", "A", "'Thanks to globalization' -> 'Küreselleşme sayesinde' ve 'much faster than ever before' A'da birebirdir.", "B1"),
                (5, "Unless urgent steps are taken to protect endangered species, many unique animals may vanish within a few decades.", "Nesli tükenmekte olan türleri korumak için acil adımlar atılmadıkça, birçok eşsiz hayvan birkaç on yıl içinde yok olabilir.", "Nesli tükenmekte olan türleri korumak için acil adımlar atıldığı için tüm hayvanlar güvendedir.", "Birçok eşsiz hayvan birkaç on yıl içinde yok olsa bile acil adımlar atılmayacaktır.", "Türlerin korunması için atılan adımlar sayesinde hiçbir hayvan yok olma tehlikesiyle karşı karşıya değildir.", "Eşsiz hayvanları korumak yalnızca birkaç on yıl sonra mümkün hale gelecektir.", "A", "'Unless ... are taken' (atılmadıkça) ve 'may vanish' (yok olabilir) tam karşılığı A'dır.", "B2"),
                (5, "History shows that civilizations that fail to adapt to environmental changes are far more likely to collapse.", "Tarih, çevresel değişikliklere uyum sağlayamayan uygarlıkların çökme olasılığının çok daha yüksek olduğunu göstermektedir.", "Tarihe göre tüm uygarlıklar çevresel değişikliklere mükemmel bir şekilde uyum sağlamıştır.", "Çevresel değişiklikler uygarlıkların çökmesini değil, aksine güçlenmesini sağlamaktadır.", "Uyum sağlayabilen uygarlıkların çökme olasılığı tarih boyunca her zaman daha yüksek olmuştur.", "Tarihçiler, çevresel değişikliklerin uygarlıklar üzerinde hiçbir etkisi olmadığını kanıtlamıştır.", "A", "'fail to adapt' (uyum sağlayamayan) ve 'far more likely to collapse' (çökme olasılığı çok daha yüksek) A'dadır.", "C1"),
                (5, "Bir araştırmaya göre, yeterli miktarda su içmek gün boyunca dikkat seviyesini ve fiziksel performansı belirgin şekilde artırmaktadır.", "According to a study, drinking sufficient water significantly boosts attention levels and physical performance throughout the day.", "A study claims that drinking too much water harms physical performance during the day.", "Attention levels are completely independent of how much water a person drinks daily.", "According to a study, physical performance decreases whenever people drink water.", "Drinking sufficient water only helps attention levels late at night according to a study.", "A", "'According to a study' (Bir araştırmaya göre) ve 'significantly boosts' (belirgin şekilde artırır) A'dadır.", "B1"),
                (5, "While some people view automation as a threat to employment, others argue that it creates entirely new categories of jobs.", "Bazı insanlar otomasyonu istihdam için bir tehdit olarak görürken, diğerleri bunun tamamen yeni iş kategorileri yarattığını savunuyor.", "Otomasyonun istihdam için kesinlikle büyük bir tehdit olduğu herkes tarafından kabul ediliyor.", "Yeni iş kategorileri yaratabilmek için otomasyonun tamamen durdurulması gerektiği savunuluyor.", "İstihdamın azalmasına rağmen otomasyonun yeni işler yaratması kimseyi ilgilendirmiyor.", "Bazı insanlar yeni iş kategorileri yaratmak amacıyla otomasyona karşı çıkıyor.", "A", "'While' (...-ken), 'view as a threat' (tehdit olarak görmek), 'others argue' (diğerleri savunuyor) tam olarak A'da.", "B2"),
                (5, "Yeterli uyku alamayan öğrencilerin sınavlarda karmaşık problemleri çözmekte daha fazla zorlandığı bilinmektedir.", "It is known that students who do not get enough sleep have greater difficulty solving complex problems in exams.", "Students who sleep too much always fail to solve simple problems in their exams.", "Getting enough sleep guarantees that students will answer every complex exam question correctly.", "It is widely believed that complex exam problems are easier when students stay awake all night.", "Exams are designed to test whether students can solve problems without sleeping enough.", "A", "'It is known that' (bilinmektedir) ve 'have greater difficulty solving' (çözmekte daha fazla zorlandığı) A'dadır.", "B2"),

                // --- READING (69-80) ---
                (6, "[Reading 1] Many urban planners advocate for '15-minute cities', where residents can access work, school, healthcare, and shopping within a short walk or bike ride. The main goal is to reduce car dependency, lower carbon emissions, and strengthen local communities.\n\nAccording to the passage, what is the primary aim of 15-minute cities?", "To completely ban bicycles from urban centers", "To force residents to move away from local communities", "To decrease reliance on cars and cut carbon emissions", "To build larger shopping malls on the outskirts of towns", "To double the daily commuting time for office workers", "C", "Parçada temel amacın 'reduce car dependency, lower carbon emissions' (araba bağımlılığını ve karbon salımını azaltmak) olduğu açıkça belirtilir.", "B1"),
                (6, "[Reading 1] Many urban planners advocate for '15-minute cities', where residents can access work, school, healthcare, and shopping within a short walk or bike ride.\n\nWhich of the following is NOT mentioned as a service accessible within 15 minutes?", "Schools", "Healthcare", "Shopping", "International airports", "Workplaces", "D", "Okul, sağlık, alışveriş ve iş yerleri sayılmıştır; uluslararası havalimanlarından bahsedilmemiştir.", "B1"),
                (6, "[Reading 1] The main goal is to reduce car dependency, lower carbon emissions, and strengthen local communities.\n\nThe word 'advocate' in the first sentence is closest in meaning to ----.", "criticize", "support", "abandon", "delay", "ignore", "B", "'advocate for' bir fikri 'savunmak / desteklemek' (support) anlamına gelir.", "B2"),
                (6, "[Reading 2] Deep-sea ecosystems rely on chemosynthesis rather than photosynthesis because sunlight cannot penetrate beyond a certain depth. Specialized bacteria convert chemicals like hydrogen sulfide from hydrothermal vents into energy, forming the base of the food chain.\n\nWhy do deep-sea organisms NOT use photosynthesis?", "Because there is too much sunlight underwater", "Because sunlight cannot reach those extreme depths", "Because hydrothermal vents block all oxygen in the ocean", "Because bacteria prefer eating plastic waste instead", "Because deep-sea temperatures are always above boiling", "B", "Güneş ışığı belirli bir derinliğin ötesine ulaşamadığı için (cannot penetrate beyond a certain depth) fotosentez yapılamaz.", "B2"),
                (6, "[Reading 2] Specialized bacteria convert chemicals like hydrogen sulfide from hydrothermal vents into energy, forming the base of the food chain.\n\nWhat forms the base of the deep-sea food chain?", "Large predatory whales", "Floating green algae", "Specialized bacteria performing chemosynthesis", "Sunlight reflected from ships", "Salt crystals from the surface", "C", "Kimyasalları enerjiye dönüştüren özelleşmiş bakteriler besin zincirinin temelini oluşturur.", "B2"),
                (6, "[Reading 2] Deep-sea ecosystems rely on chemosynthesis rather than photosynthesis.\n\nThe phrase 'rely on' can best be replaced by ----.", "depend on", "stay away from", "give up on", "look down on", "run out of", "A", "'rely on' ve 'depend on' eş anlamlıdır ('dayanmak / bağlı olmak').", "B1"),
                (6, "[Reading 3] Bilingualism offers cognitive benefits beyond simply speaking two languages. Studies suggest that regularly switching between languages strengthens the brain's executive control system, which helps with multitasking, focus, and problem-solving—and may even delay the onset of dementia.\n\nAccording to the passage, switching between two languages helps strengthen ----.", "physical muscle mass", "the brain's executive control system", "short-term memory loss", "the ability to sleep for ten hours", "hearing sensitivity in loud rooms", "B", "Metinde iki dil arasında geçiş yapmanın 'brain's executive control system' (beynin yürütücü kontrol sistemini) güçlendirdiği ifade edilir.", "B2"),
                (6, "[Reading 3] ...and may even delay the onset of dementia.\n\nIt can be inferred from the passage that bilingualism ----.", "only benefits young children under the age of five", "has potential long-term protective effects on brain health", "makes multitasking much more difficult for adults", "completely cures all neurological diseases overnight", "prevents people from learning a third language", "B", "Demansın başlangıcını geciktirebileceği için beyin sağlığı üzerinde uzun vadeli koruyucu etkileri olduğu çıkarılabilir.", "C1"),
                (6, "[Reading 3] ...may even delay the onset of dementia.\n\nThe word 'onset' is closest in meaning to ----.", "end", "beginning", "cure", "refusal", "mistake", "B", "'onset' bir hastalığın veya durumun 'başlangıcı' (beginning) anlamına gelir.", "C1"),
                (6, "[Reading 4] In 1869, Dmitri Mendeleev organized the known chemical elements into the periodic table based on their atomic weight and properties. Remarkably, he left empty spaces for elements that had not yet been discovered, accurately predicting their characteristics years before scientists found them.\n\nWhat was remarkable about Mendeleev's periodic table?", "He only included elements discovered in the 20th century", "He left gaps for undiscovered elements and predicted their properties", "He ignored atomic weights completely during his research", "He refused to share his table with other scientists", "He removed all metals from his original classification", "B", "Henüz keşfedilmemiş elementler için boşluk bırakıp özelliklerini önceden doğru tahmin etmesi dikkat çekici bulunmuştur.", "B2"),
                (6, "[Reading 4] Remarkably, he left empty spaces for elements that had not yet been discovered...\n\nThe word 'accurately' in the passage is closest in meaning to ----.", "falsely", "slowly", "precisely", "rarely", "casually", "C", "'accurately' = 'doğru/kesin bir şekilde' (precisely).", "B2"),
                (6, "[Reading 4] In 1869, Dmitri Mendeleev organized the known chemical elements into the periodic table.\n\nWhat is the main topic of the passage?", "How modern smartphones use rare earth metals", "The life and childhood hobbies of Dmitri Mendeleev", "Mendeleev's creation and foresight in the periodic table", "Why chemistry should not be taught in high schools", "The dangers of toxic chemical experiments in 1869", "C", "Parça temel olarak Mendeleyev'in periyodik tabloyu oluşturmasını ve öngörüsünü (C) anlatır.", "B1")
            };

            using (var transaction = conn.BeginTransaction())
            {
                string insertSql = @"
                    INSERT INTO Sorular (KategoriId, SoruMetni, SecenekA, SecenekB, SecenekC, SecenekD, SecenekE, DogruCevap, CozumAciklamasi, ZorlukSeviyesi)
                    VALUES (@kat, @soru, @a, @b, @c, @d, @e, @dogru, @aciklama, @zorluk)";

                using (var cmd = new SqliteCommand(insertSql, conn, transaction))
                {
                    var pKat = cmd.Parameters.Add("@kat", SqliteType.Integer);
                    var pSoru = cmd.Parameters.Add("@soru", SqliteType.Text);
                    var pA = cmd.Parameters.Add("@a", SqliteType.Text);
                    var pB = cmd.Parameters.Add("@b", SqliteType.Text);
                    var pC = cmd.Parameters.Add("@c", SqliteType.Text);
                    var pD = cmd.Parameters.Add("@d", SqliteType.Text);
                    var pE = cmd.Parameters.Add("@e", SqliteType.Text);
                    var pDogru = cmd.Parameters.Add("@dogru", SqliteType.Text);
                    var pAciklama = cmd.Parameters.Add("@aciklama", SqliteType.Text);
                    var pZorluk = cmd.Parameters.Add("@zorluk", SqliteType.Text);

                    foreach (var s in sorular)
                    {
                        pKat.Value = s.KatId;
                        pSoru.Value = s.Metin;
                        pA.Value = s.A;
                        pB.Value = s.B;
                        pC.Value = s.C;
                        pD.Value = s.D;
                        pE.Value = s.E;
                        pDogru.Value = s.Dogru;
                        pAciklama.Value = s.Aciklama;
                        pZorluk.Value = s.Zorluk;
                        cmd.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
            }
        }
    }
}