using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Telifsiz, özgün A1/A2 İngilizce kelime, düzensiz fiil ve okuma metni
/// başlangıç verilerini idempotent olarak yükler. Mevcut kullanıcı kartlarını
/// ve SRS ilerlemesini asla ezmez.
/// </summary>
public sealed class EnglishSeedService(EntityRepository repository)
{
    private sealed record WordSeed(
        string Level, string Front, string Back, string WordType,
        string Ipa, string Pronunciation, string ExampleEn, string ExampleTr);

    private sealed record VerbSeed(
        string Base, string Past, string Participle, string MeaningTr,
        string ExampleEn, string ExampleTr);

    private sealed record ReadingSeed(
        string StableKey, string Level, string Title, int SortOrder, string Body,
        IReadOnlyList<QuestionSeed> Questions);

    private sealed record QuestionSeed(
        string Prompt, string OptionA, string OptionB, string OptionC, string OptionD,
        string CorrectOption, string Explanation);

    private static readonly WordSeed[] Words =
    [
        new("A1", "morning", "sabah", "noun", "/ˈmɔːnɪŋ/", "mornin", "I study every morning.", "Her sabah ders çalışırım."),
        new("A1", "notebook", "defter", "noun", "/ˈnəʊtbʊk/", "noutbuk", "Write new words in your notebook.", "Yeni kelimeleri defterine yaz."),
        new("A1", "library", "kütüphane", "noun", "/ˈlaɪbrəri/", "laybrıri", "The library is quiet today.", "Kütüphane bugün sessiz."),
        new("A1", "teacher", "öğretmen", "noun", "/ˈtiːtʃə/", "tiçır", "Our teacher explains clearly.", "Öğretmenimiz açıkça anlatır."),
        new("A1", "student", "öğrenci", "noun", "/ˈstjuːdənt/", "styudınt", "Every student needs a plan.", "Her öğrencinin bir plana ihtiyacı vardır."),
        new("A1", "question", "soru", "noun", "/ˈkwestʃən/", "kuesçın", "Read the question carefully.", "Soruyu dikkatlice oku."),
        new("A1", "answer", "cevap", "noun", "/ˈɑːnsə/", "ansır", "Check your answer twice.", "Cevabını iki kez kontrol et."),
        new("A1", "lesson", "ders", "noun", "/ˈlesən/", "lesın", "This lesson takes twenty minutes.", "Bu ders yirmi dakika sürer."),
        new("A1", "friend", "arkadaş", "noun", "/frend/", "frend", "My friend lives near the park.", "Arkadaşım parkın yakınında yaşıyor."),
        new("A1", "family", "aile", "noun", "/ˈfæməli/", "femili", "My family eats dinner together.", "Ailem akşam yemeğini birlikte yer."),
        new("A1", "water", "su", "noun", "/ˈwɔːtə/", "votır", "Drink enough water while studying.", "Çalışırken yeterince su iç."),
        new("A1", "coffee", "kahve", "noun", "/ˈkɒfi/", "kofi", "She drinks black coffee in the morning.", "Sabahları sade kahve içer."),
        new("A1", "window", "pencere", "noun", "/ˈwɪndəʊ/", "vindou", "Open the window for fresh air.", "Temiz hava için pencereyi aç."),
        new("A1", "table", "masa", "noun", "/ˈteɪbəl/", "teybıl", "The books are on the table.", "Kitaplar masanın üzerinde."),
        new("A1", "chair", "sandalye", "noun", "/tʃeə/", "çeır", "Sit on a comfortable chair.", "Rahat bir sandalyeye otur."),
        new("A1", "clock", "saat (duvar/masa)", "noun", "/klɒk/", "klok", "Look at the clock on the wall.", "Duvardaki saate bak."),
        new("A1", "daily", "günlük", "adjective", "/ˈdeɪli/", "deyli", "A daily routine builds focus.", "Günlük rutin odak oluşturur."),
        new("A1", "easy", "kolay", "adjective", "/ˈiːzi/", "izi", "The first exercise is easy.", "İlk alıştırma kolaydır."),
        new("A1", "difficult", "zor", "adjective", "/ˈdɪfɪkəlt/", "difikılt", "Do not skip difficult topics.", "Zor konuları atlama."),
        new("A1", "early", "erken", "adverb", "/ˈɜːli/", "örli", "I wake up early on weekdays.", "Hafta içi erken uyanırım."),
        new("A1", "always", "her zaman", "adverb", "/ˈɔːlweɪz/", "olveys", "Always review your mistakes.", "Hatalarını her zaman gözden geçir."),
        new("A1", "usually", "genellikle", "adverb", "/ˈjuːʒuəli/", "yujuali", "We usually walk to school.", "Genellikle okula yürürüz."),
        new("A1", "never", "asla", "adverb", "/ˈnevə/", "nevır", "Never give up after one error.", "Tek bir hatadan sonra asla vazgeçme."),
        new("A1", "read", "okumak", "verb", "/riːd/", "rid", "I read ten pages before sleep.", "Uyumadan önce on sayfa okurum."),
        new("A1", "write", "yazmak", "verb", "/raɪt/", "rayt", "Write short notes in your own words.", "Kendi cümlelerinle kısa notlar yaz."),
        new("A1", "listen", "dinlemek", "verb", "/ˈlɪsən/", "lisın", "Listen to the example sentence.", "Örnek cümleyi dinle."),
        new("A1", "learn", "öğrenmek", "verb", "/lɜːn/", "lörn", "You learn faster with repetition.", "Tekrarla daha hızlı öğrenirsin."),
        new("A1", "remember", "hatırlamak", "verb", "/rɪˈmembə/", "rimembır", "I remember the main rule now.", "Şimdi temel kuralı hatırlıyorum."),
        new("A1", "open", "açmak", "verb", "/ˈəʊpən/", "opın", "Open the first chapter.", "İlk bölümü aç."),
        new("A1", "close", "kapatmak", "verb", "/kləʊz/", "klouz", "Close unrelated tabs while studying.", "Çalışırken ilgisiz sekmeleri kapat."),
        new("A2", "achieve", "başarmak", "verb", "/əˈtʃiːv/", "açiv", "Small steps help you achieve big goals.", "Küçük adımlar büyük hedefleri başarmaya yardım eder."),
        new("A2", "improve", "geliştirmek", "verb", "/ɪmˈpruːv/", "impruv", "Practice helps improve your speed.", "Alıştırma yapmak hızını geliştirmeye yardım eder."),
        new("A2", "prepare", "hazırlanmak", "verb", "/prɪˈpeə/", "pripeır", "Prepare a quiet desk before you start.", "Başlamadan önce sessiz bir masa hazırla."),
        new("A2", "compare", "karşılaştırmak", "verb", "/kəmˈpeə/", "kımpeır", "Compare your solution with the key.", "Çözümünü cevap anahtarıyla karşılaştır."),
        new("A2", "explain", "açıklamak", "verb", "/ɪkˈspleɪn/", "ikspleyn", "Try to explain the rule aloud.", "Kuralı sesli açıklamayı dene."),
        new("A2", "decide", "karar vermek", "verb", "/dɪˈsaɪd/", "disayd", "Decide your priority for today.", "Bugün için önceliğine karar ver."),
        new("A2", "discover", "keşfetmek", "verb", "/dɪˈskʌvə/", "diskavır", "You will discover patterns in tests.", "Testlerde örüntüler keşfedeceksin."),
        new("A2", "focus", "odaklanmak", "verb", "/ˈfəʊkəs/", "fokıs", "Focus on one topic for twenty-five minutes.", "Yirmi beş dakika tek konuya odaklan."),
        new("A2", "habit", "alışkanlık", "noun", "/ˈhæbɪt/", "hebit", "Reading daily is a useful habit.", "Her gün okumak faydalı bir alışkanlıktır."),
        new("A2", "goal", "hedef", "noun", "/ɡəʊl/", "gol", "Set a clear weekly goal.", "Net bir haftalık hedef belirle."),
        new("A2", "mistake", "hata", "noun", "/mɪˈsteɪk/", "misteyk", "Every mistake shows what to review.", "Her hata neyi tekrar edeceğini gösterir."),
        new("A2", "progress", "ilerleme", "noun", "/ˈprəʊɡres/", "prougres", "Track your weekly progress.", "Haftalık ilerlemeni takip et."),
        new("A2", "schedule", "program / çizelge", "noun", "/ˈʃedjuːl/", "şedyul", "Check your schedule every Sunday.", "Her pazar programını kontrol et."),
        new("A2", "reason", "neden / sebep", "noun", "/ˈriːzən/", "rizın", "Write the reason for the error.", "Hatanın nedenini yaz."),
        new("A2", "result", "sonuç", "noun", "/rɪˈzʌlt/", "rizalt", "Look closely at the test result.", "Test sonucuna yakından bak."),
        new("A2", "memory", "hafıza", "noun", "/ˈmeməri/", "memori", "Active recall makes memory stronger.", "Aktif hatırlama hafızayı güçlendirir."),
        new("A2", "sentence", "cümle", "noun", "/ˈsentəns/", "sentıns", "Use the new word in a sentence.", "Yeni kelimeyi bir cümlede kullan."),
        new("A2", "meaning", "anlam", "noun", "/ˈmiːnɪŋ/", "minin", "Guess the meaning from the context.", "Anlamı bağlamdan tahmin et."),
        new("A2", "useful", "faydalı", "adjective", "/ˈjuːsfəl/", "yusfıl", "Short summaries are very useful.", "Kısa özetler çok faydalıdır."),
        new("A2", "careful", "dikkatli", "adjective", "/ˈkeəfəl/", "keırfıl", "Be careful with negative signs.", "Eksi işaretlere karşı dikkatli ol."),
        new("A2", "regular", "düzenli", "adjective", "/ˈreɡjələ/", "regyulır", "Regular practice beats last-minute cramming.", "Düzenli çalışma son dakika ezberini yener."),
        new("A2", "confident", "kendinden emin", "adjective", "/ˈkɒnfɪdənt/", "konfidınt", "She feels confident before the exam.", "Sınavdan önce kendini emin hissediyor."),
        new("A2", "quiet", "sessiz", "adjective", "/ˈkwaɪət/", "kuayıt", "Find a quiet corner to read.", "Okumak için sessiz bir köşe bul."),
        new("A2", "similar", "benzer", "adjective", "/ˈsɪmɪlə/", "similır", "Solve two similar problems.", "İki benzer problem çöz."),
        new("A2", "different", "farklı", "adjective", "/ˈdɪfrənt/", "difrınt", "Try a different method next time.", "Bir dahaki sefere farklı bir yöntem dene."),
        new("A2", "enough", "yeterli", "determiner", "/ɪˈnʌf/", "inaf", "Give yourself enough time to rest.", "Kendine dinlenmek için yeterli süre ver."),
        new("A2", "quickly", "hızlıca", "adverb", "/ˈkwɪkli/", "kuikli", "Scan the title quickly first.", "Önce başlığa hızlıca göz at."),
        new("A2", "clearly", "açıkça", "adverb", "/ˈklɪəli/", "klirli", "Write the steps clearly on paper.", "Adımları kâğıda açıkça yaz."),
        new("A2", "together", "birlikte", "adverb", "/təˈɡeðə/", "tugedır", "We solved the puzzle together.", "Bulmacayı birlikte çözdük."),
        new("A2", "important", "önemli", "adjective", "/ɪmˈpɔːtənt/", "importınt", "Underline the important keywords.", "Önemli anahtar kelimelerin altını çiz.")
    ];

