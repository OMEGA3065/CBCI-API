using InventorySystem.Items.Firearms;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Features.Wrappers;

namespace CustomItemLib.Events;

public class PlayerInsertedMagazineEventArgs : EventArgs, IPlayerEvent, IFirearmItemEvent
{
    public PlayerInsertedMagazineEventArgs(ReferenceHub hub, Firearm weapon)
    {
        Player = Player.Get(hub);
        FirearmItem = FirearmItem.Get(weapon);
    }

    public Player Player { get; }

    public FirearmItem FirearmItem { get; }

    [Obsolete("Use FirearmItem instead")]
    public Item Weapon => FirearmItem;
}