using UnityEngine;
using UnityEngine.UIElements;
using DisplayKit.Elements;

namespace CustomItemLib.DisplayKit;

public partial class CooldownIndicator
{
    public DisplayCanvas Canvas;
    public DisplayElement Crosshair;
    public DisplayElement Crosshair1;
    public DisplayElement Crosshair2;
    public DisplayElement Crosshair3;
    public DisplayElement Crosshair4;
    private DisplayElement Element0;
    public DisplayElement Bar;

    private void InitializeComponent()
    {
        // Canvas
        Canvas = DisplayCanvas.Create();
        Canvas.Flex.Grow = 1f;
        Canvas.Align.JustifyContent = Justify.Center;
        Canvas.Align.AlignItems = Align.Center;
        Canvas.Align.AlignSelf = Align.Center;
        Canvas.Size.MinWidth = new Length(100f, LengthUnit.Percent);

        // Crosshair
        Crosshair = Canvas.AddElement();
        Crosshair.Flex.Grow = 0f;
        Crosshair.Size.MinWidth = new Length(5f, LengthUnit.Percent);
        Crosshair.Size.MinHeight = new Length(7f, LengthUnit.Percent);
        Crosshair.Position.Position = Position.Absolute;
        Crosshair.Align.AlignItems = Align.Center;
        Crosshair.Align.JustifyContent = Justify.Center;
        Crosshair.Display.Display = StyleKeyword.None;

        // Crosshair1
        Crosshair1 = Crosshair.AddElement();
        Crosshair1.Flex.Grow = 0f;
        Crosshair1.Flex.Shrink = 0f;
        Crosshair1.Background.Color = new Color(0f, 0.109804f, 1f, 1f);
        Crosshair1.Size.Width = new Length(25f, LengthUnit.Pixel);
        Crosshair1.Size.Height = new Length(25f, LengthUnit.Pixel);
        Crosshair1.Position.Position = Position.Absolute;

        // Crosshair2
        Crosshair2 = Crosshair.AddElement();
        Crosshair2.Flex.Grow = 0f;
        Crosshair2.Flex.Shrink = 0f;
        Crosshair2.Background.Color = new Color(0f, 0.109804f, 1f, 1f);
        Crosshair2.Size.Width = new Length(25f, LengthUnit.Pixel);
        Crosshair2.Size.Height = new Length(25f, LengthUnit.Pixel);
        Crosshair2.Position.Position = Position.Absolute;
        Crosshair2.Transform.Rotate = new UnityEngine.UIElements.Rotate(new Angle(22.5f, AngleUnit.Degree));

        // Crosshair3
        Crosshair3 = Crosshair.AddElement();
        Crosshair3.Flex.Grow = 0f;
        Crosshair3.Flex.Shrink = 0f;
        Crosshair3.Background.Color = new Color(0f, 0.109804f, 1f, 1f);
        Crosshair3.Size.Width = new Length(25f, LengthUnit.Pixel);
        Crosshair3.Size.Height = new Length(25f, LengthUnit.Pixel);
        Crosshair3.Position.Position = Position.Absolute;
        Crosshair3.Transform.Rotate = new UnityEngine.UIElements.Rotate(new Angle(45f, AngleUnit.Degree));

        // Crosshair4
        Crosshair4 = Crosshair.AddElement();
        Crosshair4.Flex.Grow = 0f;
        Crosshair4.Flex.Shrink = 0f;
        Crosshair4.Background.Color = new Color(0f, 0.109804f, 1f, 1f);
        Crosshair4.Size.Width = new Length(25f, LengthUnit.Pixel);
        Crosshair4.Size.Height = new Length(25f, LengthUnit.Pixel);
        Crosshair4.Position.Position = Position.Absolute;
        Crosshair4.Transform.Rotate = new UnityEngine.UIElements.Rotate(new Angle(67.5f, AngleUnit.Degree));

        // Element0
        Element0 = Canvas.AddElement();
        Element0.Flex.Grow = 0f;
        Element0.Flex.Shrink = 1f;
        Element0.Size.MinWidth = new Length(5f, LengthUnit.Percent);
        Element0.Size.MinHeight = new Length(1f, LengthUnit.Percent);
        Element0.Size.Width = StyleKeyword.Auto;
        Element0.Align.AlignItems = Align.Stretch;
        Element0.Align.JustifyContent = Justify.FlexStart;
        Element0.Position.Position = Position.Absolute;
        Element0.Transform.Translate = new Translate(0, new Length(300f, LengthUnit.Percent), 0f);
        Element0.Flex.Direction = FlexDirection.Row;
        Element0.Size.Height = new Length(11f, LengthUnit.Pixel);
        Element0.Position.Top = new Length(535f, LengthUnit.Pixel);

        // Bar
        Bar = Element0.AddElement();
        Bar.Flex.Grow = 0f;
        Bar.Background.Color = new Color(1f, 0f, 0f, 1f);
        Bar.Size.Width = new Length(100f, LengthUnit.Percent);
        // Not found background-size: 100% 100%
    }
}
