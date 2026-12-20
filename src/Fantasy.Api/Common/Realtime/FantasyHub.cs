using Fantasy.Shared.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace Fantasy.Api.Common.Realtime;

/// <summary>Admite anónimos (la vista pública de posiciones se actualiza) porque solo se envían Ids.</summary>
public class FantasyHub(DataContext db) : Hub
{
    public async Task SubscribeGroup(int groupId)
    {
        var tournamentId = await db.Groups
            .AsNoTracking()
            .Where(x => x.Id == groupId)
            .Select(x => (int?)x.TournamentId)
            .FirstOrDefaultAsync();
        if (tournamentId == null)
        {
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, HubEvents.Group(groupId));
        await Groups.AddToGroupAsync(Context.ConnectionId, HubEvents.Tournament(tournamentId.Value));
    }

    // No se sale del torneo: otra suscripción de la misma conexión puede compartirlo.
    public Task UnsubscribeGroup(int groupId) =>
        Groups.RemoveFromGroupAsync(Context.ConnectionId, HubEvents.Group(groupId));
}

/// <summary>El token identifica al usuario por correo (ClaimTypes.Name), no por Id.</summary>
public class EmailUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection) => connection.User?.FindFirst(ClaimTypes.Name)?.Value;
}
