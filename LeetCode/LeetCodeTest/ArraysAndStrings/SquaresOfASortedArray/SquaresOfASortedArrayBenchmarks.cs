using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace LeetCodeTest.ArraysAndStrings.SquaresOfASortedArray
{
    /// <summary>
    /// Benchmarks for the SquaresOfASortedArray class.
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class SquaresOfASortedArrayBenchmarks
    {
        private static readonly int[] Input = { -4,-1,0,3,10 };
        private static readonly SquaresOfASortedArray SquaresOfASortedArray = new();

        /// <summary>
        /// Benchmarks the SquaresOfASortedArrayFn method.
        /// </summary>
        [Benchmark]
        public void SquaresOfASortedArrayFn()
        {
            SquaresOfASortedArray.SquaresOfASortedArrayFn(Input);
        }

        // [Benchmark]
        // public void SquaresOfASortedArrayNewFn()
        // {
        //     SquaresOfASortedArray.SquaresOfASortedArrayNewFn(Input);
        // }
    }
}
