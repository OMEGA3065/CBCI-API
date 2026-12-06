using CustomItemLib.Events;
using InventorySystem.Items.Firearms.Modules;
using LabApi.Events;

namespace CustomItemLib.Patches;

using HarmonyLib;

[HarmonyPatch(typeof(MagazineModule), nameof(MagazineModule.ServerLoadAmmoFromInventory), typeof(int))]
public static class MagazineLoadAmmo
{
    public static LabEvent<PlayerInsertedMagazineEventArgs> OnMagazineReload = new();

    public static void Postfix(MagazineModule __instance, ref int insertionLimit)
    {
        var args = new PlayerInsertedMagazineEventArgs(__instance.UserInv._hub, __instance.Firearm);
        OnMagazineReload.Invoke(args);
    }
}