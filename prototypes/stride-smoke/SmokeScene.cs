using JohnLudlow.GameEngineAdapter.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering.Compositing;
using Stride.Rendering.Lights;

// Owns scene composition, not the engine loop or portable rendering policy.
internal static class SmokeScene
{
    internal static Scene Create(Game game)
    {
        game.Window.Title = "Stride net10 smoke - DTO cube";
        // A compositor selects the camera and rendering passes; without it the
        // entity graph alone does not produce an image. Post effects stay off.
        var compositor = GraphicsCompositorHelper.CreateDefault(enablePostEffects: false, clearColor: Color.CornflowerBlue);
        game.SceneSystem.GraphicsCompositor = compositor;
        var scene = game.SceneSystem.SceneInstance.RootScene;
        var descriptor = new CameraDescriptor(ProjectionType.Perspective, 45, 10, 16f / 9, 0.1f, 100);
        scene.Entities.Add(CreateCamera(descriptor, compositor));
        // Ambient-only illumination deliberately produces equally coloured faces.
        scene.Entities.Add(new Entity("Ambient") { new LightComponent { Intensity = 1, Type = new LightAmbient() } });
        var dto = new MeshDrawDto("builtin:cube", new TransformDto(0, 0, 0, 0, 0, 0, 2, 2, 2),
            new MaterialDto("builtin:lambert", new Dictionary<string, object> { ["DiffuseColor"] = new Color4(0.2f, 0.8f, 0.4f, 1) }, Array.Empty<int>()), 0);
        scene.Entities.Add(SmokeMeshMapper.Map(game, dto));
        return scene;
    }

    private static Entity CreateCamera(CameraDescriptor descriptor, GraphicsCompositor compositor)
    {
        var camera = new Entity("Camera")
        {
            new CameraComponent
            {
                Slot = compositor.Cameras[0].ToSlotId(),
                VerticalFieldOfView = descriptor.FieldOfViewDegrees,
                NearClipPlane = descriptor.NearPlane,
                FarClipPlane = descriptor.FarPlane,
                UseCustomAspectRatio = true,
                AspectRatio = descriptor.AspectRatio,
            },
        };
        // Camera pose is host-owned: CameraDescriptor contains no pose/view matrix.
        camera.Transform.Position = new Vector3(6, 6, 6);
        camera.Transform.Rotation = Quaternion.RotationYawPitchRoll(MathUtil.DegreesToRadians(45), MathUtil.DegreesToRadians(-30), 0);
        return camera;
    }
}
