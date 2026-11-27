using Microsoft.AspNetCore.Mvc.Testing;

namespace SIMS.Tests.Support;

public static class WebApplicationFactoryExtensions
{
    /// <summary>
    /// Creates an HTTP client that is signed in as <paramref name="role"/>. Redirects are not followed,
    /// so tests can assert the redirect target (login page, access denied).
    /// </summary>
    public static HttpClient CreateClientAs(this WebApplicationFactory<Program> factory, string role, string userId = "test-user")
    {
        var client = CreateAnonymousClient(factory);
        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, role);
        client.DefaultRequestHeaders.Add(TestAuthHandler.UserHeader, userId);
        return client;
    }

    /// <summary>Creates a client with no credentials; redirects are not followed.</summary>
    public static HttpClient CreateAnonymousClient(this WebApplicationFactory<Program> factory)
        => factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
}
