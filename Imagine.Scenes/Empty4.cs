namespace Imagine.Scenes;

internal sealed class Empty4 : IScene4
{
	public bool Contains(Vector4 point) =>
		false;

	public List<Intercept4> Intercepts(Line4 ray) =>
		[];
}
