using LabApi.Events;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;

namespace CustomItemLib.API.DefaultComponents.CooldownComponents;

public interface IFirearmReloadingCooldown
        : ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>
{
    ushort ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>
        .GetItemSerialFromActivationEvent(PlayerShotWeaponEventArgs ev)
        => ev.FirearmItem.Serial;

    ushort ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>
        .GetItemSerialFromCancellableEvent(PlayerShootingWeaponEventArgs ev)
        => ev.FirearmItem.Serial;

    Player ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>
        .GetPlayerFromActivationEvent(PlayerShotWeaponEventArgs ev)
        => ev.Player;

    void ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>.SubscribeCooldownEvents(LabEventHandler<PlayerShootingWeaponEventArgs> cancellableEventHandler, LabEventHandler<PlayerShotWeaponEventArgs> activationEventHandler)
    {
        LabApi.Events.Handlers.PlayerEvents.ShootingWeapon += cancellableEventHandler;
        LabApi.Events.Handlers.PlayerEvents.ShotWeapon += activationEventHandler;
    }

    void ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>.UnsubscribeCooldownEvents(LabEventHandler<PlayerShootingWeaponEventArgs> cancellableEventHandler, LabEventHandler<PlayerShotWeaponEventArgs> activationEventHandler)
    {
        LabApi.Events.Handlers.PlayerEvents.ShootingWeapon -= cancellableEventHandler;
        LabApi.Events.Handlers.PlayerEvents.ShotWeapon -= activationEventHandler;
    }
}