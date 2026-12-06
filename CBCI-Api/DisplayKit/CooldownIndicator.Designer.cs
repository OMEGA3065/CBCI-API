using UnityEngine;
using UnityEngine.UIElements;
using DisplayKit.Elements;

namespace CustomItemLib.DisplayKit;

public partial class CooldownIndicator
{
    public DisplayCanvas Canvas;
    private DisplayElement Element0;
    public DisplayElement Bar;
    public DisplayText TypeLabel;

    private void InitializeComponent()
    {
        // Canvas
        Canvas = DisplayCanvas.Create();
        Canvas.Flex.Grow = 1f;
        Canvas.Align.JustifyContent = Justify.Center;
        Canvas.Align.AlignItems = Align.Center;
        Canvas.Align.AlignSelf = Align.Center;
        Canvas.Size.MinWidth = new Length(100f, LengthUnit.Percent);

        // Element0
        Element0 = Canvas.AddElement();
        Element0.Flex.Grow = 0f;
        Element0.Flex.Shrink = 1f;
        Element0.Size.MinWidth = new Length(5f, LengthUnit.Percent);
        Element0.Size.MinHeight = StyleKeyword.Auto;
        Element0.Size.Width = StyleKeyword.Auto;
        Element0.Align.AlignItems = Align.Stretch;
        Element0.Align.JustifyContent = Justify.FlexStart;
        Element0.Position.Position = Position.Absolute;
        Element0.Transform.Translate = new Translate(0, new Length(33f, LengthUnit.Pixel), 0f);
        Element0.Flex.Direction = FlexDirection.Column;
        Element0.Size.Height = StyleKeyword.Auto;
        Element0.Position.Top = new Length(535f, LengthUnit.Pixel);

        // Bar
        Bar = Element0.AddElement();
        Bar.Flex.Grow = 0f;
        Bar.Background.Color = new Color(1f, 0f, 0f, 1f);
        Bar.Size.Width = new Length(100f, LengthUnit.Percent);
        Bar.Size.Height = new Length(11f, LengthUnit.Pixel);
        Bar.Size.MinHeight = new Length(1f, LengthUnit.Percent);

        // TypeLabel
        TypeLabel = Element0.AddText();
        TypeLabel.Content = "";
        TypeLabel.Text.FontSize = new Length(16f, LengthUnit.Pixel);
        TypeLabel.Text.Wrap = WhiteSpace.Normal;
        TypeLabel.Text.Overflow = TextOverflow.Ellipsis;
        TypeLabel.Text.Align = TextAnchor.UpperCenter;
        TypeLabel.Text.Color = new Color(1f, 1f, 1f, 1f);
        TypeLabel.Text.FontStyle = FontStyle.Bold;
    }
}
