using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// 14 algoritma ve veri yapısı modülü için saf, deterministik adım üreteci.
/// UI'dan bağımsızdır ve her modülün adım dizisi ile sonuç dizisi doğrudan
/// test edilebilir.
/// </summary>
public static class AlgorithmStepGenerator
{
    public static readonly int[] DefaultInput = [38, 14, 27, 9, 42, 18];
    public const int DefaultTarget = 27;

    public static IReadOnlyList<AlgorithmStep> Generate(
        string moduleKey,
        IReadOnlyList<int>? customInput = null,
        int target = DefaultTarget)
    {
        var input = (customInput is { Count: >= 2 } ? customInput.Take(12).ToArray() : DefaultInput.ToArray());
        return moduleKey switch
        {
            "array" => GenerateArraySteps(input),
            "list" => GenerateListSteps(input),
            "linked-list" => GenerateLinkedListSteps(input),
            "stack" => GenerateStackSteps(input),
            "queue" => GenerateQueueSteps(input),
            "hash-table" => GenerateHashTableSteps(input),
            "bst" => GenerateBstSteps(input),
            "linear-search" => GenerateLinearSearchSteps(input, target),
            "binary-search" => GenerateBinarySearchSteps(input, target),
            "bubble-sort" => GenerateBubbleSortSteps(input),
            "selection-sort" => GenerateSelectionSortSteps(input),
            "insertion-sort" => GenerateInsertionSortSteps(input),
            "merge-sort" => GenerateMergeSortSteps(input),
            "quick-sort" => GenerateQuickSortSteps(input),
            _ => GenerateBubbleSortSteps(input)
        };
    }

