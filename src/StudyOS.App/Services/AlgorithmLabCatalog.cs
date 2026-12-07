using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// 7 veri yapısı ve 7 algoritma modülünün Türkçe anlatım, gerçek hayat
/// benzetmesi, C# kod örneği, alıştırma ve mini test tanımları.
/// </summary>
public static class AlgorithmLabCatalog
{
    public static readonly IReadOnlyList<LabModuleDefinition> All =
    [
        // ── Veri Yapıları (7) ──────────────────────────────────────────────
        new(
            "array", "Array (Dizi)", "Veri Yapıları",
            "Sabit boyutlu, bellekte art arda dizilmiş aynı türden elemanlar koleksiyonudur. İndeks numarasıyla O(1) sürede doğrudan erişim sağlar.",
            "Numaralandırılmış apartman posta kutuları: 3 numaralı kutuya baştan tek tek saymadan doğrudan elini uzatabilirsin.",
            "Erişim O(1) · Arama O(n)", "O(n)",
            """
            int[] scores = { 38, 14, 27, 9, 42 };
            int third = scores[2]; // 27 -> O(1) erişim
            scores[1] = 20;        // yerinde güncelleme
            """,
            "5 elemanlı bir dizinin son elemanına indeksle nasıl erişirsin?",
            "Dizi indeksleri 0'dan başlar; 5 elemanlı dizide son indeks scores[scores.Length - 1] yani scores[4]'tür.",
            "C# dizisinde (int[]) 4. sıradaki elemana doğrudan erişimin zaman karmaşıklığı nedir?",
            "O(1)", "O(log n)", "O(n)", "O(n²)", "A",
            "Dizi bellekte bitişik tutulduğu için adres = başlangıç + indeks * boyut hesabıyla O(1) sürede erişilir."),

        new(
            "list", "List<T> (Dinamik Liste)", "Veri Yapıları",
            "İçeride bir dizi kullanır ancak dolduğunda kapasitesini otomatik olarak iki katına çıkarır. Sona ekleme amortize O(1) sürer.",
            "Sayfaları dolunca daha büyük bir klasöre aktarılan esnek not dosyası gibidir.",
            "Erişim O(1) · Sona ekleme ~O(1)", "O(n)",
            """
            var items = new List<int>(capacity: 2);
            items.Add(10);
            items.Add(20);
            items.Add(30); // Kapasite 2 -> 4 olarak büyür
            """,
            "Kapasitesi 4 olan dolu bir List<int>'e 5. eleman eklenince arka planda ne olur?",
            "Daha büyük yeni bir dizi (genellikle 8 kapasiteli) ayrılır ve eski elemanlar kopyalanır.",
            "List<T> dolduğunda yeni eleman eklemek için arka planda ne yapılır?",
            "Yalnızca son eleman silinir", "Daha büyük yeni diziye kopyalama yapılır",
            "Bağlı listeye dönüşür", "Eleman eklenmesi engellenir", "B",
            "List<T> kapasite dolduğunda daha büyük yeni dizi ayırıp mevcut elemanları kopyalar."),

        new(
            "linked-list", "Linked List (Bağlı Liste)", "Veri Yapıları",
            "Her düğüm bir veri ve sonraki düğümün adresini (referansını) taşır. Başa veya bilinen bir düğümün arkasına ekleme O(1) sürer.",
            "Hazine avı ipuçları: her zarf yalnızca bir sonraki zarfın nerede saklı olduğunu söyler.",
            "Başa ekleme O(1) · İndeks erişimi O(n)", "O(n)",
            """
            var list = new LinkedList<int>();
            list.AddLast(14);
            list.AddLast(27);
            list.AddFirst(9); // [9] -> [14] -> [27]
            """,
            "Tek yönlü bağlı listede 5. düğüme ulaşmak neden O(1) değildir?",
            "Bellekte bitişik olmadıkları için baştan (Head) başlayarak Next referanslarını tek tek izlemek gerekir.",
            "Bağlı listede başa (Head) yeni düğüm eklemenin karmaşıklığı nedir?",
            "O(1)", "O(log n)", "O(n)", "O(n log n)", "A",
            "Yalnızca yeni düğümün Next işaretçisi eski Head'e bağlanır ve Head güncellenir; bu sabit zamanlıdır."),

        new(
            "stack", "Stack (Yığın · LIFO)", "Veri Yapıları",
            "Son giren ilk çıkar (Last-In, First-Out) prensibiyle çalışır. Push ile üste eklenir, Pop ile en üstten alınır. Geri Al (Undo) ve çağrı yığını bununla çalışır.",
            "Üst üste konulan tabaklar: yeni tabağı en üste koyarsın, alırken de yine en üsttekini alırsın.",
            "Push O(1) · Pop O(1)", "O(n)",
            """
            var stack = new Stack<int>();
            stack.Push(10);
            stack.Push(25);
            int top = stack.Pop(); // 25 çıkar
            """,
            "Sırasıyla 5, 12, 8 değerleri Push edilirse iki Pop sonunda hangi değerler çıkar?",
            "Son giren 8 ilk çıkar, ardından 12 çıkar; yığında yalnızca 5 kalır.",
            "Aşağıdaki senaryolardan hangisi doğrudan Stack (LIFO) yapısına uygundur?",
            "Yazıcı kuyruğu", "Tarayıcı Geri (Undo/Back) geçmişi",
            "Alfabetik telefon rehberi", "En kısa yol grafiği", "B",
            "En son ziyaret edilen sayfa veya son yapılan işlem ilk geri alınacağı için Stack idealdir."),

        new(
            "queue", "Queue (Kuyruk · FIFO)", "Veri Yapıları",
            "İlk giren ilk çıkar (First-In, First-Out) prensibiyle çalışır. Enqueue ile arkaya eklenir, Dequeue ile önden çıkar.",
            "Fırın veya banka sırası: sıraya ilk giren kişi ilk hizmeti alır.",
            "Enqueue O(1) · Dequeue O(1)", "O(n)",
            """
            var queue = new Queue<int>();
            queue.Enqueue(10);
            queue.Enqueue(25);
            int first = queue.Dequeue(); // 10 çıkar
            """,
            "Kuyruğa sırasıyla A, B, C eklendikten sonra bir Dequeue yapılırsa önde kim kalır?",
            "A çıktığı için kuyruğun yeni önü B olur.",
            "FIFO (First-In, First-Out) kuralı hangi veri yapısını tanımlar?",
            "Stack", "Queue", "Binary Search Tree", "Hash Table", "B",
            "Queue yapısında kuyruğa ilk giren eleman Dequeue ile ilk çıkar."),

        new(
            "hash-table", "Hash Table (Karma Tablo)", "Veri Yapıları",
            "Anahtarı bir hash fonksiyonuyla kova indeksine çevirir. Çakışma (collision) az olduğunda arama ve ekleme ortalama O(1) sürer.",
            "Kelimelerin baş harfine göre ayrılmış dolaplar: 'M' rafına bakarak aradığını saniyeler içinde bulursun.",
            "Ortalama O(1) · En kötü O(n)", "O(n)",
            """
            var map = new Dictionary<int, string>();
            int bucket = 27 % 5; // örnek basit hash -> kova 2
            map[27] = "örnek";
            bool hasKey = map.ContainsKey(27);
            """,
            "İki farklı anahtar aynı kova indeksine düşerse (ör. 12 % 5 == 2 ve 27 % 5 == 2) buna ne denir?",
            "Buna çakışma (collision) denir; zincirleme (chaining) veya açık adresleme ile çözülür.",
            "Dictionary<TKey, TValue> ortalama durumda neden O(1) arama sunar?",
            "Veriyi her eklemede sıraladığı için",
            "Hash fonksiyonuyla doğrudan hedef kovayı hesapladığı için",
            "Sadece küçük sayıları tuttuğu için",
            "İkili arama yaptığı için", "B",
            "Hash fonksiyonu anahtarı doğrudan kova konumuna dönüştürür."),

        new(
            "bst", "Binary Search Tree (İkili Arama Ağacı)", "Veri Yapıları",
            "Her düğümün sol alt ağacında kendisinden küçük, sağ alt ağacında kendisinden büyük değerler bulunur. Dengeli ağaçta arama O(log n) sürer.",
            "Sayı tahmin oyunu: her soruda 'daha küçük' ya da 'daha büyük' diyerek olasılıkların yarısını elersin.",
            "Dengeli O(log n) · Dengesiz O(n)", "O(n)",
            """
            // Kök 25 iken 14 sola, 38 sağa gider:
            //      25
            //     /  \
            //   14    38
            """,
            "Kökü 25, sol çocuğu 14, sağ çocuğu 38 olan BST'ye 19 eklenirse nereye konur?",
            "19 < 25 olduğu için sola iner; 19 > 14 olduğu için 14'ün sağ çocuğu olur.",
            "İkili Arama Ağacında (BST) bir düğümün sağ alt ağacındaki değerler için hangi kural geçerlidir?",
            "Düğümden küçük olmalıdır", "Düğümden büyük olmalıdır",
            "Her zaman çift sayıdır", "Yalnızca yaprak olabilir", "B",
            "BST kuralına göre sol alt ağaçtaki anahtarlar küçük, sağ alt ağaçtaki anahtarlar büyüktür."),

        // ── Algoritmalar (7) ───────────────────────────────────────────────
        new(
            "linear-search", "Linear Search (Doğrusal Arama)", "Algoritmalar",
            "Dizinin başından sonuna kadar her elemanı sırayla kontrol eder. Sırasız dizilerde bile çalışır ancak büyük veride yavaştır.",
            "Karışık duran bir kitap rafında aradığın kitabı baştan sona tek tek kontrol etmek gibidir.",
            "En iyi O(1) · Ortalama/En kötü O(n)", "O(1)",
            """
            static int LinearSearch(int[] arr, int target)
            {
                for (int i = 0; i < arr.Length; i++)
                    if (arr[i] == target) return i;
                return -1;
            }
            """,
            "1000 elemanlı sırasız bir dizide aranan değer yoksa en fazla kaç karşılaştırma yapılır?",
            "Tüm elemanlara tek tek bakılacağı için 1000 karşılaştırma yapılır.",
            "Linear Search'ün Binary Search'e göre en önemli avantajı nedir?",
            "Daha hızlı olması", "Sırasız dizilerde de çalışabilmesi",
            "O(log n) sürmesi", "Hiç bellek kullanmaması", "B",
            "Linear Search verinin sıralı olmasını gerektirmez."),

        new(
            "binary-search", "Binary Search (İkili Arama)", "Algoritmalar",
            "Sıralı dizide her adımda orta elemana bakarak arama alanını yarıya indirir. Milyonluk dizide bile yalnızca ~20 adımda sonuca ulaşır.",
            "Kalın bir sözlükte kelime ararken tam ortayı açıp harfe göre sol veya sağ yarıyı seçmek gibidir.",
            "O(log n)", "O(1)",
            """
            static int BinarySearch(int[] sorted, int target)
            {
                int left = 0, right = sorted.Length - 1;
                while (left <= right)
                {
                    int mid = left + (right - left) / 2;
                    if (sorted[mid] == target) return mid;
                    if (sorted[mid] < target) left = mid + 1;
                    else right = mid - 1;
                }
                return -1;
            }
            """,
            "Binary Search uygulamak için ön koşul nedir?",
            "Dizinin mutlaka sıralı (örneğin küçükten büyüğe) olması gerekir.",
            "Binary Search her adımda arama aralığını nasıl küçültür?",
            "Tek tek eksiltir", "Üçte birini atar", "Yarıya böler", "Rastgele seçer", "C",
            "Orta elemanı hedefle karşılaştırıp bir yarıyı tamamen elediği için O(log n) çalışır.",
            SupportsCustomTarget: true),

        new(
            "bubble-sort", "Bubble Sort (Kabarcık Sıralama)", "Algoritmalar",
            "Yan yana duran iki elemanı karşılaştırır; soldaki büyükse yer değiştirir. Her turda en büyük eleman su kabarcığı gibi sona taşınır.",
            "Sıradaki öğrencileri boy sırasına sokarken yan yana duran iki kişiyi kıyaslayıp uzun olanı sağa geçirmek gibidir.",
            "En iyi O(n) · Ortalama/En kötü O(n²)", "O(1)",
            """
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                }
            }
            """,
            "Bubble Sort'un ilk tam turu bittiğinde dizideki hangi eleman kesin yerine yerleşir?",
            "En büyük eleman her karşılaştırmada sağa kayarak en sona oturur.",
            "Bubble Sort'un ortalama zaman karmaşıklığı nedir?",
            "O(n)", "O(n log n)", "O(n²)", "O(log n)", "C",
            "İç içe iki döngü komşu elemanları karşılaştırdığı için O(n²) sürer."),

        new(
            "selection-sort", "Selection Sort (Seçmeli Sıralama)", "Algoritmalar",
            "Kalan sırasız bölümdeki en küçük elemanı bulur ve sırasız kısmın başındaki elemanla yer değiştirir. Az takas yapar.",
            "Masadaki dağınık kartların içinden en küçüğünü seçip en sola koymak, sonra kalanlardan en küçüğünü seçmektir.",
            "O(n²)", "O(1)",
            """
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < arr.Length; j++)
                    if (arr[j] < arr[minIdx]) minIdx = j;
                (arr[i], arr[minIdx]) = (arr[minIdx], arr[i]);
            }
            """,
            "Selection Sort her dış döngü turunda en fazla kaç takas (swap) yapar?",
            "Sadece en küçük elemanı bulduktan sonra tur sonunda 1 kez takas yapar.",
            "Selection Sort her turda neyi seçer?",
            "En ortadaki elemanı", "Sırasız bölümdeki en küçük elemanı",
            "İlk iki elemanı", "Rastgele bir pivotu", "B",
            "Her adımda kalan bölümün minimumunu seçip başa koyar."),

        new(
            "insertion-sort", "Insertion Sort (Eklemeli Sıralama)", "Algoritmalar",
            "Sıradaki elemanı alır ve solundaki zaten sıralı bölümde doğru konuma kaydırarak yerleştirir. Neredeyse sıralı dizilerde çok hızlıdır.",
            "Elindeki iskambil kâğıtlarını sıralarken yeni gelen kartı solundaki sıralı kartların arasına sokmak gibidir.",
            "En iyi O(n) · Ortalama/En kötü O(n²)", "O(1)",
            """
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i], j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            """,
            "Zaten sıralı bir dizide Insertion Sort neden O(n) sürede biter?",
            "Her eleman solundakiyle karşılaştırıldığında zaten büyük olduğu için while döngüsü hiç dönmez.",
            "Insertion Sort hangi durumda çok verimli çalışır?",
            "Ters sıralı büyük dizilerde", "Küçük veya neredeyse sıralı dizilerde",
            "Sadece negatif sayılarda", "Graf aramalarında", "B",
            "Neredeyse sıralı veride kaydırma sayısı çok az olduğu için O(n)'e yaklaşır."),

        new(
            "merge-sort", "Merge Sort (Birleştirmeli Sıralama)", "Algoritmalar",
            "Böl ve yönet (Divide & Conquer) yaklaşımıyla diziyi ikiye böler, parçaları ayrı ayrı sıralar ve iki sıralı parçayı birleştirir.",
            "İki ayrı sıralı kâğıt destesini en üsttekilere bakarak tek bir sıralı deste halinde birleştirmek gibidir.",
            "O(n log n)", "O(n)",
            """
            static void MergeSort(int[] arr, int left, int right)
            {
                if (left >= right) return;
                int mid = (left + right) / 2;
                MergeSort(arr, left, mid);
                MergeSort(arr, mid + 1, right);
                Merge(arr, left, mid, right);
            }
            """,
            "Merge Sort neden her durumda (en kötü durumda bile) O(n log n) garantisi verir?",
            "Diziyi her seferinde tam ortadan ikiye böldüğü için ağaç derinliği her zaman log n kalır.",
            "Merge Sort'un ekstra bellek ihtiyacı nedir?",
            "O(1)", "O(log n)", "O(n)", "O(n²)", "C",
            "İki alt diziyi birleştirirken geçici bir yardımcı dizi kullanıldığı için O(n) ek bellek gerekir."),

        new(
            "quick-sort", "Quick Sort (Hızlı Sıralama)", "Algoritmalar",
            "Bir pivot eleman seçer; pivottan küçükleri sola, büyükleri sağa toplar (partition) ve iki tarafı özyinelemeli olarak sıralar.",
            "Öğrencileri seçilen bir rehber öğrenciye göre 'ondan kısa' ve 'ondan uzun' diye iki gruba ayırmak gibidir.",
            "Ortalama O(n log n) · En kötü O(n²)", "O(log n)",
            """
            static void QuickSort(int[] arr, int low, int high)
            {
                if (low >= high) return;
                int pivotIdx = Partition(arr, low, high);
                QuickSort(arr, low, pivotIdx - 1);
                QuickSort(arr, pivotIdx + 1, high);
            }
            """,
            "Partition (bölümleme) adımı bittiğinde pivot eleman nerede durur?",
            "Solundaki tüm elemanlar ondan küçük/eşit, sağındakiler büyük olduğu için tam kendi nihai konumundadır.",
            "Quick Sort'ta pivot seçimi sonrasında ne yapılır?",
            "Pivot diziden silinir", "Küçükler sola, büyükler sağa ayrılır",
            "Tüm elemanlar ikiye çarpılır", "Dizi ters çevrilir", "B",
            "Partition işlemi pivottan küçükleri sola, büyükleri sağa toplayarak pivotu yerine sabitler.")
    ];
}
