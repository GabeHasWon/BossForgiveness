using Terraria.Localization;

namespace BossForgiveness.Common;

internal class MusicDisplayCompat : ModSystem
{
    public override void PostSetupContent()
    {
        if (!ModLoader.TryGetMod("MusicDisplay", out Mod display))
            return;

        LocalizedText modName = Language.GetText("Mods.BossForgiveness.MusicDisplay.ModName");

        void AddMusic(string name)
        {
            LocalizedText author = Language.GetText("Mods.BossForgiveness.MusicDisplay." + name + ".Author");
            LocalizedText displayName = Language.GetText("Mods.BossForgiveness.MusicDisplay." + name + ".DisplayName");
            display.Call("AddMusic", (short)MusicLoader.GetMusicSlot(ModContent.GetInstance<BossForgiveness>(), "Assets/Music/" + name), displayName, author, modName);
        }

        AddMusic("Ember");
        AddMusic("Offburn");
        AddMusic("Stillness");
    }
}
