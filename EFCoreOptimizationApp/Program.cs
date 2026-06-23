using BenchmarkDotNet.Running;
using EFCoreOptimizationApp;

class Program
{
    static void Main(string[] args)
    {
        var summary = BenchmarkRunner.Run<DbBenchmarks>();
    }
}