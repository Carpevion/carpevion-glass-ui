using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using Balu.LiquidGlass;

public class GlassGraphicTests
{
    private GameObject go;
    private Image image;
    private GlassGraphic glass;
    [SetUp] public void Setup()
    {
        go = new GameObject("Glass test", typeof(RectTransform), typeof(Image));
        image = go.GetComponent<Image>();
        glass = go.AddComponent<GlassGraphic>();
    }
    [TearDown] public void Cleanup() => Object.DestroyImmediate(go);
    [Test] public void ParametersAreClamped()
    {
        glass.Intensity = 5; glass.BlurRadius = -1; glass.Refraction = 1;
        glass.Frost = -2; glass.RimStrength = 4; glass.CornerRadius = 200; glass.EdgeSoftness = 0;
        Assert.AreEqual(1f, glass.Intensity); Assert.AreEqual(0f, glass.BlurRadius);
        Assert.AreEqual(.08f, glass.Refraction); Assert.AreEqual(0f, glass.Frost);
        Assert.AreEqual(2f, glass.RimStrength); Assert.AreEqual(128f, glass.CornerRadius);
        Assert.AreEqual(.1f, glass.EdgeSoftness);
    }
    [Test] public void ApplyPreservesGraphicColor()
    {
        image.color = Color.red; glass.Apply(); Assert.AreEqual(Color.red, image.color);
    }
    [Test] public void DisableRestoresMaterial()
    {
        glass.Apply(); var active = image.material;
        Assert.AreEqual("Balu/LiquidGlass/UI", active.shader.name);
        glass.enabled = false;
        Assert.AreNotSame(active, image.material);
        glass.enabled = true; glass.Apply();
        Assert.AreEqual("Balu/LiquidGlass/UI", image.material.shader.name);
    }
}
