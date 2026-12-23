# Playtesting No Nibbling Here locally

This guide assumes no RimWorld modding experience. Steps 1–3 happen only once. After that, each round of testing is just the "Iterating" loop at the end.

Paths assume the default Steam install: `C:\Program Files (x86)\Steam\steamapps\common\RimWorld`.

## 1. Build the mod

From the repository folder, in PowerShell:

```powershell
dotnet build Source\NoNibblingHere -c Release
```

This compiles the C# code to `1.7\Assemblies\NoNibblingHere.dll`. RimWorld loads every DLL in that folder. You need the .NET SDK 10 or newer.

**RimWorld must be closed when you build.** While RimWorld is running, it locks the DLL and the build fails with a "file is being used" error.

## 2. Link the mod into RimWorld's Mods folder (once)

RimWorld finds local mods in its `Mods` folder. Rather than copying files after every build, link them, so RimWorld always sees the latest files the next time it starts. Changes to C# code still need a build first. It doesn't need administrator rights. From the repository folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/LinkMod.ps1
```

It makes `Publish\NoNibblingHere` in the repository, a folder of links to only the files that get published (`About`, `1.7`, `Languages`, and `LICENSE`), and points `Mods\NoNibblingHere` at it. RimWorld's Workshop uploader uploads everything in the mod's folder, so linking the whole repository would publish `.git`, the tests, and build files that hold your local file paths.

Run it again if you add a new top-level folder to the mod (and add the folder to the script's list). If RimWorld is installed elsewhere, pass `-RimWorldDir "D:\Games\RimWorld"`.

To remove it later, delete only the link. This leaves the repository alone:

```powershell
(Get-Item "C:\Program Files (x86)\Steam\steamapps\common\RimWorld\Mods\NoNibblingHere").Delete()
```

Don't use `Remove-Item` for this. `Mods\NoNibblingHere` is a junction, and Windows PowerShell 5.1 can follow it and delete the files it points to. If a prompt says the item "has children", answer **No**.

## 3. Turn on Development mode and the mod (once)

1. Start RimWorld.
2. **Options → General → Development mode**: tick it. It adds a debug toolbar at the top of the screen and opens the log window automatically whenever an error happens.
3. **Mods** on the main menu: find **No Nibbling Here** in the inactive list (its icon is a goat) and activate it. It must load **after Harmony**. Click **Auto-sort** if the list complains.
4. Close the Mods window. RimWorld restarts to load the mod.

The mod writes nothing to the log when all is well.

## 4. Set up a test map

**Do the first check below before anything else** if you want to test an existing save: it needs a save made without the mod. Work on a copy of any save you care about.

1. Start a new colony, or load a save. Make two growing zones side by side, at least 5×5 each, in the open.
2. Fill them with crops: open **Debug actions**, search for "spawn", choose **Spawn thing**, pick `Plant_Corn` or `Plant_Haygrass`, and click cells in both zones. Then use **Grow plant to maturity** on them, because animals only eat plants that are nearly grown.
3. Get some animals: **Spawn pawn** in Debug actions, then **Tame animal**. Useful ones:
   - a **hare** or **guinea pig**: a pet that eats growing plants and doesn't need a pen
   - a **goat** or **cow**: a pen animal
   - a **labrador**: doesn't eat growing plants, but eats harvested corn
4. To make an animal eat right away: open **Debug actions**, search for **Nibble now** (under "No Nibbling Here"), and click the animal.
   - It makes the animal hungry, runs the same search a hungry animal would, sends it to eat, and says what it chose. If there's nothing it can eat, it says so.
   - To keep the action handy, pin it: click the pin beside it in the debug actions list, then turn on the **dev palette** from the debug toolbar.
   - The animal takes the closest food it's allowed, so put it right beside the zone you're testing. Wild grass counts as food too.

## 5. What to check

Watch for red errors in the log while you go through these.

- [ ] **Existing save:** load a save made without the mod. Its growing zones all have **Allow nibbling** on.
- [ ] **New zones:** draw a new growing zone. **Allow nibbling** is off.
- [ ] **The setting:** turn on **Options → Mod settings → No Nibbling Here → Allow nibbling in new growing zones**. The next new zone has it on, and zones you already had don't change. The setting is still there after restarting RimWorld.
- [ ] **A pet:** put a hare beside a zone with nibbling off, with an allowed zone a little farther away. **Nibble now** sends it to the allowed zone (or to wild grass), never to the closer one. Turn nibbling on, and it eats there.
- [ ] **A pen animal:** the same with a goat, in a pen with both zones inside.
- [ ] **Harvested food:** drop some corn in a zone with nibbling off (**Spawn thing** or harvest some). **Nibble now** on a labrador never picks it. Turn nibbling on, and it does.
- [ ] **Already eating:** turn nibbling off while an animal is eating in the zone. It stops and goes elsewhere.
- [ ] **Several zones:** select two zones (hold Shift). One click changes both. If one is on and the other off, the click changes only those that match the button, the same as **Allow sowing**.
- [ ] **Nothing else to eat:** shut an animal in a small walled or fenced space where the only food is a zone with nibbling off. **Nibble now** says it found nothing. Leave it at high speed: it goes hungry without eating the crop, and the log stays free of errors. RimWorld's hungry animal alert appears.
- [ ] **Walking:** animals still wander through the zone.
- [ ] **Pen numbers:** select the pen marker. **Nutrition growth** drops when you turn nibbling off in a zone inside the pen, and comes back when you turn it on. The pen's size stays the same.
- [ ] **Saving:** save and load. Every zone has the setting it had. Expand and shrink a zone: it keeps its setting.
- [ ] **Wild animals:** **Nibble now** on a wild hare beside the zone still sends it to the crop.
- [ ] **Gravship (with Odyssey, if you have one handy):** a growing zone on the ship keeps its setting after you land.

## Iterating

1. Close RimWorld. Code and XML are only read at startup.
2. Rebuild: `dotnet build Source\NoNibblingHere -c Release`. Without this, changes to text and XML show up in the game, but changes to C# code don't.
3. Start RimWorld again. The links mean it picks up the new build automatically.

Tip: make a save beside your zones and name it `autostart`. With Development mode on, RimWorld loads it straight away at launch.

## Reporting problems

The most useful things to send back:
- what you did and what happened
- the full log. Copy it from the in-game log window, or use this file, which is rewritten every launch: `%USERPROFILE%\AppData\LocalLow\Ludeon Studios\RimWorld by Ludeon Studios\Logs\Player.log`
