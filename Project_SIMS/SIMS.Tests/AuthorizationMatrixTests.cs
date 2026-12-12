using System.Net;
using FluentAssertions;
using SIMS.Domain.Constants;
using SIMS.Tests.Support;

namespace SIMS.Tests;

/// <summary>
/// One row per real GET action: which roles may open it. Everyone else must be redirected
/// (anonymous users to the login page, signed-in users to the access-denied page).
/// </summary>
[Trait("Category", "Security")]
public class AuthorizationMatrixTests : IClassFixture<SimsWebApplicationFactory>
{
    private const string Anonymous = "Anonymous";

    private static readonly string[] Everyone = { Anonymous, AppRoles.Student, AppRoles.Faculty, AppRoles.Administrator };
    private static readonly string[] AdminOnly = { AppRoles.Administrator };
    private static readonly string[] StaffOnly = { AppRoles.Faculty, AppRoles.Administrator };
    private static readonly string[] StudentOnly = { AppRoles.Student };

    private static readonly (string Url, string[] Allowed)[] Endpoints =
    {
        ("/", Everyone),
        ("/Students", AdminOnly),
        ("/Students/Create", AdminOnly),
        ("/Courses", AdminOnly),
        ("/Courses/Create", AdminOnly),
        ("/Faculty", StaffOnly),
        ("/StudentPortal/Profile", StudentOnly),
        ("/StudentPortal/Registration", StudentOnly),
        ("/StudentPortal/MyGrades", StudentOnly),
        ("/Students/Import", AdminOnly),
        ("/Students/Export", AdminOnly),
        ("/Courses/Export", AdminOnly),
        ("/Reports", StaffOnly),
        ("/Reports/Semester", AdminOnly),
    };

    public static IEnumerable<object[]> Matrix() =>
        from endpoint in Endpoints
        from role in Everyone
        select new object[] { endpoint.Url, role, endpoint.Allowed.Contains(role) };

    private readonly SimsWebApplicationFactory _factory;

    public AuthorizationMatrixTests(SimsWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public async Task Get_ByRole_FollowsAuthorizationMatrix(string url, string role, bool shouldBeAllowed)
    {
        using var client = await CreateClientForAsync(role);

        var response = await client.GetAsync(url);

        if (shouldBeAllowed)
        {
            response.StatusCode.Should().Be(HttpStatusCode.OK, $"{role} may open {url}");
            return;
        }

        response.StatusCode.Should().Be(HttpStatusCode.Redirect, $"{role} must not open {url}");
        var expectedTarget = role == Anonymous ? "/Account/Login" : "AccessDenied";
        response.Headers.Location!.ToString().Should().Contain(expectedTarget);
    }

    private async Task<HttpClient> CreateClientForAsync(string role)
    {
        if (role == Anonymous)
        {
            return _factory.CreateAnonymousClient();
        }

        // Sign in as a real seeded account: some pages look the signed-in user up in the database.
        var email = role switch
        {
            AppRoles.Administrator => SeedLookup.AdminEmail,
            AppRoles.Faculty => SeedLookup.FacultyEmail,
            _ => SeedLookup.StudentEmail
        };
        return _factory.CreateClientAs(role, await SeedLookup.GetUserIdAsync(_factory, email));
    }
}
