using Fantasy.Shared.DTOs;
using Fantasy.Shared.Entities;
using Fantasy.Shared.Enums;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Group = Fantasy.Shared.Entities.Group;
using Match = Fantasy.Shared.Entities.Match;

namespace Fantasy.Api.Tests;

/// <summary>Paridad con el backend de controladores: rutas, lecturas y flujos que usa el frontend.</summary>
public partial class SecurityTests
{
    private static IEnumerable<string> ExpectedRoutes()
    {
        yield return "OPTIONS accounts";
        foreach (var route in new[] { "GET accounts", "PUT accounts", "GET accounts/paginated", "GET accounts/totalRecordsPaginated",
            "GET accounts/ConfirmEmail", "POST accounts/Login", "POST accounts/CreateUser", "POST accounts/ResendToken",
            "POST accounts/RecoverPassword", "POST accounts/ResetPassword", "POST accounts/changePassword" })
        {
            yield return route;
        }

        foreach (var name in new[] { "countries", "groups", "matches", "predictions", "teams", "tournaments", "tournamentTeams", "userGroups" })
        {
            yield return $"GET {name}";
            yield return $"GET {name}/{{id}}";
            yield return $"POST {name}";
            yield return $"PUT {name}";
            yield return $"DELETE {name}/{{id}}";
            yield return $"GET {name}/paginated";
            yield return $"GET {name}/totalRecords";
        }

        foreach (var name in new[] { "countries", "groups", "matches", "predictions", "teams", "tournaments", "tournamentTeams", "userGroups" })
        {
            yield return $"GET {name}/totalRecordsPaginated";
        }

        foreach (var name in new[] { "groups", "matches", "predictions", "teams", "tournaments", "userGroups" })
        {
            yield return $"POST {name}/full";
            yield return $"PUT {name}/full";
        }

        foreach (var route in new[] { "POST tournamentTeams/full", "GET tournamentTeams/combo/{tournamentId}", "GET countries/combo",
            "GET teams/combo/{countryId}", "GET tournaments/combo", "GET groups/all", "GET groups/code/{code}",
            "GET groups/CheckPredictionsForAllMatches/{id}", "POST userGroups/join", "GET userGroups/{groupId}/{email}",
            "GET predictions/positions", "GET predictions/totalRecordsForPositionsPaginated",
            "GET predictions/paginatedAllPredictions", "GET predictions/totalRecordsPaginatedAllPredictions",
            "GET predictions/paginatedBalance", "GET predictions/totalRecordsBalance" })
        {
            yield return route;
        }
    }

    [TestMethod]
    public void All_controller_routes_exist()
    {
        var actual = _factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .Where(x => x.RoutePattern.RawText!.StartsWith("/api/"))
            .SelectMany(x => x.Metadata.GetMetadata<HttpMethodMetadata>()!.HttpMethods
                .Select(method => $"{method} {Regex.Replace(x.RoutePattern.RawText![5..], ":int", "").TrimEnd('/')}"))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var expected = ExpectedRoutes().ToHashSet(StringComparer.OrdinalIgnoreCase);

        Assert.AreEqual("", string.Join(", ", expected.Where(x => !actual.Contains(x))), "Rutas que faltan");
        Assert.AreEqual("", string.Join(", ", actual.Where(x => !expected.Contains(x))), "Rutas de más");
    }

