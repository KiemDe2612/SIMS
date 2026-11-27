using System.Text.RegularExpressions;

namespace SIMS.Tests.Support;

/// <summary>Reads the anti-forgery token and cookie from a page, so a test can post a form like a browser would.</summary>
public static class AntiForgeryHelper
{
    public static async Task<(string Token, string CookieHeader)> GetTokenAsync(HttpClient client, string pageUrl)
    {
        var response = await client.GetAsync(pageUrl);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();

        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        if (!match.Success)
        {
            throw new InvalidOperationException($"No anti-forgery token found on {pageUrl}.");
        }

        var cookies = response.Headers.TryGetValues("Set-Cookie", out var values)
            ? string.Join("; ", values.Select(v => v.Split(';')[0]))
            : string.Empty;
        return (match.Groups[1].Value, cookies);
    }

    public static HttpRequestMessage BuildPost(string url, IDictionary<string, string> form, string? token, string cookieHeader)
    {
        var fields = new Dictionary<string, string>(form);
        if (token != null)
        {
            fields["__RequestVerificationToken"] = token;
        }

        var request = new HttpRequestMessage(HttpMethod.Post, url) { Content = new FormUrlEncodedContent(fields) };
        if (cookieHeader.Length > 0)
        {
            request.Headers.Add("Cookie", cookieHeader);
        }
        return request;
    }
}
