using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace LeetCodeTest.ArraysAndStrings.ReverseStringInPlace
{
    /// <summary>
    /// Benchmarks for the ReverseStringInPlace class.
    /// </summary>
    [MemoryDiagnoser]
    [Orderer(SummaryOrderPolicy.FastestToSlowest)]
    [RankColumn]
    public class ReverseStringInPlaceBenchmarks
    {
        private static readonly char[] Input = { 'h', 'e', 'l', 'l', 'o' };
        private static readonly ReverseStringInPlace reverseStringInPlace = new ReverseStringInPlace();

        /// <summary>
        /// Benchmarks the ReverseStringInPlaceFn method.
        /// </summary>
        [Benchmark]
        public void ReverseStringInPlaceFn()
        {
            reverseStringInPlace.ReverseStringInPlaceFn(Input);
        }

        /// <summary>
        /// Benchmarks the ReverseStringInPlaceNewFn method.
        /// </summary>
        [Benchmark]
        public void ReverseStringInPlaceNewFn()
        {
            reverseStringInPlace.ReverseStringInPlaceNewFn(Input);
        }
    }
}
