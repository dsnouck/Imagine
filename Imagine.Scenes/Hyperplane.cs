namespace Imagine.Scenes;

internal sealed class Hyperplane(Vector4 normal) : IScene4
{
	private const float Epsilon = 0.001F;

	public bool Contains(Vector4 point) =>
		point.Dot(normal) <= normal.Dot(normal);

	public List<Intercept4> Intercepts(Line4 ray)
	{
		var normalDotRayDirection = normal.Dot(ray.Direction);

		if (float.Abs(normalDotRayDirection) < Epsilon)
		{
			return [];
		}

		var distance = normal.Dot(normal - ray.Origin) / normalDotRayDirection;

		return
		[
			new(
				distance: distance,
				normal: normal.Normalized()),
		];
	}
}
