using CustomItemLib.Events;
using CustomItemLib.Helpers;
using CustomItemLib.Patches;
using InventorySystem.Items;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using UnityEngine;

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
    /// Use <see langword="null"/> to skip any magazine changes.
    /// </summary>
    public virtual int? MagazineSize => null;
    
    /// <summary>
    /// Determines whether chambered ammo is counted towards the custom ammo limit.
    /// Only used when <see cref="MagazineSize"/> is not <see langword="null"/>.
    /// </summary>
    public virtual bool IncludeChamberInMagazineSize => false;

    /// <summary>
    /// Forces the firearm to have certain attachments.
    /// Use <see langword="null"/> to allow any attachments.
    /// </summary>
    public virtual AttachmentName[] Attachments => null;

    /// <inheritdoc/>
    protected override Item CreateItem(Player player, ushort itemSerial)
    {
        var item = base.CreateItem(player, itemSerial);
        if (item is not FirearmItem firearm) return null;

        if (MagazineSize.HasValue)
        {
            var magSize = IncludeChamberInMagazineSize ? MagazineSize.Value - firearm.ChamberMax : MagazineSize.Value;
            FirearmMaxAmmo.MaxAmmoOverrides[firearm.Serial] = magSize;
            Timing.CallDelayed(0, () =>
            {
                if (!MagazineSize.HasValue || firearm.IsDestroyed)
                    return;
                firearm.StoredAmmo = magSize;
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
            FirearmPickupMagazineSync.SetAmmoForPickup(firearm.Type, firearm.Serial, IncludeChamberInMagazineSize ? MagazineSize.Value - 1 : MagazineSize.Value);
        return pickup;
    }

    /// <inheritdoc/>
    public override void SubscribeEvents()
    {
        base.SubscribeEvents();
        LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon += OnOwnerReloadingWeapon;
        LabApi.Events.Handlers.PlayerEvents.ChangingAttachments += OnOwnerChangingAttachments;
        MagazineLoadAmmo.OnMagazineReload += OnOwnerInsertedMagazine;
    }

    /// <inheritdoc/>
    public override void UnsubscribeEvents()
    {
        base.UnsubscribeEvents();
        LabApi.Events.Handlers.PlayerEvents.ReloadingWeapon -= OnOwnerReloadingWeapon;
        LabApi.Events.Handlers.PlayerEvents.ChangingAttachments -= OnOwnerChangingAttachments;
        MagazineLoadAmmo.OnMagazineReload -= OnOwnerInsertedMagazine;
    }

    private void OnOwnerChangingAttachments(PlayerChangingAttachmentsEventArgs ev)
    {
        if (Attachments is null) return;
        if (!Check(ev.FirearmItem)) return;
        ev.IsAllowed = false;
    }

    protected virtual ushort GetAmmoLeft(Player player, FirearmItem firearm)
        => player.GetAmmo(firearm.AmmoType);
    
    protected virtual void SetAmmoLeft(Player player, FirearmItem firearm, ushort amount)
        => player.SetAmmo(firearm.AmmoType, amount);

    protected virtual void OnOwnerReloadingWeapon(PlayerReloadingWeaponEventArgs ev)
    {
        if (MagazineSize is null) return;
        if (!Check(ev.FirearmItem)) return;
        if (ev.FirearmItem.IsReloadingOrUnloading) return;
            
        ev.IsAllowed = IncludeChamberInMagazineSize
            ? ev.FirearmItem.StoredAmmo + ev.FirearmItem.ChamberedAmmo < MagazineSize.Value && GetAmmoLeft(ev.Player, ev.FirearmItem) > 0
            : ev.FirearmItem.StoredAmmo < MagazineSize.Value && GetAmmoLeft(ev.Player, ev.FirearmItem) > 0;
    }

    protected virtual void OnOwnerInsertedMagazine(PlayerInsertedMagazineEventArgs ev)
    {
        if (MagazineSize is null) return;
        if (!Check(ev.FirearmItem)) return;
        var targetAmmo = IncludeChamberInMagazineSize
            ? MagazineSize.Value - ev.FirearmItem.ChamberedAmmo
            : MagazineSize.Value;

        var firearmAmmo = ev.FirearmItem.StoredAmmo;
        var playerAmmo = GetAmmoLeft(ev.Player, ev.FirearmItem);

        if (targetAmmo < firearmAmmo)
        {
            ev.FirearmItem.StoredAmmo = targetAmmo;
            SetAmmoLeft(ev.Player, ev.FirearmItem, (ushort)(playerAmmo + (firearmAmmo - targetAmmo)));
        }
        else if (targetAmmo > firearmAmmo)
        {
            int ammoLeftToAdd = targetAmmo - firearmAmmo;
            if (ammoLeftToAdd > playerAmmo)
                ammoLeftToAdd = playerAmmo;
            ev.FirearmItem.StoredAmmo = firearmAmmo + ammoLeftToAdd;
            SetAmmoLeft(ev.Player, ev.FirearmItem, (ushort)(playerAmmo - ammoLeftToAdd));
        }
    }
}