using CustomItemLib.Events;
using CustomItemLib.Patches;
using LabApi.Events;
using LabApi.Events.Arguments.PlayerEvents;

namespace CustomItemLib.API.DefaultComponents.CooldownComponents;

public interface IFirearmReloadingCooldown
        : ICooldownItem<PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>
{
    ushort ICooldownItem<PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>
        .GetItemSerialFromActivationEvent(PlayerInsertedMagazineEventArgs ev)
        => ev.FirearmItem!.Serial;

    ushort ICooldownItem<PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>
        .GetItemSerialFromCancellableEvent(PlayerReloadingWeaponEventArgs ev)
        => ev.FirearmItem.Serial;

    // Player ICooldownItem<PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>
    //     .GetPlayerFromActivationEvent(PlayerInsertedMagazineEventArgs ev)
    //     => ev.Player;

    void ICooldownItem<PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>.SubscribeCooldownEvents(LabEventHandler<PlayerReloadingWeaponEventArgs> cancellableEventHandler, LabEventHandler<PlayerInsertedMagazineEventArgs> activationEventHandler)
    {
        LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon += cancellableEventHandler;
        MagazineLoadAmmo.OnMagazineReload += activationEventHandler;
    }

    void ICooldownItem<PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>.UnsubscribeCooldownEvents(LabEventHandler<PlayerReloadingWeaponEventArgs> cancellableEventHandler, LabEventHandler<PlayerInsertedMagazineEventArgs> activationEventHandler)
    {
        LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon -= cancellableEventHandler;
        MagazineLoadAmmo.OnMagazineReload -= activationEventHandler;
    }
}