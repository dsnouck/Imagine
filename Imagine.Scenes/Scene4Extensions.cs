namespace Imagine.Scenes;

public static class Scene4Extensions
{
	extension(IScene4 source)
	{
		public IScene4 IntersectedWith(IScene4 scene) =>
			new Intersection4(source, scene);

		public IScene4 Painted(Func<Vector4, Color> colors) =>
			new Painted4(source, colors);

		public IScene4 Painted(Color color) =>
			new Painted4(source, color);

		public IScene4 Painted(Func<Vector4, ColorHsv> colors) =>
			new Painted4(source, colors);

		public IScene4 Painted(ColorHsv color) =>
			new Painted4(source, color);
	}
}
