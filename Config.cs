using Exiled.API.Interfaces;

namespace AegisProtocol;

public sealed class AegisProtocolConfig : IConfig
{
    public bool IsEnabled { get; set; } = true;
    public bool Debug { get; set; }
    public string ServerTitle { get; set; } = "<size=40><b><color=#7DD3FC>СЕКТОР 19</color></b></size>\n<size=14><color=#5F7990>ПРОТОКОЛ «ЭГИДА»</color></size>";
    public float WelcomeDuration { get; set; } = 8f;
    public ushort RoundStartDuration { get; set; } = 7;
    public float WelcomeVerticalOffset { get; set; } = -8f;
    public float RoundStartVerticalOffset { get; set; } = -1.5f;
    public string WelcomeMessage { get; set; } = "<size=20><color=#F8FAFC>Добро пожаловать, <b><color=#FCD34D>{player}</color></b></color></size>\n<size=14><color=#B7C7D8>Онлайн: <color=#86EFAC>{online}</color>  •  Соблюдайте протокол</color></size>";
    public string RoundStartMessage { get; set; } = "<size=22><color=#F8FAFC><b>РАУНД НАЧАЛСЯ</b></color></size>\n<size=15><color=#B7C7D8>Онлайн: <color=#86EFAC>{online}</color>  •  Действуйте быстро и осторожно</color></size>";
}
