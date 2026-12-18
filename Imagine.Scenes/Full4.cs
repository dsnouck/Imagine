namespace Imagine.Scenes;

internal sealed class Full4 : IScene4
{
	public bool Contains(Vector4 point) =>
		true;

	public List<Intercept4> Intercepts(Line4 ray) =>
		[];
}
