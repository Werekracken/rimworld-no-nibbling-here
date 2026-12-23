# Translating No Nibbling Here

All of the mod's player-facing text can be translated. Only the development mode action and the mod's name stay in English. English is the source language: any text a translation leaves out is shown in English, so a partial translation still works.

## Two ways to share a translation

- **Send it to the author** (a pull request, or the files themselves), so it ships with the mod. This is the preferred way: it stays in step with new versions.
- **Publish it as your own small mod.** Make a mod with just a `Languages/` folder laid out as below, set it to load after No Nibbling Here, and list No Nibbling Here as a dependency. RimWorld merges it in.

## What to translate

Copy the English file into a folder for your language, then translate the text between the tags. Don't change the tag names.

```
Languages/
  English/Keyed/NoNibblingHere.xml    the source text
  French/Keyed/NoNibblingHere.xml     your language (see "Folder names" below)
```

## Folder names

Use the name of RimWorld's own language folder, such as `French (Français)`, or just the part before the bracket, such as `French`. RimWorld ignores a folder it doesn't recognize.

## Arguments in braces

Text in braces, such as `{0}` and `{1}`, is filled in by RimWorld with text that's already translated. Keep every one, but move them wherever your grammar needs them. Don't add arguments the English text doesn't have.

`\n` starts a new line. Keep it.

## Checking your translation

In RimWorld, switch to your language, select a growing zone and hover over the **Allow nibbling** button, then look at **Options → Mod settings → No Nibbling Here**.

If you have the .NET SDK, `dotnet test Tests/NoNibblingHere.Tests` checks every translation for keys that don't exist in English, arguments RimWorld can't fill in, missing number arguments, and folder names RimWorld won't recognize.
