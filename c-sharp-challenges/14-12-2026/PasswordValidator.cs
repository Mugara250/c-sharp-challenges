namespace c_sharp_challenges._14_12_2026;

public static class PasswordValidator
{
    public static bool IsValid(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            return false;
        }

        bool hasUppercase = false;
        bool hasDigit = false;

        foreach (char character in password)
        {
            if (char.IsUpper(character))
            {
                hasUppercase = true;
            }

            if (char.IsDigit(character))
            {
                hasDigit = true;
            }
        }

        return password.Length >= 8 &&
               hasUppercase &&
               hasDigit;
    }
}

/*1. It contains at least 8 characters.
2. It contains at least one uppercase letter.
3. It contains at least one digit.
4. It must not be null, empty, or whitespace-only.
5. Lowercase letters and special characters are allowed but are not mandatory.*/