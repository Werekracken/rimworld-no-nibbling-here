# No Nibbling Here

A RimWorld 1.7 mod that lets you choose which growing zones your pets and livestock can eat from. Select a growing zone and turn off **Allow nibbling**, and your animals leave everything in it alone.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)

No expansions are needed.

## How it works

- **A button on each growing zone.** **Allow nibbling** sits beside RimWorld's own **Allow sowing** and **Allow cutting**, and works the same way. With several zones selected, it changes all of them that have the same setting as the one shown.
- **It covers everything in the zone:** the crop, wild plants growing among it, and food lying on the ground. The last one matters because dogs, for example, don't eat growing plants, but do eat harvested vegetables before anyone hauls them.
- **Only eating changes.** Animals can still walk through the zone. Pens and allowed areas work as normal.
- **Animals look elsewhere.** A hungry animal goes to the closest food it's allowed to eat, as if the zone weren't there. It never sets off for food it can't have.
- **They'd rather starve.** Even a starving animal won't eat where nibbling is off, so make sure there's other food. RimWorld's usual alerts for hungry animals still appear.
- **Animals already eating stop.** When you turn nibbling off, animals that are eating in the zone, or on their way to, look for other food.
- **New zones start with nibbling off.** You can change that in **Options → Mod settings → No Nibbling Here**. When you add the mod to an existing save, the zones you already have still allow nibbling, because some may be there for grazing.
- **It's saved with your game** and belongs to the zone: it stays the same when you expand, shrink, or rename the zone, or when a gravship carries it to a new map.

### Which animals

All animals that belong to your colony, whether they're pets, livestock in a pen, or part of a caravan that's visiting a map. Wild animals, and animals of visitors, traders, and raiders, eat what they like.

### What isn't covered

- **Hydroponics basins and planters.** They're buildings, not growing zones.
- **Food a colonist fetches.** Colonists can still pick up food from the zone to tame, train, or feed an animal.
- **Predators' kills.** An animal that hunts eats its prey where it falls, even in a zone. It won't go back later for a corpse lying there.
- **Food outside the zone.** Once the harvest is in a stockpile, use an allowed area to protect it.

### Pens

A pen marker shows how much nutrition grows in its pen each day, and how much food lies in it. Both leave out zones where nibbling is off, so the numbers show what the animals can really eat. The zones still count towards the pen's size.

RimWorld bases nutrition growth on the wild plants the soil could grow, not on your crops, with or without this mod. A pen full of haygrass grows more food than its marker says.

## Compatibility

