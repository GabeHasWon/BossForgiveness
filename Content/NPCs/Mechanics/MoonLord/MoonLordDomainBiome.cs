using SubworldLibrary;

namespace BossForgiveness.Content.NPCs.Mechanics.MoonLord;

internal class MoonLordDomainBiome : ModBiome
{
    public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

    public override int Music
    {
        get
        {
            if (Main.LocalPlayer.Center.Y < MoonLordPacificationSubworld.StillnessLayer * 16)
                return MusicLoader.GetMusicSlot(Mod, "Assets/Music/Stillness");
            else if (Main.LocalPlayer.Center.Y < MoonLordPacificationSubworld.EmberLayer * 16)
                return MusicLoader.GetMusicSlot(Mod, "Assets/Music/Ember");

            return MusicLoader.GetMusicSlot(Mod, "Assets/Music/Offburn");
        }
    }

    public override bool IsBiomeActive(Player player) => SubworldSystem.Current is MoonLordPacificationSubworld;
}
