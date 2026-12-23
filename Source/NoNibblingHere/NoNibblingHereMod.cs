using UnityEngine;
using Verse;

namespace NoNibblingHere
{
    public class NoNibblingHereSettings : ModSettings
    {
        public bool allowInNewZones;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref allowInNewZones, "allowInNewZones", false);
        }
    }

    /// <summary>The mod's page in RimWorld's Mod settings.</summary>
    public class NoNibblingHereMod : Mod
    {
        public static NoNibblingHereSettings Settings { get; private set; }

        public NoNibblingHereMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<NoNibblingHereSettings>();
        }

        // The mod's name, which isn't translated.
        public override string SettingsCategory() => "No Nibbling Here";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var list = new Listing_Standard();
            list.Begin(inRect);
            list.CheckboxLabeled("NNH_Setting_AllowInNewZones".Translate(), ref Settings.allowInNewZones, "NNH_Setting_AllowInNewZonesDesc".Translate());
            list.End();
        }
    }
}
