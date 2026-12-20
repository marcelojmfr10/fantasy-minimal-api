namespace Fantasy.Api.Features.Accounts;

public class AccountsEndpoints : IEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/accounts").WithTags("accounts");
        group.AddValidation();

        group.MapMethods("", [HttpMethods.Options], () => Results.Ok());
        group.MapPost("Login", Login.Handle);
        group.MapPost("CreateUser", CreateUser.Handle);
        group.MapGet("ConfirmEmail", ConfirmEmail.Handle);
        group.MapPost("ResendToken", ResendToken.Handle);
        group.MapPost("RecoverPassword", RecoverPassword.Handle);
        group.MapPost("ResetPassword", ResetPassword.Handle);

        group.MapGet("", GetCurrentUser.Handle).RequireAuthorization();
        group.MapPut("", UpdateCurrentUser.Handle).RequireAuthorization();
        group.MapPost("changePassword", ChangePassword.Handle).RequireAuthorization();

        // La lista de usuarios son datos personales.
        group.MapGet("paginated", GetUsers.Paginated).RequireAuthorization(Policies.Admin);
        group.MapGet("totalRecordsPaginated", GetUsers.TotalRecords).RequireAuthorization(Policies.Admin);
    }
}
