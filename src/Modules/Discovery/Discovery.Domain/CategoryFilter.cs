namespace Platform.Discovery.Domain;

public static class CategoryFilter
{
    public static bool TryParse(string? text, out Guid? categoryId)
    {
        categoryId = null;
        if (string.IsNullOrEmpty(text))
        {
            return true;
        }

        if (!Guid.TryParse(text, out var parsed))
        {
            return false;
        }

        categoryId = parsed;
        return true;
    }
}
