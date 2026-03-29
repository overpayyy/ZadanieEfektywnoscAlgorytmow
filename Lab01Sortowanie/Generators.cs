public static class Generators
{
    private static readonly Random Random = new(12345);

    public static int[] GenerateRandom(int size, int minVal, int maxVal)
    {
        int[] a = new int[size];
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = Random.Next(minVal, maxVal + 1);
        }

        return a;
    }

    public static int[] GenerateSorted(int size, int minVal, int maxVal)
    {
        int[] a = GenerateRandom(size, minVal, maxVal);
        Array.Sort(a);
        return a;
    }

    public static int[] GenerateReversed(int size, int minVal, int maxVal)
    {
        int[] a = GenerateSorted(size, minVal, maxVal);
        Array.Reverse(a);
        return a;
    }

    public static int[] GenerateAlmostSorted(int size, int minVal, int maxVal, double disturbedPercent = 0.02)
    {
        int[] a = GenerateSorted(size, minVal, maxVal);
        int swaps = Math.Max(1, (int)(size * disturbedPercent));

        for (int i = 0; i < swaps; i++)
        {
            int left = Random.Next(0, size);
            int right = Random.Next(0, size);
            (a[left], a[right]) = (a[right], a[left]);
        }

        return a;
    }

    public static int[] GenerateFewUnique(int size, int minVal, int maxVal, int uniqueCount = 10)
    {
        if (uniqueCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(uniqueCount), "uniqueCount must be >= 1");
        }

        int span = Math.Max(1, maxVal - minVal + 1);
        int realUnique = Math.Min(uniqueCount, span);

        int[] values = new int[realUnique];
        for (int i = 0; i < realUnique; i++)
        {
            values[i] = minVal + i;
        }

        int[] a = new int[size];
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = values[Random.Next(0, values.Length)];
        }

        return a;
    }
}
