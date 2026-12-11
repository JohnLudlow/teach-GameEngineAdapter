using JohnLudlow.GameEngineAdapter.Core;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering;
using Stride.Rendering.Materials;
using Stride.Rendering.Materials.ComputeColors;
using Stride.Rendering.ProceduralModels;

// A deliberately restricted mapping seam, not a production render provider.
internal static class SmokeMeshMapper
{
    internal static Entity Map(Game game, in MeshDrawDto dto)
    {
        if (dto.MeshId != "builtin:cube" || dto.Material.ShaderId != "builtin:lambert" || dto.Material.TextureSlots.Count != 0 || dto.Layer != 0)
            throw new NotSupportedException("Smoke supports only builtin cube/lambert, no textures, layer zero.");
        if (dto.Material.Uniforms.Count != 1 || !dto.Material.Uniforms.TryGetValue("DiffuseColor", out var value) || value is not Color4 colour)
            throw new NotSupportedException("Smoke DiffuseColor is a Stride Color4; this is NOT an engine-neutral uniform convention.");

        // Procedural geometry avoids external model assets. Material.New still
        // needs a live graphics device and the shaders compiled during the build.
        var model = new CubeProceduralModel().Generate(game.Services);
        model.Materials.Add(Material.New(game.GraphicsDevice, new MaterialDescriptor
        {
            Attributes =
            {
                Diffuse = new MaterialDiffuseMapFeature(new ComputeColor(colour)),
                DiffuseModel = new MaterialDiffuseLambertModelFeature(),
            },
        }));
        var entity = new Entity(dto.MeshId) { new ModelComponent(model) };
        var t = dto.Transform;
        entity.Transform.Position = new Vector3(t.X, t.Y, t.Z);
        entity.Transform.Scale = new Vector3(t.ScaleX, t.ScaleY, t.ScaleZ);
        // This experiment assumes radians and yaw/pitch/roll; the shared DTO does not specify units/order.
        entity.Transform.Rotation = Quaternion.RotationYawPitchRoll(t.RotationY, t.RotationX, t.RotationZ);
        return entity;
    }
}
