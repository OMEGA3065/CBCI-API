using CustomItemLib.DisplayKit;
using LabApi.Events;
using LabApi.Events.Arguments.Interfaces;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using Mirror;

namespace CustomItemLib.API.DefaultComponents;

/// <summary>
/// <para>
/// NOTE: You can look at the other interfaces in the <c>CustomItemLib.API.DefaultComponents.CooldownComponents</c>
/// namespace for some common event implementations.
/// </para>
///
/// <para>
/// An interface defining all expected fields of an <see cref="ItemInstanceBase"/>.
/// Used by <see cref="CooldownComponent{T, TEventArgs}"/>.
/// </para>
/// </summary>
/// <typeparam name="TCancellableEventArgs">The event argument type used for the cancellable event.</typeparam>
/// <typeparam name="TActivationEventArgs">The event argument type used for the activation detection event.</typeparam>
public interface ICooldownItem<TCancellableEventArgs, TActivationEventArgs>
    where TCancellableEventArgs : EventArgs, ICancellableEvent
    where TActivationEventArgs : EventArgs
{
    public void SubscribeCooldownEvents(
        LabEventHandler<TCancellableEventArgs> cancellableEventHandler,
        LabEventHandler<TActivationEventArgs> activationEventHandler
        );

    public void UnsubscribeCooldownEvents(
        LabEventHandler<TCancellableEventArgs> cancellableEventHandler,
        LabEventHandler<TActivationEventArgs> activationEventHandler
    );

    public ushort GetItemSerialFromCancellableEvent(TCancellableEventArgs ev);
    public ushort GetItemSerialFromActivationEvent(TActivationEventArgs ev);
    public Player GetPlayerFromActivationEvent(TActivationEventArgs ev);

    public double LastActivation { get; set; }
    public float CooldownSeconds { get; }
}

/// <summary>
/// A component used for giving the attached <see cref="CustomItemBase{T}"/> a configurable cooldown.
/// </summary>
/// <typeparam name="T"><inheritdoc/></typeparam>
/// <typeparam name="TCancellableEventArgs">The event argument type used for the cancellable event.</typeparam>
/// <typeparam name="TActivationEventArgs">The event argument type used for the activation event.</typeparam>
public class CooldownComponent<T, TCancellableEventArgs, TActivationEventArgs> : ComponentBase<T>
    where T : ItemInstanceBase, ICooldownItem<TCancellableEventArgs, TActivationEventArgs>
    where TCancellableEventArgs : EventArgs, ICancellableEvent
    where TActivationEventArgs : EventArgs
{

    /// <inheritdoc/>
    public override void SubscribeEvents(T itemInstance)
    {
        base.SubscribeEvents(itemInstance);
        itemInstance.SubscribeCooldownEvents(
            GetLabEvent<TCancellableEventArgs>(itemInstance, CancellableEvent, "cooldown-cancellableEvent"),
            GetLabEvent<TActivationEventArgs>(itemInstance, ActivationEvent, "cooldown-activationEvent")
            );

        LabApi.Events.Handlers.PlayerEvents.ChangedItem +=
            GetLabEvent<PlayerChangedItemEventArgs>(itemInstance, OwnerChangedItemEvent, "cooldown-changedItemEvent");
    }

    public override void UnsubscribeEvents(T itemInstance)
    {
        base.UnsubscribeEvents(itemInstance);
        itemInstance.UnsubscribeCooldownEvents(
            GetLabEvent<TCancellableEventArgs>(itemInstance, CancellableEvent, "cooldown-cancellableEvent"),
            GetLabEvent<TActivationEventArgs>(itemInstance, ActivationEvent, "cooldown-activationEvent")
        );

        LabApi.Events.Handlers.PlayerEvents.ChangedItem -=
            GetLabEvent<PlayerChangedItemEventArgs>(itemInstance, OwnerChangedItemEvent, "cooldown-changedItemEvent");
    }

    private void OwnerChangedItemEvent(PlayerChangedItemEventArgs ev, T itemInstance)
    {
        if (ev.NewItem == null || !itemInstance.Check(ev.NewItem))
            return;
        if (NetworkTime.time >= itemInstance.LastActivation + itemInstance.CooldownSeconds) return;

        CooldownIndicator.StartCooldown(
            ev.Player,
            itemInstance.Serial,
            itemInstance.LastActivation,
            itemInstance.CooldownSeconds);

    }

    private void CancellableEvent(TCancellableEventArgs ev, T itemInstance)
    {
        if (!itemInstance.Check(itemInstance.GetItemSerialFromCancellableEvent(ev)))
            return;

        if (NetworkTime.time >= itemInstance.LastActivation + itemInstance.CooldownSeconds)
            return;

        ev.IsAllowed = false;
    }

    private void ActivationEvent(TActivationEventArgs ev, T itemInstance)
    {
        if (!itemInstance.Check(itemInstance.GetItemSerialFromActivationEvent(ev)))
            return;
        var startTime = itemInstance.LastActivation = NetworkTime.time;

        if (!Item.TryGet(itemInstance.Serial, out var item))
        {
            Logger.Error($"[{GetType().Name}] Failed to get item for ownership check! Skipping cooldown display.");
            return;
        }

        CooldownIndicator.StartCooldown(item.CurrentOwner, item.Serial, startTime, itemInstance.CooldownSeconds);
    }
}