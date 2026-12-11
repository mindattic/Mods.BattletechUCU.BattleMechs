# Mods.BattletechUCU.BattleMechs

**Every imported Mech in one mod:** the Inner Sphere and Clan Mechs of the big BATTLETECH Mech packs (RogueTech, BTA 3062, BEX, Hyades Rim, JK_Variants, ...) in BATTLETECH UCU, as random enemies, salvage and store stock. They are converted to the plain game, so they need none of those mods' code. Replaces the earlier ISMechs and ClanMechs.

This mod ships no Mechs. **MechImport** (in [Mods.BattletechUCU.Mechs](https://github.com/mindattic/Mods.BattletechUCU.Mechs)) imports them on your PC from the packs you downloaded, into this mod's `imported\` folder. Nothing of theirs is shared. NEWS at startup credits every pack and its authors.

## The tell
- Every imported Mech's name ends in **(IS)** or **(Clan)**.
- Its description starts with the era or collection of its model and the pack it came from: "Unofficial (BattleMechs, Civil War): imported from RogueTech." Eras: Base Game, 3025, Star League, Civil War, Clan Invasion, Dark Age, Golden Century, Modern Clan, Custom Designs, Inner Sphere Collection, Clan Collection.

## Install
1. Unzip `dist/BattleMechs.2.4.5-5B.zip` into `BATTLETECH-UCU\Mods\`, or run `build.ps1` (needs Mods.BattletechUCU.Shared and .Mechs beside it; it clones them).
2. Download the packs and the Community Asset Bundle repos (BattletechModders on GitHub), then run MechImport: see the [Mechs README](https://github.com/mindattic/Mods.BattletechUCU.Mechs#use). It removes the old ISMechs and ClanMechs folders.

## Stores
Each planet market sells one imported Inner Sphere Mech and parts for two more, each black market one imported Clan Mech and parts for one more, on top of the usual stock, never instead. Every shop selling a weapon sells its ammo.

## Co-op
Every player needs the same import and the same Community Asset Bundle folders. A joining friend's game compares its imported Mechs with the host's and names any difference.
