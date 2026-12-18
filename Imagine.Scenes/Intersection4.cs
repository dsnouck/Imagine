namespace Imagine.Scenes;

internal sealed class Intersection4(IScene4 scene, IScene4 otherScene) : IScene4
{
	public bool Contains(Vector4 point) =>
		scene.Contains(point) && otherScene.Contains(point);

	public List<Intercept4> Intercepts(Line4 ray)
	{
		var allIntercepts = new List<Intercept4>();

		var sceneIntercepts = scene.Intercepts(ray);
		foreach (var intercept in sceneIntercepts)
		{
			var point = ray.At(intercept.Distance);
			if (otherScene.Contains(point))
			{
				allIntercepts.Add(intercept);
			}
		}

		var otherSceneIntercepts = otherScene.Intercepts(ray);
		foreach (var intercept in otherSceneIntercepts)
		{
			var point = ray.At(intercept.Distance);
			if (scene.Contains(point))
			{
				allIntercepts.Add(intercept);
			}
		}

		return allIntercepts;
	}
}
