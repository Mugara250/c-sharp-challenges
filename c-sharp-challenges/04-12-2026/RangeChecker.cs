namespace c_sharp_challenges._04_12_2026;

public static class RangeChecker
{
    public static bool IsWithinRange<T>(
        T value,
        T minimum,
        T maximum)
        where T : IComparable<T>
    {
        if (minimum.CompareTo(maximum) > 0)
        {
            throw new ArgumentException();
        }

        if (value.CompareTo(minimum) == 0 || value.CompareTo(maximum) == 0) return true;
        
        return value.CompareTo(minimum) > 0 &&
               value.CompareTo(maximum) < 0;
    }
}

/*1. The method must support types implementing `IComparable<T>`.
2. A value equal to the minimum or maximum must be considered inside the range.
3. A value smaller than the minimum or greater than the maximum must return `false`.
4. If the minimum is greater than the maximum, throw `ArgumentException`.
5. Do not use sorting or convert values to strings or numbers to perform comparisons.*/