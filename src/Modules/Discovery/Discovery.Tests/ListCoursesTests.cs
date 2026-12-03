using System.Net;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Platform.Discovery.Infrastructure;

namespace Platform.Discovery.Tests;

[Collection("discovery")]
public sealed class ListCoursesTests
{
    private readonly DiscoveryApiFactory _factory;

    public ListCoursesTests(DiscoveryApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC1_List_WhenNoParameters_ReturnsFirstPageOfTwenty()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1));

        var body = await GetOk("");

        Assert.Equal(1, body.GetProperty("page").GetInt32());
        Assert.Equal(20, body.GetProperty("pageSize").GetInt32());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC2_List_WhenNoParameters_ReturnsPublishedTotalCount()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1), Listed("b", "Yazılım", 2), Listed("c", "Yazılım", 3));

        var body = await GetOk("");

        Assert.Equal(3, body.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC3_List_WhenPageAndPageSizeWithinBounds_ReturnsThatSlice()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1), Listed("b", "Yazılım", 2), Listed("c", "Yazılım", 3));

        var body = await GetOk("?page=2&pageSize=2");

        Assert.Equal(2, body.GetProperty("page").GetInt32());
        Assert.Equal(2, body.GetProperty("pageSize").GetInt32());
        Assert.Equal(1, body.GetProperty("items").GetArrayLength());
        Assert.Equal("a", body.GetProperty("items")[0].GetProperty("courseName").GetString());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC4_List_WhenPageSizeAboveOneHundred_LocksToOneHundred()
    {
        await ResetAsync();
        var rows = Enumerable.Range(1, 101).Select(index => Listed($"kurs-{index:000}", "Yazılım", index)).ToArray();
        await SeedAsync(rows);

        var body = await GetOk("?pageSize=101");

        Assert.Equal(100, body.GetProperty("pageSize").GetInt32());
        Assert.True(body.GetProperty("items").GetArrayLength() <= 100);
        Assert.Equal(100, body.GetProperty("items").GetArrayLength());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC5_List_WhenNoPublishedCourse_ReturnsTotalCountZero()
    {
        await ResetAsync();

        var response = await Client().GetAsync("/api/discovery/courses");
        var body = await ReadAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(0, body.GetProperty("items").GetArrayLength());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC6_List_WhenCategoryIdGiven_ReturnsOnlyThatCategory()
    {
        await ResetAsync();
        var software = Guid.NewGuid();
        var design = Guid.NewGuid();
        await SeedAsync(
            Listed("csharp", "Yazılım", 2, software),
            Listed("figma", "Tasarım", 1, design));

        var body = await GetOk($"?categoryId={software}");

        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
        Assert.Equal("csharp", body.GetProperty("items")[0].GetProperty("courseName").GetString());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC7_List_WhenCategoryHasTwentyFive_SecondPageReturnsFive()
    {
        await ResetAsync();
        var software = Guid.NewGuid();
        var rows = Enumerable.Range(1, 25)
            .Select(index => Listed($"yazilim-{index:00}", "Yazılım", index, software))
            .Append(Listed("figma", "Tasarım", 100, Guid.NewGuid()))
            .ToArray();
        await SeedAsync(rows);

        var body = await GetOk($"?categoryId={software}&page=2&pageSize=20");

        Assert.Equal(5, body.GetProperty("items").GetArrayLength());
        Assert.Equal(25, body.GetProperty("totalCount").GetInt32());
        Assert.All(body.GetProperty("items").EnumerateArray(), item =>
            Assert.Equal("Yazılım", item.GetProperty("categoryName").GetString()));
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC8_List_WhenPageBelowOne_Rejects()
    {
        await ResetAsync();
        await AssertRejected("?page=0");
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC9_List_WhenPageNotNumeric_Rejects()
    {
        await ResetAsync();
        await AssertRejected("?page=abc");
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC10_List_WhenPageSizeBelowOne_Rejects()
    {
        await ResetAsync();
        await AssertRejected("?pageSize=0");
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC11_List_WhenPageSizeNotNumeric_Rejects()
    {
        await ResetAsync();
        await AssertRejected("?pageSize=abc");
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC12_List_WhenCourseUnpublished_ExcludesItFromOpenList()
    {
        await ResetAsync();
        await SeedAsync(Listed("gorunen", "Yazılım", 1), Unlisted("gizli", "Yazılım", 2));

        var body = await GetOk("");

        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
        Assert.Equal("gorunen", body.GetProperty("items")[0].GetProperty("courseName").GetString());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC13_List_WhenCourseUnpublished_ExcludesItFromCategoryList()
    {
        await ResetAsync();
        var software = Guid.NewGuid();
        await SeedAsync(
            Listed("gorunen", "Yazılım", 1, software),
            Unlisted("gizli", "Yazılım", 2, software));

        var body = await GetOk($"?categoryId={software}");

        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
        Assert.Equal("gorunen", body.GetProperty("items")[0].GetProperty("courseName").GetString());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC14_List_WhenPagePastEnd_ReturnsEmptyRowsAndKeepsTotalCount()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1));

        var response = await Client().GetAsync("/api/discovery/courses?page=2&pageSize=20");
        var body = await ReadAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, body.GetProperty("items").GetArrayLength());
        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC15_List_WhenNoAccount_ReturnsList()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1));

        var request = new HttpRequestMessage(HttpMethod.Get, "/api/discovery/courses");
        var response = await Client().SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(request.Headers.Contains("Authorization"));
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC16_List_WhenOnePublishedLater_PlacesItFirst()
    {
        await ResetAsync();
        await SeedAsync(Listed("eski", "Yazılım", 1), Listed("yeni", "Yazılım", 2));

        var body = await GetOk("");

        Assert.Equal("yeni", body.GetProperty("items")[0].GetProperty("courseName").GetString());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC17_List_WhenRowReturned_IncludesCourseNameAndCategoryName()
    {
        await ResetAsync();
        await SeedAsync(Listed("csharp", "Yazılım", 1));

        var item = (await GetOk("")).GetProperty("items")[0];

        Assert.Equal("csharp", item.GetProperty("courseName").GetString());
        Assert.Equal("Yazılım", item.GetProperty("categoryName").GetString());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC18_List_WhenRowReturned_OmitsPriceRatingAndInstructor()
    {
        await ResetAsync();
        await SeedAsync(Listed("csharp", "Yazılım", 1));

        var item = (await GetOk("")).GetProperty("items")[0];
        Assert.False(item.TryGetProperty("price", out _));
        Assert.False(item.TryGetProperty("rating", out _));
        Assert.False(item.TryGetProperty("instructor", out _));
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC19_List_WhenCategoryIdUnknown_ReturnsTotalCountZero()
    {
        await ResetAsync();
        await SeedAsync(Listed("csharp", "Yazılım", 1));

        var response = await Client().GetAsync($"/api/discovery/courses?categoryId={Guid.NewGuid()}");
        var body = await ReadAsync(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(0, body.GetProperty("items").GetArrayLength());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC20_List_WhenOnlyPageGiven_UsesPageSizeTwenty()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1));

        var body = await GetOk("?page=1");

        Assert.Equal(20, body.GetProperty("pageSize").GetInt32());
    }

    [Fact]
    [Trait("Spec", "0001")]
    public async Task AC21_List_WhenOnlyPageSizeGiven_UsesPageOne()
    {
        await ResetAsync();
        await SeedAsync(Listed("a", "Yazılım", 1));

        var body = await GetOk("?pageSize=5");

        Assert.Equal(1, body.GetProperty("page").GetInt32());
    }

    [Fact]
    public async Task List_WhenCategoryIdMalformed_Rejects()
    {
        await ResetAsync();
        await AssertRejected("?categoryId=not-a-guid");
    }

    private HttpClient Client() => _factory.CreateClient();

    private async Task<JsonElement> GetOk(string query)
    {
        var response = await Client().GetAsync("/api/discovery/courses" + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await ReadAsync(response);
    }

    private async Task AssertRejected(string query)
    {
        var response = await Client().GetAsync("/api/discovery/courses" + query);
        var body = await ReadAsync(response);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("discovery.invalid_page", body.GetProperty("code").GetString());
        Assert.False(body.TryGetProperty("items", out _));
    }

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return document.RootElement.Clone();
    }

    private async Task ResetAsync()
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DiscoveryDbContext>();
        db.Entries.RemoveRange(db.Entries);
        await db.SaveChangesAsync();
    }

    private async Task SeedAsync(params DiscoveryEntry[] entries)
    {
        await using var scope = _factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DiscoveryDbContext>();
        db.Entries.AddRange(entries);
        await db.SaveChangesAsync();
    }

    private static DiscoveryEntry Listed(string name, string category, int hours, Guid? categoryId = null) =>
        Entry(name, category, hours, true, categoryId);

    private static DiscoveryEntry Unlisted(string name, string category, int hours, Guid? categoryId = null) =>
        Entry(name, category, hours, false, categoryId);

    private static DiscoveryEntry Entry(string name, string category, int hours, bool listed, Guid? categoryId) =>
        new()
        {
            CourseId = Guid.NewGuid(),
            CourseName = name,
            CategoryId = categoryId ?? Guid.NewGuid(),
            CategoryName = category,
            PublishedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddHours(hours),
            IsListed = listed
        };
}
