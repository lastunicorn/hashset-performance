using System.Reflection;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;
using HashSetPerformanceDemo;

namespace HashSetPerformance.Runner;

internal class Program
{
    static void Main(string[] args)
    {
        //Summary summary = BenchmarkRunner.Run<HashSetOfIntBenchmarks>();

        Assembly assembly = typeof(HashSetOfIntBenchmarks).Assembly;
        IEnumerable<Summary> summaries = BenchmarkSwitcher.FromAssembly(assembly).Run(args);
    }
}
