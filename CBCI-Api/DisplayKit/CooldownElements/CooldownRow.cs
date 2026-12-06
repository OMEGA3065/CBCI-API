using DisplayKit.Elements;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using MEC;
using Mirror;

namespace CustomItemLib.DisplayKit.CooldownElements;

internal class CooldownRow
{
    public readonly Player Owner;
    public readonly CanvasHandler<CooldownIndicator> Handler;
    public readonly DisplayElement BarParent;
    public readonly DisplayElement LabelParent;
    public readonly int Index;

    public readonly BarElement Bar;
    public readonly LabelElement Label;

    private CoroutineHandle _handle;
    private double _startTime;
    private float _duration;
    private string _name;

    public bool Active
    {
        get;
        private set
        {
            field = value;
            if (value) return;
            Handler.Reference.OnEnded(this);
        }
    }

    public CooldownRow(CanvasHandler<CooldownIndicator> handler, Player owner, DisplayElement barParent, DisplayElement labelParent, int index)
    {
        Handler = handler;
        Owner = owner;
        BarParent = barParent;
        LabelParent = labelParent;
        Index = index;

        (Bar, Label) = InitializeComponents();
    }

    private (BarElement Bar, LabelElement Label) InitializeComponents() =>
    (
        new BarElement(BarParent),
        new LabelElement(LabelParent)
    );

    public void CopyFrom(CooldownRow source)
    {
        if (!source.Active) return;
        StartCooldown(source._startTime, source._duration, source._name);
        source.Stop();
    }

    public void StartCooldown(double startTime, float duration, string name)
    {
        if (_handle.IsValid)
            Timing.KillCoroutines(_handle);

        Handler.Effect(() =>
        {
            Active = true;
            _startTime = startTime;
            _duration = duration;
            _name = name;
            _handle = Timing.RunCoroutine(CooldownCoroutine());
        });
    }

    public void Stop()
    {
        if (!_handle.IsValid) return;

        Timing.KillCoroutines(_handle);
        Bar.Visible = false;
        Label.Visible = false;
        Active = false;
    }

    private float GetPercentForDuration()
        => (float)((NetworkTime.time - _startTime) / _duration * 100f);

    private IEnumerator<float> CooldownCoroutine()
    {
        var percent = 100f - GetPercentForDuration();
        Bar.PercentFull = percent;
        Bar.Visible = true;
        Label.Visible = true;
        Label.Content = _name;
        yield return Timing.WaitForOneFrame;

        while ((percent = 100f - GetPercentForDuration()) > 0f)
        {
            Bar.PercentFull = percent;
            yield return Timing.WaitForOneFrame;
        }

        Bar.Visible = false;
        Label.Visible = false;
        Active = false;
    }
}