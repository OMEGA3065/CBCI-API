using CustomItemLib.DisplayKit;
using CustomItemLib.Helpers;
using CustomItemLib.Patches;
using InventorySystem.Items;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;
using UnityEngine;
using Utils.NonAllocLINQ;

namespace CustomItemLib.API.CustomWeapons;

/// <summary>
/// The base for any regular Firearms.
/// The only accepted types for this class all begin with <strong>ItemType.Gun…</strong>.
/// </summary>
/// <typeparam name="T"><inheritdoc/></typeparam>
public abstract class CustomFirearm<T> : CustomItemBase<T> where T : ItemInstanceBase
{
    /// <inheritdoc/>
    public override ItemType Type
    {
        get
        {
            ItemType type = base.Type;
            if (!type.ToString().StartsWith("Gun"))
                throw new ArgumentException($"The item type ({type}) cannot be used for the type of ({nameof(CustomFirearm<T>)}). Please use one of: [{Enum.GetNames(typeof(ItemType)).Where(t => t.StartsWith("Gun")).Aggregate((a, b) => $"{a}, {b}")}]");
            return type;
        }
    }

    /// <summary>
    /// Changes the firearm's magazine size.
    /// Use <see cref="null"/> to skip any magazine changes.
    /// </summary>
    public virtual int? MagazineSize => null;

    /// <summary>
    /// Forces the firearm to have certain attachments.
    /// Use <see cref="null"/> to allow any attachments.
    /// </summary>
    public virtual AttachmentName[] Attachments => null;

    /// <summary>
    /// Forces the firearm to have a lower fire-rate.
    /// Number indicates cooldown between shots fired in seconds.
    /// Use <see cref="null"/> for default unmodified fire rate.
    /// </summary>
    public virtual float? FireRate => null;

    private readonly Dictionary<T, double> _lastShot = [];

    /// <inheritdoc/>
    protected override Item CreateItem(Player player, ushort itemSerial)
    {
        var item = base.CreateItem(player, itemSerial);
        if (item is not FirearmItem firearm) return null;

        if (MagazineSize.HasValue)
        {
            FirearmMaxAmmo.MaxAmmoOverrides[firearm.Serial] = MagazineSize.Value;
            Timing.CallDelayed(0, () =>
            {
                if (!MagazineSize.HasValue || firearm.IsDestroyed)
                    return;
                firearm.StoredAmmo = MagazineSize.Value;
            });
        }

        if (Attachments is not null)
            firearm.AttachmentsCode = firearm.ValidateAttachmentsCode(Attachments);
        return item;
    }

    /// <inheritdoc/>
    protected override Pickup CreatePickup(Vector3? position, ushort itemSerial)
    {
        var pickup = CreateItem(Player.Host, itemSerial).DropItem();
        pickup.Position = position ?? Vector3.zero;
        if (pickup is not FirearmPickup firearm) return null;
        if (MagazineSize.HasValue)
            FirearmPickupMagazineSync.SetAmmoForPickup(firearm.Type, firearm.Serial, MagazineSize.Value);
        return pickup;
    }

    public override bool TryDestroyInstance(ItemInstanceBase itemInstanceU, bool force = false)
    {
        if (itemInstanceU is not T itemInstance) return true;
        if (!base.TryDestroyInstance(itemInstanceU, force))
            return false;

        _lastShot.Remove(itemInstance);
        return true;
    }

    /// <inheritdoc/>
    public override void SubscribeEvents()
    {
        base.SubscribeEvents();
        LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon += OnOwnerReloadingWeapon;
        LabApi.Events.Handlers.PlayerEvents.ReloadedWeapon += OnOwnerReloadedWeapon;
        LabApi.Events.Handlers.PlayerEvents.ChangingAttachments += OnOwnerChangingAttachments;
        LabApi.Events.Handlers.PlayerEvents.ShootingWeapon += OnOwnerShootingWeapon;
        LabApi.Events.Handlers.PlayerEvents.ShotWeapon += OnOwnerShotWeapon;
        LabApi.Events.Handlers.PlayerEvents.ChangedItem += OnOwnerChangedItem;
    }

