using System;
using System.IO;
using System.Reflection;
using Mods.BattletechUCU.Mechs;
using Mods.BattletechUCU.Shared;

namespace Mods.BattletechUCU.BattleMechs
{
    /// <summary>
    /// ModTek entry point (mod.json DLLEntryPoint). BattleMechs holds every Mech, Inner Sphere and Clan, that MechImport
    /// (Mods.BattletechUCU.Mechs) converted from the downloaded packs into imported\ on this PC; ModTek loads them through
    /// mod.json's manifest. It says what was imported and credits the packs (log and NEWS), and with no Mechs yet offers the in-game setup
    /// (SetupScreen), which downloads the pinned packs and model folders and imports them.
    /// </summary>
    public static class Main
    {
        public static void Init(string modDirectory, string settingsJson)
        {
            Log.Open(Path.Combine(modDirectory, "Mods.BattletechUCU.BattleMechs.log"));
            ShopAmmo.Install();
            var a = (AssemblyInformationalVersionAttribute)Attribute.GetCustomAttribute(typeof(Main).Assembly, typeof(AssemblyInformationalVersionAttribute));
            Log.Info("Mods.BattletechUCU.BattleMechs loaded v" + (a?.InformationalVersion ?? "?"));
            ImportedMechs.Announce(modDirectory, "BattleMechs", "Inner Sphere and Clan");
            SetupScreen.Install(modDirectory);
        }
    }
}
