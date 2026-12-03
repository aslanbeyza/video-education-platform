using System.Globalization;

namespace Platform.Discovery.Domain;

public readonly record struct PageWindow(int Page, int PageSize)
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    public static bool TryCreate(string? pageText, string? pageSizeText, out PageWindow window)
    {
        window = default;
        var page = DefaultPage;
        var pageSize = DefaultPageSize;

        if (!string.IsNullOrEmpty(pageText)
            && (!int.TryParse(pageText, NumberStyles.None, CultureInfo.InvariantCulture, out page) || page < 1))
        {
            return false;
        }

        if (!string.IsNullOrEmpty(pageSizeText)
            && (!int.TryParse(pageSizeText, NumberStyles.None, CultureInfo.InvariantCulture, out pageSize) || pageSize < 1))
        {
            return false;
        }

        if (pageSize > MaxPageSize)
        {
            pageSize = MaxPageSize;
        }

        window = new PageWindow(page, pageSize);
        return true;
    }
}