    [TestMethod]
    public async Task Every_read_endpoint_responds()
    {
        var data = await CreateMatchWithPredictionAsync();
        var (admin, adminId) = await LoginAsNewUserAsync(UserType.Admin);
        var close = await admin.PutAsJsonAsync("api/matches/full", new MatchDTO
        {
            Id = data.MatchId, TournamentId = data.TournamentId, LocalId = data.LocalId, VisitorId = data.VisitorId,
            Date = DateTime.UtcNow.AddDays(1), IsActive = true, GoalsLocal = 1, GoalsVisitor = 0
        });
        close.EnsureSuccessStatusCode();
        var owner = await (await data.OwnerClient.GetAsync("api/accounts")).Content.ReadFromJsonAsync<User>();
        var page = $"?id={data.GroupId}&id2={data.MatchId}&page=1&recordsNumber=10&filter=a&email={owner!.Email}";

        var urls = new List<string>
        {
            "api/accounts", $"api/accounts/paginated{page}", $"api/accounts/totalRecordsPaginated{page}",
            "api/countries/combo", $"api/countries/{_countryId}", $"api/teams/{data.LocalId}", $"api/teams/combo/{_countryId}",
            "api/tournaments/combo", $"api/tournaments/{data.TournamentId}", $"api/tournamentTeams/combo/{data.TournamentId}",
            $"api/matches/{data.MatchId}", "api/groups/all", $"api/groups/{data.GroupId}",
            $"api/groups/CheckPredictionsForAllMatches/{data.GroupId}", $"api/userGroups/{data.UserGroupId}",
            $"api/userGroups/{data.GroupId}/{owner.Email}", $"api/predictions/{data.PredictionId}",
            $"api/predictions/positions{page}", $"api/predictions/totalRecordsForPositionsPaginated{page}",
            $"api/predictions/paginatedAllPredictions{page}", $"api/predictions/totalRecordsPaginatedAllPredictions{page}",
            $"api/predictions/paginatedBalance{page}", $"api/predictions/totalRecordsBalance{page}"
        };
        foreach (var name in new[] { "countries", "groups", "matches", "predictions", "teams", "tournaments", "tournamentTeams", "userGroups" })
        {
            urls.AddRange([$"api/{name}", $"api/{name}/paginated{page}", $"api/{name}/totalRecords", $"api/{name}/totalRecordsPaginated{page}"]);
        }

        foreach (var url in urls)
        {
            var response = await admin.GetAsync(url);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"{url}: {await response.Content.ReadAsStringAsync()}");
        }
    }

    [TestMethod]
    public async Task Admin_and_users_can_run_the_main_write_flows()
    {
        var (admin, _) = await LoginAsNewUserAsync(UserType.Admin);
        var suffix = Guid.NewGuid().ToString("N")[..8];

        var local = await PostAsync<Team>(admin, "api/teams/full", new TeamDTO { Name = $"A {suffix}", CountryId = _countryId });
        var visitor = await PostAsync<Team>(admin, "api/teams/full", new TeamDTO { Name = $"B {suffix}", CountryId = _countryId });
        var tournament = await PostAsync<Tournament>(admin, "api/tournaments/full", new TournamentDTO { Name = $"T {suffix}", IsActive = true });
        await PostAsync<TournamentTeam>(admin, "api/tournamentTeams/full", new TournamentTeamDTO { TournamentId = tournament.Id, TeamId = local.Id });
        var match = await PostAsync<Match>(admin, "api/matches/full", new MatchDTO
        {
            TournamentId = tournament.Id, LocalId = local.Id, VisitorId = visitor.Id, Date = DateTime.UtcNow.AddDays(1), IsActive = true
        });

        var (owner, _) = await LoginAsNewUserAsync(UserType.User);
        var group = await PostAsync<Group>(owner, "api/groups/full", new GroupDTO { Name = $"G {suffix}", TournamentId = tournament.Id });
        var (member, _) = await LoginAsNewUserAsync(UserType.User);
        await PostAsync<UserGroup>(member, "api/userGroups/join", new JoinGroupDTO { Code = group.Code });

        var duplicated = await member.PostAsJsonAsync("api/userGroups/join", new JoinGroupDTO { Code = group.Code });
        Assert.AreEqual("ERR003", await duplicated.Content.ReadAsStringAsync());

        var inUse = await admin.DeleteAsync($"api/teams/{local.Id}");
        Assert.AreEqual("ERR002", await inUse.Content.ReadAsStringAsync());

        Assert.AreEqual(HttpStatusCode.NoContent, (await admin.DeleteAsync($"api/matches/{match.Id}")).StatusCode);
    }

    [TestMethod]
    public async Task Registration_confirmation_and_password_recovery_links_work()
    {
        var email = $"{Guid.NewGuid():N}@test.local";
        var client = CreateClient();
        var created = await client.PostAsJsonAsync("api/accounts/CreateUser", new
        {
            firstName = "Nuevo", lastName = "Usuario", email, userName = email, password = Password,
            passwordConfirm = Password, language = "es", countryId = _countryId, emailConfirmed = true,
            country = new { id = _countryId, name = "Guatemala" }
        });
        Assert.AreEqual(HttpStatusCode.NoContent, created.StatusCode, await created.Content.ReadAsStringAsync());

        // El cliente no puede saltarse la confirmación.
        var early = await client.PostAsJsonAsync("api/accounts/Login", new LoginDTO { Email = email, Password = Password });
        Assert.AreEqual("ERR008", await early.Content.ReadAsStringAsync());

        var confirm = await client.GetAsync(LinkSentTo(email).PathAndQuery);
        Assert.AreEqual(HttpStatusCode.NoContent, confirm.StatusCode, await confirm.Content.ReadAsStringAsync());

        (await client.PostAsJsonAsync("api/accounts/RecoverPassword", new EmailDTO { Email = email, Language = "en" }))
            .EnsureSuccessStatusCode();
        var token = System.Web.HttpUtility.ParseQueryString(LinkSentTo(email).Query)["token"]!;
        var reset = await client.PostAsJsonAsync("api/accounts/ResetPassword",
            new ResetPasswordDTO { Email = email, NewPassword = "Nueva123!", ConfirmPassword = "Nueva123!", Token = token });
        Assert.AreEqual(HttpStatusCode.NoContent, reset.StatusCode, await reset.Content.ReadAsStringAsync());

        var login = await client.PostAsJsonAsync("api/accounts/Login", new LoginDTO { Email = email, Password = "Nueva123!" });
        Assert.AreEqual(HttpStatusCode.OK, login.StatusCode, await login.Content.ReadAsStringAsync());
    }

    [TestMethod]
    public async Task User_can_update_profile_and_change_password()
    {
        var (client, _) = await LoginAsNewUserAsync(UserType.User);
        var user = (await client.GetFromJsonAsync<User>("api/accounts"))!;
        user.FirstName = "Cambiado";

        var updated = await client.PutAsJsonAsync("api/accounts", user);
        Assert.AreEqual(HttpStatusCode.OK, updated.StatusCode, await updated.Content.ReadAsStringAsync());
        Assert.AreEqual("Cambiado", (await client.GetFromJsonAsync<User>("api/accounts"))!.FirstName);

        var changed = await client.PostAsJsonAsync("api/accounts/changePassword",
            new ChangePasswordDTO { CurrentPassword = Password, NewPassword = "Nueva123!", Confirm = "Nueva123!" });
        Assert.AreEqual(HttpStatusCode.NoContent, changed.StatusCode, await changed.Content.ReadAsStringAsync());
    }

    [TestMethod]
    public async Task OpenApi_document_is_generated()
    {
        var response = await CreateClient().GetAsync("openapi/v1.json");

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, (await response.Content.ReadAsStringAsync())[..500]);
    }

    private static Uri LinkSentTo(string email) => new(Regex.Match(Mails[email], "href =(\\S+?)>").Groups[1].Value);

    private static async Task<T> PostAsync<T>(HttpClient client, string url, object body)
    {
        var response = await client.PostAsJsonAsync(url, body);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, $"{url}: {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }
}
