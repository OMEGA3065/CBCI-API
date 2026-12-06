using CustomItemLib.DisplayKit.CooldownElements;
using CustomItemLib.Helpers;
using DisplayKit.Elements;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins.Enums;
using MEC;
using Mirror;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;
using Logger = LabApi.Features.Console.Logger;

namespace CustomItemLib.DisplayKit;

internal partial class CooldownIndicator : ICanvasReference
{
    private static readonly Dictionary<Player, CanvasHandler<CooldownIndicator>> Handlers = [];
    private readonly CanvasHandler<CooldownIndicator> _handler;

    public DisplayCanvas DisplayCanvas => Canvas;

    public readonly Player Owner;
    public ushort ItemSerial { get; private set; }

    public CooldownIndicator(Player owner)
    {
        Owner = owner;
        Canvas = DisplayCanvas.Create();
        _handler = new CanvasHandler<CooldownIndicator>(this);
        InitializeComponent();
        Canvas.Spawn(Owner.ReferenceHub);
    }

    internal static void Init()
    {
        LabApi.Events.Handlers.PlayerEvents.ChangingItem += OnPlayerChangingItem;
    }

    [LabApi.Events.Attributes.EventPriority((LoadPriority)byte.MaxValue)]
    private static void OnPlayerChangingItem(PlayerChangingItemEventArgs ev)
    {
        if (!ev.IsAllowed) return;
        if (!Handlers.TryGetValue(ev.Player, out var handler)) return;
        if (handler.Reference.ItemSerial != ev.OldItem?.Serial) return;

        foreach (var row in handler.Reference.Cooldowns)
            row.Stop();
    }

    public static void StartCooldown(Player owner, ushort itemSerial, double startTime, float duration, string name)
    {
        if (!Handlers.TryGetValue(owner, out var handler))
            Handlers[owner] = handler = new CanvasHandler<CooldownIndicator>(new CooldownIndicator(owner));

        if (itemSerial != owner.CurrentItem?.Serial) return;

        handler.Reference.ItemSerial = itemSerial;
        foreach (var row in handler.Reference.Cooldowns)
        {
            if (row.Active) continue;
            row.StartCooldown(startTime, duration, name);
            return;
        }
        Logger.Error("[CooldownIndicator] Could not add cooldown. No space.");
    }

    public void OnEnded(CooldownRow row)
    {
        if (row.Index + 1 >= RowCount) return;
        row.CopyFrom(Cooldowns[row.Index + 1]);
    }

    public CanvasHandler<CooldownIndicator> AsHandler() => _handler;
}