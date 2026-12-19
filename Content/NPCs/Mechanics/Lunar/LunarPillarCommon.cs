using BossForgiveness.Content.NPCs.Mechanics.MoonLord;
using System.IO;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;

namespace BossForgiveness.Content.NPCs.Mechanics.Lunar;

internal class LunarPillarCommon : ILoadable
{
    public class LunarFragmentSplitting : GlobalItem
    {
        public override bool InstancePerEntity => true;

        public bool NoStack = false;

        public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type is ItemID.FragmentNebula or ItemID.FragmentSolar or ItemID.FragmentStardust or ItemID.FragmentVortex;
        public override void UpdateInventory(Item item, Player player) => NoStack = false;
        public override bool CanStackInWorld(Item destination, Item source) => !NoStack;
        public override void NetSend(Item item, BinaryWriter writer) => writer.Write(NoStack);
        public override void NetReceive(Item item, BinaryReader reader) => NoStack = reader.ReadBoolean();
    }

    public static void SpamFragments(IEntitySource source, Rectangle hitbox, int fragType)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;

        int count = Main.rand.Next(9, 13);

        for (int k = 0; k < count; ++k)
        {
            int subStack = Main.rand.Next(2, 5);
            int item = Item.NewItem(source, hitbox, fragType, subStack);

            Main.item[item].GetGlobalItem<LunarFragmentSplitting>().NoStack = true;
        }
    }

    void ILoadable.Load(Mod mod) => On_WorldGen.StartImpendingDoom += ReplaceImpendingDoom;

    private void ReplaceImpendingDoom(On_WorldGen.orig_StartImpendingDoom orig, int countdownTime)
    {
        Main.NewText("Count: " + MoonLordPacificationTracker.LunarTowersPacified.Count);

        if (MoonLordPacificationTracker.LunarTowersPacified.Count == 4)
        {
            NPC.LunarApocalypseIsUp = false;
            WorldGen.BroadcastText(NetworkText.FromKey("Mods.BossForgiveness.PortalAccess"), new Color(50, 255, 130));

            if (Main.netMode != NetmodeID.MultiplayerClient)
                WorldGen.GetRidOfCultists();

            ModContent.GetInstance<PortalAccessSystem>().HasPortal = true;
            return;
        }

        orig(countdownTime);
    }

    void ILoadable.Unload()
    {
    }
}
