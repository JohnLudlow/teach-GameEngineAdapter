using JohnLudlow.GameEngineAdapter.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// Probe-local example values and mapping: this does not define #65's uniform contract.
static class SingleMaterialExample
{
    public static SpriteDrawDto CreateSprite()
    {
        var material = new MaterialDto("caller-owned-effect",
            new Dictionary<string, object>
            {
                ["DiffuseColor"] = new Vector3(1, 0, 0),
                ["Alpha"] = 0.5f
            }, new[] { 0 });
        // A 1x1 white texture scaled to 32x32 pixels isolates material tint and alpha.
        return new SpriteDrawDto("generated-white",
            new TransformDto(16, 16, 0, 0, 0, 0, 32, 32, 1), material, 0);
    }

    public static void Apply(MaterialDto material, BasicEffect suppliedEffect, Texture2D suppliedTexture)
    {
        // BasicEffect properties, not generic Effect.Parameters dispatch or shader-id lookup.
        if (material.Uniforms.Count != 2 || material.TextureSlots.Count != 1 || material.TextureSlots[0] != 0)
            throw new NotSupportedException("This smoke supports only DiffuseColor, Alpha, and texture slot 0.");
        suppliedEffect.DiffuseColor = (Vector3)material.Uniforms["DiffuseColor"];
        suppliedEffect.Alpha = (float)material.Uniforms["Alpha"];
        suppliedEffect.Texture = suppliedTexture;
    }
}