    private static readonly VerbSeed[] Verbs =
    [
        new("be", "was / were", "been", "olmak", "I was ready for the test.", "Teste hazırdım."),
        new("begin", "began", "begun", "başlamak", "She began studying at eight.", "Saat sekizde çalışmaya başladı."),
        new("break", "broke", "broken", "kırmak / bozmak", "He broke his old pencil.", "Eski kalemini kırdı."),
        new("bring", "brought", "brought", "getirmek", "Bring your notebook tomorrow.", "Yarın defterini getir."),
        new("build", "built", "built", "inşa etmek / kurmak", "They built a steady habit.", "Sağlam bir alışkanlık kurdular."),
        new("buy", "bought", "bought", "satın almak", "I bought a new grammar book.", "Yeni bir dilbilgisi kitabı aldım."),
        new("choose", "chose", "chosen", "seçmek", "Choose the best answer.", "En iyi cevabı seç."),
        new("come", "came", "come", "gelmek", "He came to the library early.", "Kütüphaneye erken geldi."),
        new("do", "did", "done", "yapmak", "I did twenty practice problems.", "Yirmi alıştırma sorusu çözdüm."),
        new("drink", "drank", "drunk", "içmek", "She drank tea during the break.", "Molada çay içti."),
        new("drive", "drove", "driven", "sürmek", "He drove to the campus.", "Kampüse arabayla gitti."),
        new("eat", "ate", "eaten", "yemek", "We ate breakfast before class.", "Dersten önce kahvaltı yaptık."),
        new("fall", "fell", "fallen", "düşmek", "The book fell off the desk.", "Kitap masadan düştü."),
        new("feel", "felt", "felt", "hissetmek", "I felt calm after reviewing.", "Tekrar yaptıktan sonra sakin hissettim."),
        new("find", "found", "found", "bulmak", "She found the solution quickly.", "Çözümü hızlıca buldu."),
        new("forget", "forgot", "forgotten", "unutmak", "I forgot the second formula.", "İkinci formülü unuttum."),
        new("get", "got", "got / gotten", "almak / edinmek", "He got a high score.", "Yüksek bir puan aldı."),
        new("give", "gave", "given", "vermek", "The teacher gave clear feedback.", "Öğretmen açık geri bildirim verdi."),
        new("go", "went", "gone", "gitmek", "They went home after study.", "Çalışmadan sonra eve gittiler."),
        new("have", "had", "had", "sahip olmak", "We had a productive session.", "Verimli bir oturum yaptık."),
        new("know", "knew", "known", "bilmek", "I knew the answer immediately.", "Cevabı hemen bildim."),
        new("learn", "learnt / learned", "learnt / learned", "öğrenmek", "She learnt ten new verbs.", "On yeni fiil öğrendi."),
        new("leave", "left", "left", "ayrılmak / bırakmak", "Do not leave empty questions unchecked.", "Boş soruları kontrolsüz bırakma."),
        new("make", "made", "made", "yapmak / üretmek", "He made a summary sheet.", "Bir özet sayfası hazırladı."),
        new("read", "read", "read", "okumak", "I read the passage twice.", "Parçayı iki kez okudum."),
        new("run", "ran", "run", "koşmak / çalıştırmak", "She ran through the flashcards.", "Kartların üzerinden hızlıca geçti."),
        new("say", "said", "said", "söylemek", "He said the word aloud.", "Kelimeyi sesli söyledi."),
        new("see", "saw", "seen", "görmek", "I saw this pattern yesterday.", "Bu örüntüyü dün gördüm."),
        new("speak", "spoke", "spoken", "konuşmak", "We spoke English for ten minutes.", "On dakika İngilizce konuştuk."),
        new("take", "took", "taken", "almak / götürmek", "Take a short break after each block.", "Her bloktan sonra kısa bir mola ver."),
        new("think", "thought", "thought", "düşünmek", "Think about why the answer works.", "Cevabın neden doğru olduğunu düşün."),
        new("write", "wrote", "written", "yazmak", "She wrote three example sentences.", "Üç örnek cümle yazdı.")
    ];

