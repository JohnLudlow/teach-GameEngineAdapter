using JohnLudlow.GameEngineAdapter.Core;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

// Owns the graphics resources and the one-draw smoke lifecycle, not a production provider.
sealed class MaterialSmoke : Game
{
    private SpriteBatch batch = null!;
    private Texture2D texture = null!;
    private BasicEffect effect = null!;
    private RenderTarget2D target = null!;
    public bool Verified { get; private set; }

    public MaterialSmoke()
    {
        _ = new GraphicsDeviceManager(this)
        {
            PreferredBackBufferWidth = 256,
            PreferredBackBufferHeight = 192,
            SynchronizeWithVerticalRetrace = false
        };
        Window.Title = "MonoGame: isolated single-material smoke";
    }

    protected override void LoadContent()
    {
        batch = new SpriteBatch(GraphicsDevice);
        texture = new Texture2D(GraphicsDevice, 1, 1);
        texture.SetData(new[] { Color.White });
        target = new RenderTarget2D(GraphicsDevice, 64, 64, false,
            SurfaceFormat.Color, DepthFormat.None);
        // The caller owns this already-loaded effect. No reserved ShaderId or shader lookup.
        effect = new BasicEffect(GraphicsDevice)
        {
            World = Matrix.Identity,
            View = Matrix.Identity,
            Projection = Matrix.CreateOrthographicOffCenter(0, 64, 64, 0, 0, 1),
            LightingEnabled = false,
            FogEnabled = false,
            VertexColorEnabled = true,
            TextureEnabled = true,
            Texture = texture
        };
        Console.WriteLine($"MonoGame assembly: {typeof(Game).Assembly.FullName}");
        Console.WriteLine($"Graphics profile: {GraphicsDevice.GraphicsProfile}");
    }

    protected override void Draw(GameTime gameTime)
    {
        var sprite = SingleMaterialExample.CreateSprite();
        RenderSpriteToTarget(sprite);
        SingleMaterialPixelCheck.Verify(target);
        SaveRenderTarget();
        PresentRenderTarget();
        Verified = true;
        Console.WriteLine("PASS SingleMaterial_TextureTransformColorAlpha: all 4096 pixels verified; artifacts/single-material.png");
        // Intentional: finish after the first verified draw, not after a timer or user input.
        Exit();
    }

    private void RenderSpriteToTarget(SpriteDrawDto sprite)
    {
        GraphicsDevice.SetRenderTarget(target);
        GraphicsDevice.Clear(Color.Black);
        SingleMaterialExample.Apply(sprite.Material, effect, texture);
        // One effect for this entire Begin/End block. No multi-material batching decision here.
        batch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend,
            SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, effect);
        batch.Draw(texture, new Vector2(sprite.Transform.X, sprite.Transform.Y), null,
            Color.White, sprite.Transform.RotationZ, Vector2.Zero,
            new Vector2(sprite.Transform.ScaleX, sprite.Transform.ScaleY), SpriteEffects.None, 0);
        batch.End();
        // Unbind before CPU readback and before using the target as a display texture.
        GraphicsDevice.SetRenderTarget(null);
    }

    private void SaveRenderTarget()
    {
        Directory.CreateDirectory("artifacts");
        using (var image = File.Create("artifacts/single-material.png"))
            target.SaveAsPng(image, 64, 64);
    }

    private void PresentRenderTarget()
    {
        GraphicsDevice.Clear(Color.Black);
        batch.Begin(samplerState: SamplerState.PointClamp);
        batch.Draw(target, new Rectangle(0, 0, 256, 192), Color.White);
        batch.End();
    }

    protected override void UnloadContent()
    {
        target.Dispose();
        effect.Dispose();
        texture.Dispose();
        batch.Dispose();
    }
}
