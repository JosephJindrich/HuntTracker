using Dalamud.Interface.Windowing;
using ImGuiNET;
using System.Numerics;

namespace HuntTracker.Windows;

public class MainWindow : Window
{
    private readonly Configuration config;

    public MainWindow(Plugin plugin) : base("Hunt Tracker###HuntTracker")
    {
        SizeConstraints = new WindowSizeConstraints
        {
            MinimumSize = new Vector2(420, 200),
            MaximumSize = new Vector2(float.MaxValue, float.MaxValue)
        };
        config = plugin.Configuration;
    }

    public override void Draw()
    {
        if (!ImGui.BeginTabBar("HuntTabs")) return;

        if (ImGui.BeginTabItem("S Ranks"))
        {
            DrawSRankRow("Star Marmot",
                ref config.StarMarmotSSpawns,
                ref config.StarMarmotSKills);
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("A Ranks"))
        {
            DrawRankRow("Star Marmot", ref config.StarMarmotAKills, "A");
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("B Ranks"))
        {
            DrawRankRow("Star Marmot", ref config.StarMarmotBKills, "B");
            ImGui.EndTabItem();
        }

        if (ImGui.BeginTabItem("Settings"))
        {
            ImGui.TextDisabled("No settings yet.");
            ImGui.EndTabItem();
        }

        ImGui.EndTabBar();
    }

    private void DrawSRankRow(string name, ref int spawns, ref int kills)
    {
        ImGui.Text(name);
        ImGui.SameLine(180);

        ImGui.SetNextItemWidth(80);
        if (ImGui.InputInt($"##spawns_{name}", ref spawns))
            config.Save();
        ImGui.SameLine();
        if (ImGui.Button($"Spawn##spawn_{name}"))
        {
            spawns++;
            config.Save();
        }

        ImGui.SameLine();
        ImGui.SetNextItemWidth(80);
        if (ImGui.InputInt($"##kills_s_{name}", ref kills))
            config.Save();
        ImGui.SameLine();
        if (ImGui.Button($"Kill##kill_s_{name}"))
        {
            kills++;
            config.Save();
        }
    }

    private void DrawRankRow(string name, ref int kills, string rankId)
    {
        ImGui.Text(name);
        ImGui.SameLine(180);

        ImGui.SetNextItemWidth(80);
        if (ImGui.InputInt($"##kills_{rankId}_{name}", ref kills))
            config.Save();
        ImGui.SameLine();
        if (ImGui.Button($"Kill##kill_{rankId}_{name}"))
        {
            kills++;
            config.Save();
        }
    }
}