    private static readonly ReadingSeed[] Readings =
    [
        new(
            "en-read-a1-morning-desk", "A1", "A Calm Morning Desk", 1,
            "Every weekday morning, Emre wakes up early and opens his window. " +
            "He drinks a glass of water and sits on his chair at a quiet table. " +
            "First, he checks his daily schedule in his notebook. He does not start with difficult topics right away. " +
            "Instead, he reads ten easy English words and writes one short sentence for each word. " +
            "Before school, Emre feels ready and calm because his plan is clear.",
            [
                new("What does Emre do right after he wakes up?",
                    "He opens his window and drinks water", "He watches television",
                    "He runs to the library", "He writes a long essay", "A",
                    "Metne göre Emre erken uyanır, pencereyi açar ve bir bardak su içer."),
                new("How does Emre begin his study?",
                    "With the hardest test", "With ten easy English words",
                    "By calling his friend", "By sleeping again", "B",
                    "Zor konularla hemen başlamaz; önce on kolay İngilizce kelime okur."),
                new("Why does Emre feel calm before school?",
                    "Because he has no homework", "Because his friend helps him",
                    "Because his plan is clear", "Because it is Sunday", "C",
                    "Son cümlede planı net olduğu için kendini hazır ve sakin hissettiği belirtilir.")
            ]),
        new(
            "en-read-a1-library-afternoon", "A1", "Afternoon at the Library", 2,
            "Selin usually goes to the library with her friend Deniz after lessons. " +
            "They find a quiet corner near the window. Selin opens her notebook and reviews yesterday's mistakes. " +
            "When she does not remember a word meaning, she checks her word list and writes an example. " +
            "Deniz reads a short story and underlines important verbs. " +
            "At five o'clock, they close their books and walk home together.",
            [
                new("Where do Selin and Deniz sit?",
                    "In a noisy cafe", "Near the library window",
                    "At Selin's kitchen table", "In the school garden", "B",
                    "Kütüphanede pencere kenarında sessiz bir köşe bulurlar."),
                new("What does Selin do when she forgets a word?",
                    "She skips the page", "She goes home early",
                    "She checks her word list and writes an example", "She asks the bus driver", "C",
                    "Kelimeyi hatırlamadığında kelime listesine bakar ve bir örnek yazar."),
                new("When do they walk home?",
                    "At eight in the morning", "At noon",
                    "At five o'clock", "At midnight", "C",
                    "Saat beşte kitaplarını kapatıp birlikte eve yürürler.")
            ]),
        new(
            "en-read-a2-active-recall", "A2", "Why Short Reviews Beat Cramming", 1,
            "Many students try to learn fifty new words in a single evening before an exam. " +
            "At first, the list looks familiar, so they feel confident. However, two days later, most meanings disappear from memory. " +
            "Research on memory shows a different path: short, regular sessions work much better. " +
            "When you test yourself on ten words today and review only your mistakes three days later, your brain works harder to recall the answer. " +
            "That small effort makes the connection stronger and helps you achieve lasting progress.",
            [
                new("What is the main problem with learning fifty words in one night?",
                    "Books do not have fifty words", "Most meanings fade quickly after a couple of days",
                    "Teachers forbid evening study", "Short lists take more time", "B",
                    "Başta tanıdık gelse de birkaç gün sonra çoğu anlam hafızadan silinir."),
                new("What happens when you review mistakes after a few days?",
                    "Your brain makes a small recall effort that strengthens memory",
                    "You forget the old words immediately",
                    "You no longer need example sentences",
                    "Your progress stops completely", "A",
                    "Beyin cevabı geri çağırmak için çaba harcadığında bağlantı güçlenir."),
                new("Which title best fits this passage?",
                    "The History of Dictionaries", "Why Short Reviews Beat Cramming",
                    "How to Print Longer Lists", "Studying Without Notebooks", "B",
                    "Parça kısa ve düzenli tekrarların son dakika ezberinden neden üstün olduğunu anlatır.")
            ]),
        new(
            "en-read-a2-mistake-journal", "A2", "Turning Errors Into a Guide", 2,
            "A mistake on a practice test is not a failure; it is useful information. " +
            "When Tarik misses a question, he compares his work with the solution and writes the exact reason. " +
            "Sometimes he forgets a rule; other times he reads the prompt too quickly. " +
            "By grouping similar errors together, Tarik discovers which habits he needs to change. " +
            "Two weeks later, he revisits those questions and notices that his speed and accuracy both improve.",
            [
                new("How does Tarik view a mistake on a practice test?",
                    "As a reason to quit", "As useful information",
                    "As a sign to study less", "As a printing error", "B",
                    "İlk cümlede hatanın bir başarısızlık değil, faydalı bir bilgi olduğu vurgulanır."),
                new("Why does Tarik group similar errors together?",
                    "To make his notebook heavier", "To discover which habits need to change",
                    "To copy answers from friends", "To avoid reading questions", "B",
                    "Benzer hataları gruplayarak hangi çalışma alışkanlıklarını değiştirmesi gerektiğini keşfeder."),
                new("What changes after two weeks of reviewing his errors?",
                    "Only his handwriting improves", "Both his speed and accuracy improve",
                    "He stops taking practice tests", "He forgets all previous rules", "B",
                    "İki hafta sonra hem hızının hem doğruluğunun arttığını fark eder.")
            ])
    ];

    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        var dueTomorrow = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        await repository.ExecuteInTransactionAsync(async db =>
        {
            foreach (var word in Words)
            {
                var existing = await db.QueryAsync(
                    "SELECT id FROM flashcards WHERE lower(front) = lower($front) LIMIT 1;",
                    ("$front", word.Front));

                long cardId;
                if (existing.Count > 0)
                {
                    cardId = existing[0].Id;
                }
                else
                {
                    cardId = await db.InsertAsync("flashcards", new Dictionary<string, object?>
                    {
                        ["level"] = word.Level,
                        ["front"] = word.Front,
                        ["back"] = word.Back,
                        ["next_review_at"] = dueTomorrow,
                        ["review_interval_days"] = 1,
                        ["is_mastered"] = 0
                    });
                    await db.ExecuteAsync(
                        """
                        INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
                        VALUES ('flashcards', $id, 1, $due, 1)
                        ON CONFLICT(source_table, source_id) DO NOTHING;
                        """,
                        ("$id", cardId), ("$due", dueTomorrow));
                }

                await db.ExecuteAsync(
                    """
                    INSERT INTO flashcard_details
                        (flashcard_id, word_type, ipa, pronunciation, example_en, example_tr)
                    VALUES ($id, $type, $ipa, $pron, $exEn, $exTr)
                    ON CONFLICT(flashcard_id) DO NOTHING;
                    """,
                    ("$id", cardId),
                    ("$type", word.WordType),
                    ("$ipa", word.Ipa),
                    ("$pron", word.Pronunciation),
                    ("$exEn", word.ExampleEn),
                    ("$exTr", word.ExampleTr));
            }

            foreach (var verb in Verbs)
            {
                await db.ExecuteAsync(
                    """
                    INSERT INTO irregular_verbs
                        (base, past, participle, meaning_tr, example_en, example_tr)
                    VALUES ($base, $past, $part, $tr, $exEn, $exTr)
                    ON CONFLICT(base) DO NOTHING;
                    """,
                    ("$base", verb.Base),
                    ("$past", verb.Past),
                    ("$part", verb.Participle),
                    ("$tr", verb.MeaningTr),
                    ("$exEn", verb.ExampleEn),
                    ("$exTr", verb.ExampleTr));
            }

            foreach (var reading in Readings)
            {
                await db.ExecuteAsync(
                    """
                    INSERT INTO reading_texts (stable_key, level, title, body, sort_order)
                    VALUES ($key, $level, $title, $body, $order)
                    ON CONFLICT(stable_key) DO NOTHING;
                    """,
                    ("$key", reading.StableKey),
                    ("$level", reading.Level),
                    ("$title", reading.Title),
                    ("$body", reading.Body),
                    ("$order", reading.SortOrder));

                var textRows = await db.QueryAsync(
                    "SELECT id FROM reading_texts WHERE stable_key = $key LIMIT 1;",
                    ("$key", reading.StableKey));
                if (textRows.Count == 0) continue;
                var textId = textRows[0].Id;

                foreach (var question in reading.Questions)
                {
                    var existingQ = await db.QueryAsync(
                        "SELECT id FROM reading_questions WHERE text_id = $tid AND prompt = $prompt LIMIT 1;",
                        ("$tid", textId), ("$prompt", question.Prompt));
                    if (existingQ.Count > 0) continue;

                    await db.InsertAsync("reading_questions", new Dictionary<string, object?>
                    {
                        ["text_id"] = textId,
                        ["prompt"] = question.Prompt,
                        ["option_a"] = question.OptionA,
                        ["option_b"] = question.OptionB,
                        ["option_c"] = question.OptionC,
                        ["option_d"] = question.OptionD,
                        ["correct_option"] = question.CorrectOption,
                        ["explanation"] = question.Explanation
                    });
                }
            }
        }, cancellationToken);
    }
}
