namespace c_sharp_challenges._16_12_2026;

using System.Collections.Generic;

public class UniqueNumbers
{
    public List<int> GetUniqueNumbers(List<int> numbers)
    {
        if (numbers.Count == 0) return new List<int>();
        return new List<int>(new HashSet<int>(numbers));
    }
}

/*1. Return a new list containing only unique numbers.
2. Preserve the original order of first appearances.
3. Do not modify the input list.
4. If the input is empty, return an empty list.*/