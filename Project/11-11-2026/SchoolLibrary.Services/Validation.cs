namespace SchoolLibrary.Services;

internal static class Validation
{
    public static string Required(string? value, string field, int maxLength)
    {
        string text = value?.Trim() ?? "";
        if (text.Length == 0 || text.Length > maxLength)
            throw new ArgumentException($"{field} трябва да съдържа между 1 и {maxLength} знака.");

        return text;
    }
}
