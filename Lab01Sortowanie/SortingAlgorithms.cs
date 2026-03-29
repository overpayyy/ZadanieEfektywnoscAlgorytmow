using BenchmarkDotNet.Attributes;

[MemoryDiagnoser]
public class SortingAlgorithms
{
    private const int MinValue = 1;
    private const int MaxValue = 1_000_000;

    private int[] _source = Array.Empty<int>();

    [ParamsSource(nameof(Cases))]
    public ExperimentCase CurrentCase { get; set; } = null!;

    public IEnumerable<ExperimentCase> Cases => ExperimentCase.All;

    [GlobalSetup]
    public void Setup()
    {
        _source = CurrentCase.Order switch
        {
            DataOrder.Random => Generators.GenerateRandom(CurrentCase.Size, MinValue, MaxValue),
            DataOrder.Sorted => Generators.GenerateSorted(CurrentCase.Size, MinValue, MaxValue),
            DataOrder.Reversed => Generators.GenerateReversed(CurrentCase.Size, MinValue, MaxValue),
            DataOrder.AlmostSorted => Generators.GenerateAlmostSorted(CurrentCase.Size, MinValue, MaxValue),
            DataOrder.FewUnique => Generators.GenerateFewUnique(CurrentCase.Size, MinValue, MaxValue, uniqueCount: 10),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    [Benchmark(Baseline = true)]
    public int[] InsertionSort()
    {
        int[] copy = (int[])_source.Clone();
        InsertionSortImpl(copy);
        return copy;
    }

    [Benchmark]
    public int[] MergeSort()
    {
        int[] copy = (int[])_source.Clone();
        MergeSortImpl(copy);
        return copy;
    }

    [Benchmark]
    public int[] QuickSortClassical()
    {
        int[] copy = (int[])_source.Clone();
        QuickSortClassicalImpl(copy);
        return copy;
    }

    [Benchmark]
    public int[] QuickSort()
    {
        int[] copy = (int[])_source.Clone();
        Array.Sort(copy);
        return copy;
    }

    private static void InsertionSortImpl(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j = i - 1;

            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }

            a[j + 1] = key;
        }
    }

    private static void MergeSortImpl(int[] a)
    {
        if (a.Length < 2)
        {
            return;
        }

        int[] temp = new int[a.Length];
        MergeSortRec(a, temp, 0, a.Length - 1);
    }

    private static void MergeSortRec(int[] a, int[] temp, int left, int right)
    {
        if (left >= right)
        {
            return;
        }

        int mid = left + (right - left) / 2;
        MergeSortRec(a, temp, left, mid);
        MergeSortRec(a, temp, mid + 1, right);
        Merge(a, temp, left, mid, right);
    }

    private static void Merge(int[] a, int[] temp, int left, int mid, int right)
    {
        int i = left;
        int j = mid + 1;
        int k = left;

        while (i <= mid && j <= right)
        {
            if (a[i] <= a[j])
            {
                temp[k++] = a[i++];
            }
            else
            {
                temp[k++] = a[j++];
            }
        }

        while (i <= mid)
        {
            temp[k++] = a[i++];
        }

        while (j <= right)
        {
            temp[k++] = a[j++];
        }

        for (int idx = left; idx <= right; idx++)
        {
            a[idx] = temp[idx];
        }
    }

    private static void QuickSortClassicalImpl(int[] a)
    {
        QuickSortRec(a, 0, a.Length - 1);
    }

    private static void QuickSortRec(int[] a, int low, int high)
    {
        if (low >= high)
        {
            return;
        }

        int pivotIndex = Partition(a, low, high);
        QuickSortRec(a, low, pivotIndex - 1);
        QuickSortRec(a, pivotIndex + 1, high);
    }

    private static int Partition(int[] a, int low, int high)
    {
        int pivot = a[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            if (a[j] <= pivot)
            {
                i++;
                (a[i], a[j]) = (a[j], a[i]);
            }
        }

        (a[i + 1], a[high]) = (a[high], a[i + 1]);
        return i + 1;
    }
}

public enum DataOrder
{
    Random,
    Sorted,
    Reversed,
    AlmostSorted,
    FewUnique
}

public sealed class ExperimentCase
{
    public int Size { get; }
    public DataOrder Order { get; }

    public ExperimentCase(int size, DataOrder order)
    {
        Size = size;
        Order = order;
    }

    public static IReadOnlyList<ExperimentCase> All { get; } =
    [
        new(10, DataOrder.Random),
        new(10, DataOrder.Sorted),
        new(10, DataOrder.Reversed),
        new(10, DataOrder.AlmostSorted),
        new(10, DataOrder.FewUnique),
        new(1_000, DataOrder.Random),
        new(1_000, DataOrder.Sorted),
        new(1_000, DataOrder.Reversed),
        new(1_000, DataOrder.AlmostSorted),
        new(1_000, DataOrder.FewUnique),
        new(20_000, DataOrder.Random),
        new(20_000, DataOrder.Sorted),
        new(20_000, DataOrder.Reversed),
        new(20_000, DataOrder.AlmostSorted),
        new(20_000, DataOrder.FewUnique)
    ];

    public override string ToString() => $"{Size}_{Order}";
}
