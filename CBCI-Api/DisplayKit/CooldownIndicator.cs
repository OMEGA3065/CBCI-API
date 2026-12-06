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

namespace CustomItemLib.DisplayKit;

public partial class CooldownIndicator : ICanvasReference
{
    private static readonly AnimationColorCurve ColorCurve
        = new(
            AnimationCurve.Linear(0f, 1f, 100f, 0f),
            AnimationCurve.Linear(0f, 0f, 100f, 1f),
            AnimationCurve.Constant(0f, 100f, 0f),
            AnimationCurve.Constant(0f, 100f, 1f)
        );

    private static readonly Dictionary<Player, CanvasHandler<CooldownIndicator>> Handlers = [];

    public DisplayCanvas DisplayCanvas => Canvas;

    public readonly Player Owner;
    private ushort _itemSerial;
    private CoroutineHandle _handle;
    private double _startTime;
    private float _duration;
    private Action _labelUpdate = null;

    private readonly List<string> _cooldownTypes = [];

    public float CooldownPercent
    {
        set
        {
            Bar.Size.Width = Length.Percent(100f - value);
            Bar.Background.Color = ColorCurve.Evaluate(value);
        }
    }

    public CooldownIndicator(Player owner)
    {
        Owner = owner;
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
        if (handler.Reference._itemSerial != ev.OldItem?.Serial) return;

        handler.Reference.ResetLabels();
        handler.Reference.Canvas.Hide(ev.Player.ReferenceHub);

        if (!handler.Reference._handle.IsValid) return;
        Timing.KillCoroutines(handler.Reference._handle);
    }

    public static void StartCooldown(Player owner, ushort itemSerial, double startTime, float duration)
    {
        if (!Handlers.TryGetValue(owner, out var handler))
            Handlers[owner] = handler = new CanvasHandler<CooldownIndicator>(new CooldownIndicator(owner));
        var indicator = handler.Reference;

        if (indicator._handle.IsValid)
        {
            if (indicator._itemSerial == itemSerial
                && indicator._startTime + indicator._duration >= startTime + duration)
            {
                return;
            }
            Timing.KillCoroutines(indicator._handle);
        }

        handler.EffectWithOverride(() =>
        {
            indicator._startTime = startTime;
            indicator._duration = duration;
            indicator._itemSerial = itemSerial;
            indicator._labelUpdate?.Invoke();
            indicator._handle = Timing.RunCoroutine(indicator.CooldownCoroutine());
        });
    }

    private static void AddLabel(CanvasHandler<CooldownIndicator> handler, string type)
    {
        handler.Reference._cooldownTypes.Add(type);
        handler.Reference._labelUpdate =
            () => handler.Reference.TypeLabel.Content = string.Join(", ", handler.Reference._cooldownTypes);
        handler.Effect(handler.Reference._labelUpdate);
    }

    private void ResetLabels()
    {
        _cooldownTypes.Clear();
        _labelUpdate = () => TypeLabel.Content = "";

        if (!Handlers.TryGetValue(Owner, out var handler)) return;
        handler.Effect(_labelUpdate);
    }

    private float GetPercentForDuration()
        => (float)((NetworkTime.time - _startTime) / _duration * 100f);

    private IEnumerator<float> CooldownCoroutine()
    {
        var percent = GetPercentForDuration();
        CooldownPercent = percent;
        Canvas.Show(Owner.ReferenceHub);
        yield return Timing.WaitForOneFrame;

        while (Owner.CurrentItem?.Serial == _itemSerial
               && (percent = GetPercentForDuration()) < 100f)
        {
            CooldownPercent = percent;
            yield return Timing.WaitForOneFrame;
        }

        Canvas.Hide(Owner.ReferenceHub);
    }
}