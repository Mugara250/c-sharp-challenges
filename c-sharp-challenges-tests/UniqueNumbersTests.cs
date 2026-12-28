using c_sharp_challenges._16_12_2026;

namespace c_sharp_challenges_tests;

using System.Collections.Generic;
using Xunit;

public class UniqueNumbersTests
{
    private readonly UniqueNumbers _uniqueNumbers = new();

    [Fact]
    public void RemovesDuplicateNumbers()
    {
        var input = new List<int> { 1, 2, 2, 3, 1 };

        var result = _uniqueNumbers.GetUniqueNumbers(input);

        Assert.Equal(new List<int> { 1, 2, 3 }, result);
    }

    [Fact]
    public void PreservesFirstAppearanceOrder()
    {
        var input = new List<int> { 5, 3, 5, 2, 3, 1 };

        var result = _uniqueNumbers.GetUniqueNumbers(input);

        Assert.Equal(new List<int> { 5, 3, 2, 1 }, result);
    }

    [Fact]
    public void ReturnsEmptyListForEmptyInput()
    {
        var input = new List<int>();

        var result = _uniqueNumbers.GetUniqueNumbers(input);

        Assert.Empty(result);
    }

    [Fact]
    public void DoesNotModifyOriginalInput()
    {
        var input = new List<int> { 4, 4, 2, 2 };
        var original = new List<int>(input);

        _uniqueNumbers.GetUniqueNumbers(input);

        Assert.Equal(original, input);
    }
}