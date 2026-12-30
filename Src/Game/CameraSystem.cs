using System.Numerics;

namespace Vultaik;

public sealed class CameraSystem
{
    public bool TryGetMatrices(World world, float aspectRatio, out Matrix4x4 view, out Matrix4x4 projection)
    {
        foreach (Entity entity in world.Query<TransformComponent, CameraComponent>())
        {
            ref TransformComponent transform = ref world.Get<TransformComponent>(entity);
            ref CameraComponent camera = ref world.Get<CameraComponent>(entity);

            Vector3 position = transform.Position;
            position.X = MathF.Round(position.X);
            position.Y = MathF.Round(position.Y);

            view = Matrix4x4.CreateTranslation(-position);
            projection = Matrix4x4.CreateOrthographicLeftHanded(camera.Size * aspectRatio, camera.Size, camera.NearPlane, camera.FarPlane);

            return true;
        }

        view = Matrix4x4.Identity;
        projection = Matrix4x4.Identity;

        return false;
    }
}