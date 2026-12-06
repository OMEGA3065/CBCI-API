using DisplayKit.Elements;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace CustomItemLib.DisplayKit.CooldownElements;

public class BarElement
{
    private static readonly AnimationColorCurve ColorCurve
        = new(
            AnimationCurve.Linear(0f, 0f, 100f, 1f),
            AnimationCurve.Linear(0f, 1f, 100f, 0f),
            AnimationCurve.Constant(0f, 100f, 0f),
            AnimationCurve.Constant(0f, 100f, 1f)
        );

    public float PercentFull
    {
        set
        {
            if (Mathf.Approximately(field, value)) return;
            _bar.Size.Width = Length.Percent(value);
            _bar.Background.Color = ColorCurve.Evaluate(value);
            field = value;
        }
    }

    public bool Visible
    {
        set
        {
            if (field == value) return;
            _bar.Display.Display = value ? DisplayStyle.Flex : DisplayStyle.None;
            field = value;
        }
    }

    public readonly DisplayElement Parent;
    private readonly DisplayElement _bar;

    public BarElement(DisplayElement parent)
    {
        Parent = parent;
        _bar = InitializeComponents();
    }

    private DisplayElement InitializeComponents()
    {
        var barElement = Parent.AddElement();
        barElement.Flex.Grow = 0f;
        barElement.Align.AlignItems = Align.Stretch;
        barElement.Align.JustifyContent = Justify.SpaceBetween;
        barElement.Align.AlignContent = StyleKeyword.Auto;
        barElement.Flex.Shrink = 0f;
        barElement.Spacing.MarginBottom = new Length(4f, LengthUnit.Pixel);
        barElement.Size.Height = new Length(14f, LengthUnit.Pixel);

        var bar = barElement.AddElement();
        bar.Flex.Grow = 0f;
        bar.Background.Color = new Color(1f, 0f, 0f, 1f);
        bar.Size.Height = new Length(100f, LengthUnit.Percent);
        bar.Display.Display = DisplayStyle.None;

        return bar;
    }
}