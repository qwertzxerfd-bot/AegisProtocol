using System;
using System.Globalization;
using Exiled.API.Features;
using Exiled.Events.EventArgs.Player;
using PlayerEvents = Exiled.Events.Handlers.Player;
using ServerEvents = Exiled.Events.Handlers.Server;

namespace AegisProtocol;

public sealed class AegisProtocolPlugin : Plugin<AegisProtocolConfig>
{
    private ServerPresentation? presentation;

    public override string Name => "Протокол «Эгида»";
    public override string Author => "Top_kv";
    public override Version Version => new(1, 0);
    public override Version RequiredExiledVersion => new(9, 14, 2);

    public override void OnEnabled()
    {
        presentation = new ServerPresentation(Config);
        presentation.Subscribe();
        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        presentation?.Unsubscribe();
        presentation = null;
        base.OnDisabled();
    }
}

internal sealed class ServerPresentation
{
    private readonly AegisProtocolConfig config;

    public ServerPresentation(AegisProtocolConfig config)
    {
        this.config = config;
    }

    public void Subscribe()
    {
        PlayerEvents.Verified += OnVerified;
        ServerEvents.AllPlayersSpawned += OnAllPlayersSpawned;
    }

    public void Unsubscribe()
    {
        PlayerEvents.Verified -= OnVerified;
        ServerEvents.AllPlayersSpawned -= OnAllPlayersSpawned;
    }

    private void OnVerified(VerifiedEventArgs ev)
    {
        if (!ev.Player.IsConnected)
            return;

        ev.Player.Broadcast(
            (ushort)Math.Max(1, Math.Round(config.WelcomeDuration)),
            MessageTemplate.Render(config.WelcomeMessage, config.ServerTitle, ev.Player.Nickname, config.WelcomeVerticalOffset),
            shouldClearPrevious: true);
    }

    private void OnAllPlayersSpawned()
    {
        foreach (Player player in Player.Enumerable)
        {
            player.Broadcast(
                config.RoundStartDuration,
                MessageTemplate.Render(config.RoundStartMessage, config.ServerTitle, player.Nickname, config.RoundStartVerticalOffset),
                shouldClearPrevious: true);
        }
    }
}

internal static class MessageTemplate
{
    public static string Render(string message, string serverTitle, string playerName, float verticalOffset)
    {
        string body = message
            .Replace("{server}", serverTitle)
            .Replace("{player}", playerName)
            .Replace("{online}", Player.ConnectedCount.ToString(CultureInfo.InvariantCulture));

        return $"<align=center><voffset={verticalOffset.ToString("0.0", CultureInfo.InvariantCulture)}em>{body}</voffset></align>";
    }
}


