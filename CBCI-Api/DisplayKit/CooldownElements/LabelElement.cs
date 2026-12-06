using DisplayKit.Elements;
using UnityEngine;
using UnityEngine.UIElements;

namespace CustomItemLib.DisplayKit.CooldownElements;

public class LabelElement
{
    public string Content
    {
        set
        {
            if (field == value) return;
            _label.Content = value;
            field = value;
        }
    }

    public bool Visible
    {
        set
        {
            if (field == value) return;
            _label.Display.Display = value ? DisplayStyle.Flex : DisplayStyle.None;
            field = value;
        }
    }

    public readonly DisplayElement Parent;
    private readonly DisplayText _label;

    public LabelElement(DisplayElement parent)
    {
        Parent = parent;
        _label = InitializeComponents();
    }

    private DisplayText InitializeComponents()
    {
        var labelElement = Parent.AddElement();
        labelElement.Flex.Grow = 0f;
        labelElement.Align.AlignItems = Align.Stretch;
        labelElement.Align.JustifyContent = Justify.SpaceBetween;
        labelElement.Align.AlignContent = StyleKeyword.Auto;
        labelElement.Flex.Shrink = 0f;
        labelElement.Spacing.MarginBottom = new Length(4f, LengthUnit.Pixel);
        labelElement.Size.Height = new Length(14f, LengthUnit.Pixel);
        labelElement.Text.Color = new Color(1f, 1f, 1f, 1f);

        var label = labelElement.AddText();
        label.Content = "Label";
        label.Spacing.MarginLeft = 0;
        label.Spacing.PaddingLeft = 0;
        label.Spacing.PaddingTop = new Length(1f, LengthUnit.Pixel);
        label.Spacing.MarginTop = 0;
        label.Spacing.PaddingBottom = new Length(1f, LengthUnit.Pixel);
        label.Spacing.MarginBottom = 0;
        label.Spacing.PaddingRight = 0;
        label.Spacing.MarginRight = 0;
        label.Text.FontSize = new Length(12f, LengthUnit.Pixel);
        label.Display.Display = DisplayStyle.None;

        return label;
    }
}