    private static IReadOnlyList<AlgorithmStep> GenerateArraySteps(int[] input)
    {
        var arr = input.ToArray();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", $"Sabit boyutlu dizi bellekte {arr.Length} bitişik hücreyle ayrıldı.", arr, [], [])
        };
        var idx = Math.Min(2, arr.Length - 1);
        steps.Add(Step(1, "İndeks Erişimi", $"arr[{idx}] = {arr[idx]} değerine doğrudan O(1) sürede ulaşıldı.", arr, [idx], []));
        arr[idx] += 5;
        steps.Add(Step(2, "Yerinde Güncelleme", $"arr[{idx}] hücresi {arr[idx]} olarak güncellendi; diğer elemanlar kaydırılmadı.", arr, [idx], [idx]));
        var allSorted = Enumerable.Range(0, arr.Length).ToArray();
        steps.Add(Step(3, "Özet", "Dizi indeksi bilindiğinde okuma ve yazma sabit O(1) sürelidir.", arr, [], allSorted));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateListSteps(int[] input)
    {
        var current = new List<int>();
        var capacity = 2;
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlat", $"Boş List<int> oluşturuldu (başlangıç kapasitesi: {capacity}).", [], [], [])
        };
        foreach (var value in input)
        {
            if (current.Count == capacity)
            {
                capacity *= 2;
                steps.Add(Step(steps.Count, "Kapasite Artışı",
                    $"Dizi doldu! Kapasite {capacity / 2} → {capacity} olarak iki katına çıkarıldı.",
                    current, Enumerable.Range(0, current.Count).ToArray(), []));
            }
            current.Add(value);
            steps.Add(Step(steps.Count, "Add",
                $"Add({value}) eklendi. Count = {current.Count}, Capacity = {capacity}.",
                current, [current.Count - 1], []));
        }
        steps.Add(Step(steps.Count, "Tamamlandı",
            $"Listede {current.Count} eleman var, toplam kapasite {capacity}.",
            current, [], Enumerable.Range(0, current.Count).ToArray()));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateLinkedListSteps(int[] input)
    {
        var list = new List<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Boş LinkedList oluşturuldu (Head = null).", [], [], [], [])
        };
        foreach (var value in input.Take(5))
        {
            list.Add(value);
            var labels = list.Select((v, i) => i < list.Count - 1 ? $"{v} →" : $"{v} → null").ToArray();
            steps.Add(Step(steps.Count, "AddLast",
                $"Yeni düğüm [{value}] kuyruğa bağlandı.",
                list, [list.Count - 1], [], labels));
        }
        var headValue = input[0] + 1;
        list.Insert(0, headValue);
        var finalLabels = list.Select((v, i) => i < list.Count - 1 ? $"{v} →" : $"{v} → null").ToArray();
        steps.Add(Step(steps.Count, "AddFirst O(1)",
            $"AddFirst({headValue}) ile Head işaretçisi tek adımda güncellendi.",
            list, [0], [0], finalLabels));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateStackSteps(int[] input)
    {
        var stack = new List<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Boş Stack (LIFO: Son giren ilk çıkar) hazır.", [], [], [])
        };
        foreach (var value in input.Take(4))
        {
            stack.Add(value);
            steps.Add(Step(steps.Count, "Push",
                $"Push({value}): yığının en üstüne konuldu.",
                stack, [stack.Count - 1], []));
        }
        for (var i = 0; i < 2 && stack.Count > 0; i++)
        {
            var top = stack[^1];
            steps.Add(Step(steps.Count, "Peek",
                $"En üstteki eleman: {top}. Pop ile ilk bu çıkacak.",
                stack, [stack.Count - 1], []));
            stack.RemoveAt(stack.Count - 1);
            steps.Add(Step(steps.Count, "Pop",
                $"Pop() → {top} çıkarıldı. Kalan {stack.Count} eleman.",
                stack, stack.Count > 0 ? [stack.Count - 1] : [], []));
        }
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateQueueSteps(int[] input)
    {
        var queue = new List<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Boş Queue (FIFO: İlk giren ilk çıkar) hazır.", [], [], [])
        };
        foreach (var value in input.Take(4))
        {
            queue.Add(value);
            steps.Add(Step(steps.Count, "Enqueue",
                $"Enqueue({value}): kuyruğun arkasına eklendi.",
                queue, [queue.Count - 1], []));
        }
        for (var i = 0; i < 2 && queue.Count > 0; i++)
        {
            var front = queue[0];
            steps.Add(Step(steps.Count, "Dequeue",
                $"Dequeue() → kuyruğun önündeki {front} çıkarıldı.",
                queue, [0], []));
            queue.RemoveAt(0);
            steps.Add(Step(steps.Count, "Kuyruk Güncellendi",
                queue.Count > 0 ? $"Yeni ön eleman: {queue[0]}." : "Kuyruk boş.",
                queue, queue.Count > 0 ? [0] : [], []));
        }
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateHashTableSteps(int[] input)
    {
        const int bucketCount = 5;
        var buckets = Enumerable.Range(0, bucketCount).Select(_ => new List<int>()).ToArray();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", $"{bucketCount} kovalı Hash Table oluşturuldu (hash = değer % {bucketCount}).",
                new int[bucketCount], [], [],
                Enumerable.Range(0, bucketCount).Select(i => $"Kova {i}: boş").ToArray())
        };

        foreach (var value in input.Take(5))
        {
            var idx = Math.Abs(value) % bucketCount;
            var collision = buckets[idx].Count > 0;
            buckets[idx].Add(value);
            var counts = buckets.Select(b => b.Count).ToArray();
            var labels = buckets.Select((b, i) =>
                b.Count == 0 ? $"Kova {i}: —" : $"Kova {i}: [{string.Join(", ", b)}]").ToArray();
            steps.Add(Step(steps.Count, collision ? "Çakışma (Chaining)" : "Yerleştir",
                collision
                    ? $"{value} % {bucketCount} = {idx}. Kova {idx} dolu olduğu için zincire eklendi."
                    : $"{value} % {bucketCount} = {idx}. Kova {idx} içine O(1) sürede yerleştirildi.",
                counts, [idx], [], labels));
        }
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateBstSteps(int[] input)
    {
        var treeValues = new List<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Boş İkili Arama Ağacı (BST). Küçükler sola, büyükler sağa eklenir.", [], [], [])
        };
        BstNode? root = null;
        foreach (var value in input.Take(6))
        {
            var path = new List<string>();
            root = InsertBst(root, value, path);
            treeValues.Add(value);
            var labels = InOrder(root).ToArray();
            steps.Add(Step(steps.Count, "BST Ekle",
                $"{value} ekleniyor: {string.Join(" → ", path)}. Sıralı (In-Order) dizilim: [{string.Join(", ", labels)}]",
                labels, [Array.IndexOf(labels, value)], Enumerable.Range(0, labels.Length).ToArray()));
        }
        return steps;
    }

    private sealed class BstNode(int value)
    {
        public int Value { get; } = value;
        public BstNode? Left { get; set; }
        public BstNode? Right { get; set; }
    }

    private static BstNode InsertBst(BstNode? node, int value, List<string> path)
    {
        if (node is null)
        {
            path.Add($"[{value}] yerleşti");
            return new BstNode(value);
        }
        if (value < node.Value)
        {
            path.Add($"{value} < {node.Value} (sola)");
            node.Left = InsertBst(node.Left, value, path);
        }
        else if (value > node.Value)
        {
            path.Add($"{value} > {node.Value} (sağa)");
            node.Right = InsertBst(node.Right, value, path);
        }
        else
        {
            path.Add($"{value} zaten var");
        }
        return node;
    }

    private static List<int> InOrder(BstNode? node)
    {
        var result = new List<int>();
        if (node is null) return result;
        result.AddRange(InOrder(node.Left));
        result.Add(node.Value);
        result.AddRange(InOrder(node.Right));
        return result;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateLinearSearchSteps(int[] input, int target)
    {
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", $"Hedef {target} değeri baştan sona aranacak.", input, [], [])
        };
        for (var i = 0; i < input.Length; i++)
        {
            if (input[i] == target)
            {
                steps.Add(Step(steps.Count, "Bulundu",
                    $"İndeks {i}: {input[i]} == {target}. Hedef {i + 1}. karşılaştırmada bulundu!",
                    input, [i], [i], foundIndex: i));
                return steps;
            }
            steps.Add(Step(steps.Count, "Kontrol",
                $"İndeks {i}: {input[i]} ≠ {target}. Bir sonraki elemana geçiliyor.",
                input, [i], []));
        }
        steps.Add(Step(steps.Count, "Bulunamadı",
            $"Tüm elemanlar kontrol edildi; {target} dizide yok (dönüş: -1).",
            input, [], []));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateBinarySearchSteps(int[] input, int target)
    {
        var sorted = input.OrderBy(x => x).ToArray();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Sıralı Dizi", $"Binary Search için dizi sıralandı. Hedef: {target}.", sorted, [], [])
        };
        int left = 0, right = sorted.Length - 1;
        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            if (sorted[mid] == target)
            {
                steps.Add(Step(steps.Count, "Bulundu",
                    $"Orta indeks {mid} ({sorted[mid]}) == {target}. Hedef bulundu!",
                    sorted, [mid], [mid], foundIndex: mid, pointerNote: $"left={left}, mid={mid}, right={right}"));
                return steps;
            }
            if (sorted[mid] < target)
            {
                steps.Add(Step(steps.Count, "Sağa Daralt",
                    $"mid={mid} ({sorted[mid]}) < {target}. Sol yarı elendi, left = {mid + 1}.",
                    sorted, [left, mid, right], [], pointerNote: $"left={left}, mid={mid}, right={right}"));
                left = mid + 1;
            }
            else
            {
                steps.Add(Step(steps.Count, "Sola Daralt",
                    $"mid={mid} ({sorted[mid]}) > {target}. Sağ yarı elendi, right = {mid - 1}.",
                    sorted, [left, mid, right], [], pointerNote: $"left={left}, mid={mid}, right={right}"));
                right = mid - 1;
            }
        }
        steps.Add(Step(steps.Count, "Bulunamadı",
            $"left > right ({left} > {right}); {target} dizide yok (dönüş: -1).",
            sorted, [], []));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateBubbleSortSteps(int[] input)
    {
        var arr = input.ToArray();
        var sorted = new HashSet<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Komşu elemanlar karşılaştırılarak en büyük eleman sona taşınacak.", arr, [], sorted)
        };
        for (var i = 0; i < arr.Length - 1; i++)
        {
            for (var j = 0; j < arr.Length - 1 - i; j++)
            {
                steps.Add(Step(steps.Count, "Karşılaştır",
                    $"arr[{j}]={arr[j]} ve arr[{j + 1}]={arr[j + 1]} karşılaştırılıyor.",
                    arr, [j, j + 1], sorted));
                if (arr[j] > arr[j + 1])
                {
                    (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
                    steps.Add(Step(steps.Count, "Takas",
                        $"{arr[j + 1]} > {arr[j]} olduğu için yer değiştirdiler.",
                        arr, [j, j + 1], sorted));
                }
            }
            sorted.Add(arr.Length - 1 - i);
            steps.Add(Step(steps.Count, "Tur Tamamlandı",
                $"{arr[arr.Length - 1 - i]} değeri kesin konumuna yerleşti.",
                arr, [], sorted));
        }
        sorted.Add(0);
        steps.Add(Step(steps.Count, "Sıralandı", "Tüm dizi küçükten büyüğe sıralandı.", arr, [], sorted));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateSelectionSortSteps(int[] input)
    {
        var arr = input.ToArray();
        var sorted = new HashSet<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Her turda sırasız kısımdaki en küçük eleman seçilip başa alınacak.", arr, [], sorted)
        };
        for (var i = 0; i < arr.Length - 1; i++)
        {
            var minIdx = i;
            for (var j = i + 1; j < arr.Length; j++)
            {
                steps.Add(Step(steps.Count, "Minimum Ara",
                    $"arr[{j}]={arr[j]} ile mevcut minimum arr[{minIdx}]={arr[minIdx]} kıyaslanıyor.",
                    arr, [minIdx, j], sorted));
                if (arr[j] < arr[minIdx]) minIdx = j;
            }
            if (minIdx != i)
            {
                (arr[i], arr[minIdx]) = (arr[minIdx], arr[i]);
                steps.Add(Step(steps.Count, "Takas",
                    $"En küçük eleman {arr[i]} başa (indeks {i}) taşındı.",
                    arr, [i, minIdx], sorted));
            }
            sorted.Add(i);
        }
        sorted.Add(arr.Length - 1);
        steps.Add(Step(steps.Count, "Sıralandı", "Selection Sort tamamlandı.", arr, [], sorted));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateInsertionSortSteps(int[] input)
    {
        var arr = input.ToArray();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "İlk eleman sıralı kabul edilir; sonraki elemanlar sola yerleştirilir.", arr, [0], [0])
        };
        for (var i = 1; i < arr.Length; i++)
        {
            var key = arr[i];
            var j = i - 1;
            steps.Add(Step(steps.Count, "Anahtar Seç",
                $"Sıradaki eleman key = {key} solundaki sıralı bölüme yerleştirilecek.",
                arr, [i], Enumerable.Range(0, i).ToArray()));
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                steps.Add(Step(steps.Count, "Sağa Kaydır",
                    $"{arr[j]} > {key} olduğu için sağa kaydırıldı.",
                    arr, [j, j + 1], Enumerable.Range(0, i).ToArray()));
                j--;
            }
            arr[j + 1] = key;
            steps.Add(Step(steps.Count, "Yerleştir",
                $"{key} değeri indeks {j + 1} konumuna yerleştirildi.",
                arr, [j + 1], Enumerable.Range(0, i + 1).ToArray()));
        }
        steps.Add(Step(steps.Count, "Sıralandı", "Insertion Sort tamamlandı.",
            arr, [], Enumerable.Range(0, arr.Length).ToArray()));
        return steps;
    }

    private static IReadOnlyList<AlgorithmStep> GenerateMergeSortSteps(int[] input)
    {
        var arr = input.ToArray();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Dizi ikiye bölünüp sıralı alt parçalar birleştirilecek.", arr, [], [])
        };
        MergeSortCore(arr, 0, arr.Length - 1, steps);
        steps.Add(Step(steps.Count, "Sıralandı", "Merge Sort tamamlandı.",
            arr, [], Enumerable.Range(0, arr.Length).ToArray()));
        return steps;
    }

    private static void MergeSortCore(int[] arr, int left, int right, List<AlgorithmStep> steps)
    {
        if (left >= right) return;
        var mid = left + (right - left) / 2;
        steps.Add(Step(steps.Count, "Böl",
            $"[{left}..{right}] aralığı [{left}..{mid}] ve [{mid + 1}..{right}] olarak bölündü.",
            arr, Enumerable.Range(left, right - left + 1).ToArray(), []));
        MergeSortCore(arr, left, mid, steps);
        MergeSortCore(arr, mid + 1, right, steps);

        var temp = new int[right - left + 1];
        int i = left, j = mid + 1, k = 0;
        while (i <= mid && j <= right)
        {
            temp[k++] = arr[i] <= arr[j] ? arr[i++] : arr[j++];
        }
        while (i <= mid) temp[k++] = arr[i++];
        while (j <= right) temp[k++] = arr[j++];
        for (var p = 0; p < temp.Length; p++) arr[left + p] = temp[p];

        steps.Add(Step(steps.Count, "Birleştir",
            $"[{left}..{mid}] ve [{mid + 1}..{right}] sıralı olarak birleştirildi.",
            arr, Enumerable.Range(left, right - left + 1).ToArray(),
            left == 0 && right == arr.Length - 1 ? Enumerable.Range(0, arr.Length).ToArray() : []));
    }

    private static IReadOnlyList<AlgorithmStep> GenerateQuickSortSteps(int[] input)
    {
        var arr = input.ToArray();
        var sorted = new HashSet<int>();
        var steps = new List<AlgorithmStep>
        {
            Step(0, "Başlangıç", "Pivot seçilerek küçükler sola, büyükler sağa ayrılacak.", arr, [], sorted)
        };
        QuickSortCore(arr, 0, arr.Length - 1, sorted, steps);
        for (var i = 0; i < arr.Length; i++) sorted.Add(i);
        steps.Add(Step(steps.Count, "Sıralandı", "Quick Sort tamamlandı.", arr, [], sorted));
        return steps;
    }

    private static void QuickSortCore(
        int[] arr, int low, int high, HashSet<int> sorted, List<AlgorithmStep> steps)
    {
        if (low > high) return;
        if (low == high)
        {
            sorted.Add(low);
            return;
        }
        var pivot = arr[high];
        steps.Add(Step(steps.Count, "Pivot Seç",
            $"[{low}..{high}] aralığında pivot = {pivot} seçildi.",
            arr, [high], sorted));
        var i = low - 1;
        for (var j = low; j < high; j++)
        {
            if (arr[j] <= pivot)
            {
                i++;
                if (i != j)
                {
                    (arr[i], arr[j]) = (arr[j], arr[i]);
                    steps.Add(Step(steps.Count, "Bölümle",
                        $"{arr[i]} ≤ pivot ({pivot}) olduğu için sol bölüme alındı.",
                        arr, [i, j, high], sorted));
                }
            }
        }
        (arr[i + 1], arr[high]) = (arr[high], arr[i + 1]);
        var pivotIdx = i + 1;
        sorted.Add(pivotIdx);
        steps.Add(Step(steps.Count, "Pivot Yerleşti",
            $"Pivot {pivot}, kesin konumu olan indeks {pivotIdx}'e yerleşti.",
            arr, [pivotIdx], sorted));

        QuickSortCore(arr, low, pivotIdx - 1, sorted, steps);
        QuickSortCore(arr, pivotIdx + 1, high, sorted, steps);
    }

    private static AlgorithmStep Step(
        int index,
        string action,
        string description,
        IReadOnlyList<int> values,
        IReadOnlyList<int> highlighted,
        IEnumerable<int> sorted,
        IReadOnlyList<string>? nodeLabels = null,
        int? foundIndex = null,
        string? pointerNote = null) =>
        new(index, action, description, values.ToArray(), highlighted.ToArray(),
            sorted.Distinct().OrderBy(x => x).ToArray(), nodeLabels, foundIndex, pointerNote);
}
