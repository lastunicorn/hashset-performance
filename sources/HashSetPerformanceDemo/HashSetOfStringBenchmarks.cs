using System.ComponentModel;
using BenchmarkDotNet.Attributes;

namespace HashSetPerformanceDemo;

public class HashSetOfStringBenchmarks
{
    private string[] array;
    private HashSet<string> hashSet;
    private bool valueFound;
    private string itemToFind;

    [Params(5, 10, 50, 100, 500, 1000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void GlobalSetup()
    {
        array = Enumerable.Range(0, Count)
            .Select(x => "Value_" + x.ToString())
            .ToArray();
        array.Shuffle();

        hashSet = new HashSet<string>(array);

        itemToFind = array[array.Length - 1];
    }

    [IterationSetup]
    public void IterationSetup()
    {
        valueFound = false;
    }

    [Benchmark]
    [Description("Search array for last item using for")]
    public void SearchStringArrayForLastItemUsingFor()
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == itemToFind)
            {
                valueFound = true;
                break;
            }
        }
    }

    [Benchmark]
    [Description("Search array for last item using Contains method")]
    public void SearchStringArrayForLastItemUsingContains()
    {
        valueFound = array.Contains(itemToFind);
    }

    [Benchmark]
    [Description("Search array for last item using Linq")]
    public void SearchStringArrayForLastItemUsingLinq()
    {
        valueFound = array.Any(x => x == itemToFind);
    }

    [Benchmark]
    [Description("Search array for last item using a HashSet created specifically for this purpose")]
    public void SearchStringArrayForLastItemUsingNewHashSet()
    {
        HashSet<string> hashSet = new(array);
        valueFound = hashSet.Contains(itemToFind);
    }

    [Benchmark]
    [Description("Search HashSet for last item from the initial array")]
    public void SearchStringHashSetForLastItemFromOriginalArray()
    {
        valueFound = hashSet.Contains(itemToFind);
    }
}
