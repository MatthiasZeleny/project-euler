using Numbers.BasicMath;
using Numbers.Combinations;
using Numbers.SpecialNumbers;

namespace Problems._003X;

public class Problem0038 : IEulerProblem<long>
{
    public long Example() =>
        GetLargestPossiblePandigitalConcatenatedProductCreatedBy(new List<IEnumerable<int>> { Enumerable.Range(1, 3) },
            new List<long> { 192L });

    public long Solution() => 
        GetLargestPossiblePandigitalConcatenatedProductCreatedBy(
            [.. Enumerable.Range(2, 9 - 1).Select(n => Enumerable.Range(1, n))],
            NumberList.NaturalNumbers());

    private static long GetLargestPossiblePandigitalConcatenatedProductCreatedBy(IEnumerable<IEnumerable<int>> sequences,
        IEnumerable<long> factors) =>
        sequences.SelectMany(sequence => factors.Select(factor => sequence.Select(number => number * factor))
            .Select(ConcatenatedProduct.Concatenate)
            .TakeWhile(result => result <= PandigitalExtensions.LargestPandigitalNumber)
            .Where(result => result.IsPandigital())).Max();
}