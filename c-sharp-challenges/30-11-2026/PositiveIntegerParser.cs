namespace c_sharp_challenges._30_11_2026;

public static class PositiveIntegerParser
{
    public static bool TryParsePositive(
        string input,
        out int value)
    {
        var success = int.TryParse(input?.Trim(), out int result);
        if (success && result > 0)
        {
            value = result;
            return true;
        }

        value = 0;
        return false;
    }
}

/*1. Return `true` and assign the parsed integer to `value` when the input represents a positive integer.
2. Return `false` for zero, negative numbers, and values that cannot be parsed as integers.
3. Accept whitespace around an otherwise valid integer, such as `" 25 "`.
4. When parsing fails or the number is not positive, assign `0` to `value`.
5. Handle `null`, empty strings, and whitespace-only strings without throwing an exception.*/