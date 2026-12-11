# Plan: check BattleMechs' in-game setup on screen (MAT-T641)

Written 2026-12-10 for another CLI to carry out. Nothing here has been done yet.

## What exists
- The main menu offers BATTLEMECHS SETUP when `imported\mech` is empty and `data\sources.json` has pins (`Mods.BattletechUCU.Mechs/src/Runtime/SetupScreen.cs`).
- The work itself is in `src/Import/Setup.cs` and the rules in `src/Import/SetupRules.cs`, both in Mods.BattletechUCU.Mechs.

Already proven:
- In-game dry run of one source (env `BATTLEMECHS_SETUP_TEST=JK_Variants`, `BATTLEMECHS_SETUP_DIR=<scratch>`): it downloaded, unpacked a copy identical to the git clone (1,236 files) and converted 82 Mechs.
- A normal start with 5,985 Mechs logs "setup: not needed".

Never seen:
- The offer popup, the progress panel, STOP/CONTINUE, TRY AGAIN, RESTART NOW and the restart itself.
- A full 24 GB run.

## Steps
1. **Panel, cheaply.** Start the game with `BATTLEMECHS_SETUP_TEST=JK_Variants` and `BATTLEMECHS_SETUP_DIR=<empty scratch folder>`. Screenshot the panel at the top of the main menu while it runs and when it finishes. Check that:
   - it uses the game's look (dark panel, gold corners, gold bar);
   - no text wraps or is cut (long lines scroll);
   - RESTART NOW is greyed out in a dry run;
   - clicks on the panel don't also press main-menu buttons under it.
   Stop only the game process you started.
2. **The offer.** Move `Mods\Mods.BattletechUCU.BattleMechs\imported` aside (rename it; put it back after). Start normally, then:
   - Screenshot the BATTLEMECHS SETUP popup and check its text: 3 packs, 10 model folders, about 24 GB.
   - Click NOT NOW: the popup closes and nothing downloads.
   - Restore `imported` before going on.
3. **STOP / CONTINUE / resume.** Copy the game folder's `Mods\Mods.BattletechUCU.BattleMechs` setup to a test with a tiny pin list:
   - Make a temporary `data\sources.json` with only `JK_Variants` and `BTA3062`, and `imported` moved aside.
   - Click DOWNLOAD, then STOP during the download.
   - Click CONTINUE: it carries on. The `.done` markers sit in `BATTLETECH-UCU\BattleMechs Downloads\.done`.
   - Let it finish.
   - Restore the real `sources.json` and `imported` afterwards.
4. **RESTART NOW.** At the end of step 3, click RESTART NOW. Then check that:
   - the game quits and starts again on its own;
   - `Mods\.modtek\Database\MetadataDatabase.db` was rebuilt (new timestamp);
   - the log shows the imported count.
   Then restore the real import: run `dotnet run --project tools\MechImport` in Mods.BattletechUCU.Mechs, which rewrites `imported` (expect 5,985 Mechs), and start once to rebuild ModTek's database.
5. **Full run (optional, on a PC with about 50 GB free and time).** Your friend's first start is the natural full test. Ask them for `Mods.BattletechUCU.BattleMechs.log` afterwards: it should end with "setup: finished, N Mechs", and N should match the host's.
6. **Fix what you find.** Use the rules in Mods.BattletechUCU.Mechs and the look in Shared's `GameLook`. Rebuild BattleMechs (`build.ps1`), commit `dist`, and copy the zip to `D:\Games\BattletechUCU Mods 2.4.5-5B\`. Close MAT-T641 with the screenshots' findings.

## Rules that apply
- Stop only processes you started.
- Never commit anything from a pack.
- Tests run only when the owner types /test.
- No hotkeys.
- Text never wraps or is cut.
