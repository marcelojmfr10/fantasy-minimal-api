using Fantasy.Shared.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace Fantasy.Api.Common.Realtime;

public interface IRealtimeNotifier
{
    Task MembersChangedAsync(int groupId);

    Task MatchChangedAsync(int tournamentId, int matchId);

    Task GroupsChangedAsync(string email);
}

/// <summary>El cambio ya está guardado: si falla el aviso se registra y la petición sigue siendo correcta.</summary>
public class RealtimeNotifier(IHubContext<FantasyHub> hub, ILogger<RealtimeNotifier> logger) : IRealtimeNotifier
{
    public Task MembersChangedAsync(int groupId) => SendAsync(HubEvents.MembersChanged,
        () => hub.Clients.Group(HubEvents.Group(groupId)).SendAsync(HubEvents.MembersChanged, groupId));

    public Task MatchChangedAsync(int tournamentId, int matchId) => SendAsync(HubEvents.MatchChanged,
        () => hub.Clients.Group(HubEvents.Tournament(tournamentId)).SendAsync(HubEvents.MatchChanged, tournamentId, matchId));

    public Task GroupsChangedAsync(string email) => SendAsync(HubEvents.GroupsChanged,
        () => hub.Clients.User(email).SendAsync(HubEvents.GroupsChanged));

    private async Task SendAsync(string eventName, Func<Task> send)
    {
        try
        {
            await send();
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "No se pudo enviar el evento {Event}.", eventName);
        }
    }
}
