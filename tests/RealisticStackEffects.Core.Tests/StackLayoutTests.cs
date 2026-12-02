using RealisticStackEffects.Core;

namespace RealisticStackEffects.Core.Tests;

/// <summary>An engine's stacks from where its smoke systems emit (<see cref="StackLayout"/>; tracker #117).</summary>
public class StackLayoutTests
{
    [Fact]
    public void TheFef3sSystemsMakeTwoStacks()
    {
        // As the probe read its prefab: smoke and thick smoke at each stack, a metre apart.
        var points = new[] { (0f, 4.5f, 7.04f), (0f, 4.5f, 6.03f), (0f, 4.5f, 7.04f), (0f, 4.5f, 6.03f) };
        Assert.Equal(new[] { 0, 1, 0, 1 }, StackLayout.Group(points));
        Assert.Equal(2, StackLayout.Count(points));
        Assert.Equal(0.5f, StackLayout.Share(2));
    }

    [Fact]
    public void OneStacksSystemsAreOneStack()
    {
        var points = new[] { (0f, 3.6f, 9.8f), (0f, 3.6f, 9.8f), (0.05f, 3.62f, 9.85f) };
        Assert.Equal(1, StackLayout.Count(points));
        Assert.Equal(1f, StackLayout.Share(1));
        Assert.Equal(0, StackLayout.Count(new (float, float, float)[0]));
    }

    [Fact]
    public void PastTheMostTheRestJoinTheNearest()
    {
        var points = new[] { (0f, 4f, 0f), (0f, 4f, 1f), (0f, 4f, 2f), (0f, 4f, 3f), (0f, 4f, 3.6f) };
        var stacks = StackLayout.Group(points);
        Assert.Equal(StackLayout.MostStacks, StackLayout.Count(points));
        Assert.Equal(3, stacks[4]);
    }

    [Fact]
    public void TheMakersPlacesAreKeptOnlyWhenUsable()
    {
        var two = new StackGeometryHint { Emitters = new[] { 0f, 4.5f, 7f, 0f, 4.5f, 6f } }.Sanitize();
        Assert.True(two.HasEmitters);
        Assert.False(two.HasAny);
        Assert.False(new StackGeometryHint { Emitters = new[] { 0f, 4.5f, 7f } }.Sanitize().HasEmitters);
        Assert.False(new StackGeometryHint { Emitters = new[] { 0f, 4.5f, 7f, 0f, float.NaN, 6f } }.Sanitize().HasEmitters);
        Assert.False(new StackGeometryHint { Emitters = new[] { 0f, 4.5f, 7f, 0f, 4.5f } }.Sanitize().HasEmitters);
        Assert.False(new StackGeometryHint { Emitters = new[] { 0f, 4.5f, 70f, 0f, 4.5f, 6f } }.Sanitize().HasEmitters);
    }
}
