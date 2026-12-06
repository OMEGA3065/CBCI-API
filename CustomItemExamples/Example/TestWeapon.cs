using CustomItemLib.API;
using CustomItemLib.API.Attributes;
using CustomItemLib.API.CustomWeapons;
using CustomItemLib.API.DefaultComponents;
using CustomItemLib.API.DefaultComponents.CooldownComponents;
using CustomItemLib.Events;
using InventorySystem.Items;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Events;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using UnityEngine;

namespace CustomItemLib.Example
{
    [CustomItem(ItemType.GunE11SR)]
    [CustomItemAttributeBase(typeof(ItemLightComponent<TestWeaponInstance>))]
    [CustomItemAttributeBase(typeof(ItemSelectionDisplayComponent))]
    [CustomItemAttributeBase(typeof(CooldownComponent<TestWeaponInstance, PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>), "Shooting")]
    [CustomItemAttributeBase(typeof(CooldownComponent<TestWeaponInstance, PlayerReloadingWeaponEventArgs, PlayerInsertedMagazineEventArgs>), "Reloading")]
    public class TestWeapon : CustomFirearm<TestWeaponInstance>
    {
        public override string Name => "Testing Gun";
        public override string Description => "Unknown";
        public override string Id => "test_gun";
        public override int? MagazineSize => 100;
        public override AttachmentName[] Attachments => [
            AttachmentName.ScopeSight,
            AttachmentName.Flashlight,
            AttachmentName.RifleBody
        ];
    }

    public class TestWeaponInstance : ItemInstanceBase, IItemLight,
        IFirearmShootingCooldown, IFirearmReloadingCooldown //ICooldownItem<PlayerShootingWeaponEventArgs, PlayerShotWeaponEventArgs>
    {
        public Color ItemLightColor => Color.blue;

        public float ItemLightRange => 4f;

        public float ItemLightIntensity => 7f;
        // public void SubscribeCooldownEvents(LabEventHandler<PlayerShootingWeaponEventArgs> cancellableEventHandler, LabEventHandler<PlayerShotWeaponEventArgs> activationEventHandler)
        // {
        //     LabApi.Events.Handlers.PlayerEvents.ShootingWeapon += cancellableEventHandler;
        //     LabApi.Events.Handlers.PlayerEvents.ShotWeapon += activationEventHandler;
        // }
        //
        // public void UnsubscribeCooldownEvents(LabEventHandler<PlayerShootingWeaponEventArgs> cancellableEventHandler, LabEventHandler<PlayerShotWeaponEventArgs> activationEventHandler)
        // {
        //     LabApi.Events.Handlers.PlayerEvents.ShootingWeapon -= cancellableEventHandler;
        //     LabApi.Events.Handlers.PlayerEvents.ShotWeapon -= activationEventHandler;
        // }
        //
        // public ushort GetItemSerialFromCancellableEvent(PlayerShootingWeaponEventArgs ev)
        //     => ev.FirearmItem.Serial;
        //
        // public ushort GetItemSerialFromActivationEvent(PlayerShotWeaponEventArgs ev)
        //     => ev.FirearmItem.Serial;
        //
        // public Player GetPlayerFromActivationEvent(PlayerShotWeaponEventArgs ev)
        //     => ev.Player;

        public Dictionary<string, double> LastActivations { get; } = [];

        public Dictionary<string, float> CooldownSeconds { get; } = new()
        {
            ["Shooting"] = 2f,
            ["Reloading"] = 10f
        };
    }
}