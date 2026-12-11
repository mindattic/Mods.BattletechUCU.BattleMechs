# Mods.BattletechUCU.BattleMechs

**Every imported Mech in one mod:** the Inner Sphere and Clan Mechs of the big BATTLETECH Mech packs (RogueTech, BTA 3062, BEX, Hyades Rim, JK_Variants, ...) in BATTLETECH UCU, as random enemies, salvage and store stock. They are converted to the plain game, so they need none of those mods' code. Replaces the earlier ISMechs and ClanMechs.

This mod ships no Mechs. They are built on your PC from the packs' own GitHub pages, into this mod's `imported\` folder: by the **in-game setup** (below) or by **MechImport** (in [Mods.BattletechUCU.Mechs](https://github.com/mindattic/Mods.BattletechUCU.Mechs)), the same code. Nothing of theirs is shared. NEWS at startup credits every pack and its authors.

## The tell
- Every imported Mech's name ends in **(IS)** or **(Clan)**.
- Its description starts with the era or collection of its model, the year it was first built and the pack it came from: "Unofficial (BattleMechs, Civil War, 3062): imported from RogueTech." The years are MegaMek's (MegaMek Data, CC BY-NC-SA 4.0, shipped as `data/years.txt`); a variant MegaMek doesn't list gets its chassis' first year. Eras: Base Game, 3025, Star League, Civil War, Clan Invasion, Dark Age, Golden Century, Modern Clan, Custom Designs, Inner Sphere Collection, Clan Collection.

## Install
1. Unzip `dist/Mods.BattletechUCU.BattleMechs.2.4.6-5B.zip` into `BATTLETECH-UCU\Mods\`, or run `build.ps1` (needs Mods.BattletechUCU.Shared and .Mechs beside it; it clones them). Updating by hand: move `imported\` from the older `Mods.BattletechUCU.BattleMechs...` folder into the new one, then delete the older folder (`build.ps1` does both).
2. Start the game. With no Mechs imported yet, the main menu offers **BATTLEMECHS SETUP**: DOWNLOAD fetches the 3 Mech packs and 10 Mech model folders (about 24 GB, from GitHub) into `BATTLETECH-UCU\BattleMechs Downloads`, converts the Mechs and asks to RESTART NOW. A panel at the top of the screen shows the progress; STOP and the next start carry on where it stopped, and broken downloads resume. You need about 50 GB free while it runs.
3. Or, by hand: download the packs and the Community Asset Bundle repos yourself and run MechImport: see the [Mechs README](https://github.com/mindattic/Mods.BattletechUCU.Mechs#use).

The setup downloads exactly the versions listed in `data/sources.json` (each GitHub repo and commit), so every player gets the same Mechs. `MechImport --pin <this repo>` writes that list and the year table from an import.

## Stores
Each planet market sells one imported Inner Sphere Mech and parts for two more, each black market one imported Clan Mech and parts for one more, on top of the usual stock, never instead. Every shop selling a weapon sells its ammo.

## Co-op
Every player needs the same import and the same Community Asset Bundle folders: the in-game setup gives everyone the same. A joining friend's game compares its imported Mechs and model folders with the host's and names any difference.
