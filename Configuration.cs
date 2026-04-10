using Dalamud.Configuration;
using System;

namespace HuntTracker;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    public int StarMarmotSSpawns { get; set; } = 0;
    public int StarMarmotSKills { get; set; } = 0;
    public int StarMarmotAKills { get; set; } = 0;
    public int StarMarmotBKills { get; set; } = 0;

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}
