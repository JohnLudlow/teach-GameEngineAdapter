using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// Keep expected geometry independent of the draw DTO so a wrong transform fails the check.
static class SingleMaterialPixelCheck
{
    public static void Verify(RenderTarget2D target)
    {
        var pixels = new Color[64 * 64];
        target.GetData(pixels);
        // Black outside; half-red over opaque black inside. Allow one red-channel rounding step.
        for (var y = 0; y < 64; y++)
            for (var x = 0; x < 64; x++)
            {
                var actual = pixels[y * 64 + x];
                var red = x >= 16 && x < 48 && y >= 16 && y < 48 ? 128 : 0;
                if (Math.Abs(actual.R - red) > 1 || actual.G != 0 || actual.B != 0 || actual.A != 255)
                    throw new InvalidOperationException($"Pixel ({x},{y}): expected ({red},0,0,255), actual {actual}");
            }
    }
}
