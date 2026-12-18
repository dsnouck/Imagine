namespace Imagine.Scenes;

internal sealed class Painted4(IScene4 scene, Func<Vector4, Color> colors) : IScene4
{
	internal Painted4(IScene4 scene, Color color)
		: this(scene, (Vector4 _) => color)
	{
	}

	internal Painted4(IScene4 scene, Func<Vector4, ColorHsv> colors)
		: this(scene, point => (Color)colors(point))
	{
	}

	internal Painted4(IScene4 scene, ColorHsv color)
		: this(scene, (Color)color)
	{
	}

	public bool Contains(Vector4 point) =>
		scene.Contains(point);

	public List<Intercept4> Intercepts(Line4 ray) =>
		[.. scene.Intercepts(ray)
			.Select(intercept =>
				new Intercept4(
					Distance: intercept.Distance,
					Normal: intercept.Normal,
					Color: colors(ray.At(intercept.Distance))))];
}
