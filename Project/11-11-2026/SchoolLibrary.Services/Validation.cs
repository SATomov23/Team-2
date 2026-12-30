namespace SchoolLibrary.Services;

internal static class Validation
{
    public static string? RequiredError(string? value, string field, int maxLength)
    {
        int length = value?.Trim().Length ?? 0;
        return length == 0 || length > maxLength
            ? $"{field} трябва да съдържа между 1 и {maxLength} знака."
            : null;
    }
}