    /// <inheritdoc/>
    public override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
        LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon -= OnOwnerReloadingWeapon;
        LabApi.Events.Handlers.PlayerEvents.ReloadedWeapon -= OnOwnerReloadedWeapon;
        LabApi.Events.Handlers.PlayerEvents.ChangingAttachments -= OnOwnerChangingAttachments;
        LabApi.Events.Handlers.PlayerEvents.ShootingWeapon -= OnOwnerShootingWeapon;
        LabApi.Events.Handlers.PlayerEvents.ShotWeapon -= OnOwnerShotWeapon;
        LabApi.Events.Handlers.PlayerEvents.ChangedItem -= OnOwnerChangedItem;
    }

    private void OnOwnerChangingAttachments(PlayerChangingAttachmentsEventArgs ev)
    {
        if (Attachments is null) return;
        if (!Check(ev.FirearmItem)) return;
        ev.IsAllowed = false;
    }

    protected virtual void OnOwnerReloadingWeapon(PlayerReloadingWeaponEventArgs ev)
    {
        if (MagazineSize is null) return;
        if (!Check(ev.FirearmItem)) return;
        ev.IsAllowed = ev.FirearmItem.StoredAmmo < MagazineSize.Value && ev.Player.GetAmmo(ev.FirearmItem.AmmoType) > 0;
    }

    protected virtual void OnOwnerReloadedWeapon(PlayerReloadedWeaponEventArgs ev)
    {
        if (MagazineSize is null) return;
        if (!Check(ev.FirearmItem)) return;
        int targetAmmo = MagazineSize.Value;

        ItemType ammoType = ev.FirearmItem.AmmoType;
        int firearmAmmo = ev.FirearmItem.StoredAmmo;
        int playerAmmo = ev.Player.GetAmmo(ammoType);

        if (targetAmmo < firearmAmmo)
        {
            ev.FirearmItem.StoredAmmo = targetAmmo;
            ev.Player.SetAmmo(ammoType, (ushort)(playerAmmo + (firearmAmmo - targetAmmo)));
        }
        else if (targetAmmo > firearmAmmo)
        {
            int ammoLeftToAdd = targetAmmo - firearmAmmo;
            if (ammoLeftToAdd > playerAmmo)
                ammoLeftToAdd = playerAmmo;
            ev.FirearmItem.StoredAmmo = firearmAmmo + ammoLeftToAdd;
            ev.Player.SetAmmo(ammoType, (ushort)(playerAmmo - ammoLeftToAdd));
        }
    }

    private void OnOwnerShootingWeapon(PlayerShootingWeaponEventArgs ev)
    {
        if (FireRate is null) return;
        if (Instances.FirstOrDefault(i => i.Check(ev.FirearmItem)) is not T item)
            return;

        if (!_lastShot.TryGetValue(item, out var lastShot)) return;
        if (NetworkTime.time >= lastShot + FireRate) return;

        ev.IsAllowed = false;
    }

    private void OnOwnerShotWeapon(PlayerShotWeaponEventArgs ev)
    {
        if (FireRate is null) return;
        if (Instances.FirstOrDefault(i => i.Check(ev.FirearmItem)) is not T item)
            return;

        var startTime = _lastShot[item] = NetworkTime.time;
        CooldownIndicator.StartCooldown(ev.Player, ev.FirearmItem.Serial, startTime, FireRate.Value);
    }

    private void OnOwnerChangedItem(PlayerChangedItemEventArgs ev)
    {
        if (FireRate is null || ev.NewItem is null) return;
        if (Instances.FirstOrDefault(i => i.Check(ev.NewItem)) is not T item)
            return;

        if (!_lastShot.TryGetValue(item, out var lastShot)) return;
        if (NetworkTime.time >= lastShot + FireRate) return;

        CooldownIndicator.StartCooldown(ev.Player, ev.NewItem.Serial, lastShot, FireRate.Value);
    }
}