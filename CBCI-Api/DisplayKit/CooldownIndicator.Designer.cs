using CustomItemLib.DisplayKit.CooldownElements;
using UnityEngine;
using UnityEngine.UIElements;
using DisplayKit.Elements;

namespace CustomItemLib.DisplayKit;

internal partial class CooldownIndicator
{
    public const int RowCount = 8;

    public DisplayCanvas Canvas;
    private DisplayElement Element0;
    private DisplayElement Element1;
    private DisplayElement Element2;
    private DisplayElement Element3;
    private DisplayElement test;
    private DisplayElement test2;

    internal CooldownRow[] Cooldowns = new CooldownRow[RowCount];

    private void InitializeComponent()
    {
        // Canvas
        Canvas.Flex.Grow = 1f;
        Canvas.Align.JustifyContent = Justify.FlexStart;
        Canvas.Align.AlignItems = Align.Center;
        Canvas.Align.AlignSelf = Align.Center;
        Canvas.Size.MinWidth = new Length(100f, LengthUnit.Percent);

        // Element0
        Element0 = Canvas.AddElement();
        Element0.Flex.Grow = 0f;
        Element0.Size.Height = new Length(50f, LengthUnit.Percent);
        Element0.Flex.Shrink = 0f;
        Element0.Spacing.MarginBottom = new Length(35f, LengthUnit.Pixel);

        // Element1
        Element1 = Canvas.AddElement();
        Element1.Flex.Grow = 0f;
        Element1.Size.Width = new Length(100f, LengthUnit.Percent);
        Element1.Align.AlignContent = Align.Center;
        Element1.Flex.Direction = FlexDirection.Row;
        Element1.Align.JustifyContent = Justify.FlexStart;
        Element1.Align.AlignItems = Align.Stretch;

        // Element2
        Element2 = Element1.AddElement();
        Element2.Flex.Grow = 1f;
        Element2.Flex.Direction = FlexDirection.Row;
        Element2.Align.JustifyContent = Justify.FlexEnd;
        Element2.Flex.Shrink = 0f;

        // test
        test = Element2.AddElement();
        test.Flex.Grow = 0f;
        test.Flex.Shrink = 0f;
        test.Align.AlignItems = Align.Stretch;
        test.Align.JustifyContent = Justify.FlexStart;
        test.Position.Position = Position.Relative;
        test.Flex.Direction = FlexDirection.Column;
        test.Size.Width = new Length(17f, LengthUnit.Percent);

        // Element3
        Element3 = Element1.AddElement();
        Element3.Flex.Grow = 1f;
        Element3.Flex.Direction = FlexDirection.Row;
        Element3.Flex.Shrink = 1f;
        Element3.Display.Display = DisplayStyle.Flex;

        // test2
        test2 = Element3.AddElement();
        test2.Flex.Grow = 0f;
        test2.Flex.Shrink = 0f;
        test2.Size.MinWidth = new Length(5f, LengthUnit.Percent);
        test2.Size.MinHeight = StyleKeyword.Auto;
        test2.Size.Width = StyleKeyword.Auto;
        test2.Align.AlignItems = Align.Stretch;
        test2.Align.JustifyContent = Justify.FlexStart;
        test2.Position.Position = Position.Relative;
        test2.Flex.Direction = FlexDirection.Column;
        test2.Size.Height = new Length(50f, LengthUnit.Percent);
        test2.Display.Display = DisplayStyle.Flex;
        test2.Spacing.MarginLeft = new Length(12f, LengthUnit.Pixel);

        for (int i = 0; i < RowCount; i++)
            Cooldowns[i] = new CooldownRow(
                _handler, Owner, test, test2, i
            );

    }
}
