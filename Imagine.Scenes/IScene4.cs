namespace Imagine.Scenes;

public interface IScene4
{
	bool Contains(Vector4 point);

	List<Intercept4> Intercepts(Line4 ray);
}