- **Requires Harmony.** My other mods don't, but RimWorld has no other way to add a button to a growing zone, or to leave food out of the search animals do. See [How it's done](#how-its-done).
- **Animals and crops from other mods:** should work, as long as they use RimWorld's own food search and growing zones. An animal with its own way of finding food isn't covered.
- **Grazing Area:** does something different. It lets livestock graze in an area without fences.
- **Existing saves:** safe to add. If you remove it, RimWorld logs an error the first time you load the save, then carries on without it.

## Translations

All player-facing text can be translated, and translations are welcome. The [TRANSLATING.md](TRANSLATING.md) guide explains how.

## AI disclosure

Sometimes AI assistance is used for code and documentation, but not for art or audio.

## Layout

```
About/About.xml                  Mod metadata
CHANGELOG.md                     What changed in each release
PLAYTESTING.md                   How to build the mod and test it in RimWorld
TRANSLATING.md                   How to translate the mod
Workshop/Description.bbcode      The Steam Workshop page text (Steam's BBCode)
LICENSE                          MIT
1.7/Assemblies/                  Build output (not committed)
Languages/English/Keyed/         All player-facing text
Source/NoNibblingHere/           C# project
  NibblingRules.cs               Remembers the zones where nibbling is off, and saves them
  Nibblers.cs                    Stops animals that are already eating
  Patches_Eating.cs              Keeps animals away from the food
  Patches_PenFood.cs             Keeps that food out of a pen's numbers
  Patches_Zone.cs                The button, and the default for new zones
  NoNibblingHereMod.cs           Mod settings
  DebugActions_Nibbling.cs       The "Nibble now" action in development mode
  Startup.cs                     The button's picture, and applies the patches
Tests/NoNibblingHere.Tests/      Unit and integration tests (not part of the mod)
Tools/LinkMod.ps1                Links the mod into RimWorld's Mods folder, publishable files only
Tools/Check.ps1                  Runs every check: formatting, analyzers, build, tests
.github/workflows/ci.yml         The same checks on pull requests, minus the mod build
.github/workflows/actions.lock   Pins each GitHub Action to a commit (update with gh actions-lock)
.github/workflows/actions-lock.yml  Checks that actions.lock is up to date
```

## How it's done

An animal can start a meal in two ways, and the mod patches both:

1. **When it's hungry.** Pets, pen animals, and roped animals all use the same search, which looks at nearby plants and items from the closest outwards and calls `FoodUtility.WillEat` on each. The patch makes that answer no for food in a zone where nibbling is off, so the search moves on.
2. **"Out of curiosity".** Every 60 days or so, an animal eats a random item near it (`JobGiver_EatRandom`). The patch cancels that if the item is in such a zone.

Without Harmony, the mod would need its own copy of the game's food search, which would miss other mods' changes to it. The button would have to be a separate tool in the Architect menu, because zones, unlike buildings, can't be given new parts through XML.

The mod remembers zones by their ID in a `GameComponent`. The game keeps a zone's ID when a gravship moves it.

## Building and testing

See [PLAYTESTING.md](PLAYTESTING.md) for building the mod and testing it in RimWorld.

Before committing, run every check from the repo folder:

```powershell
powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
```

It checks formatting and code style (`.editorconfig`), runs .NET's analyzers with warnings treated as errors, builds the mod, and runs the tests. `powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1 -Fix` applies formatting fixes. The tests cover:

- **The mod's XML and text:** every file is valid, every text key the code uses exists in English, translations use only keys and arguments that English has, and the mod list and the Workshop page open with the same words.
- **RimWorld itself** (integration tests): every patch applies to the installed game's code, the game has no new ways to start a meal, gravships keep zone IDs, and the picture the mod borrows exists. Run the checks after every RimWorld update. They're skipped where RimWorld isn't installed. Set `RIMWORLD_DIR` if it isn't in the default Steam folder.

What animals really do, the button, and saving can only be checked in-game, with the checklist in [PLAYTESTING.md](PLAYTESTING.md).

GitHub CI runs the same checks on every pull request, except building the mod itself and the integration tests: those need RimWorld's own files, which can't be put on GitHub.

## Publishing

The published mod is `About/`, `1.7/`, `Languages/`, and `LICENSE`. RimWorld's Workshop uploader uploads everything in the mod's folder, so upload from the folder that `Tools/LinkMod.ps1` sets up (see [PLAYTESTING.md](PLAYTESTING.md)), which holds only those. Never upload the whole repository: when you build, `Source/NoNibblingHere/obj/` holds build metadata with local file paths.

Before the first upload, add a Workshop preview as `About/Preview.png` (under 1 MB). It can be a GIF under that name: Steam keeps GIFs animated, but RimWorld's own mod list can't show them.

The first upload writes `About/PublishedFileId.txt`. Commit it: it ties future uploads to the same Workshop page.

RimWorld doesn't upload the page text. On the Workshop page, paste `Workshop/Description.bbcode` into the description, and add Harmony as a required item. Update the description whenever the README changes, so they stay in step.

For each release, bump `<modVersion>` in `About/About.xml` and add the release's notes to [CHANGELOG.md](CHANGELOG.md). RimWorld's uploader only sends an automatic change note, so after uploading, replace it with the release's notes on the Workshop page's **Change Notes** tab.

## License

[MIT](LICENSE).
