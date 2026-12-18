namespace Imagine.Scenes;

public static class Scene4
{
	// TODO: Remove unused constants.
	public static readonly float Phi = (1F + float.Sqrt(5F)) / 2F;
	public static readonly float Xi = float.Sqrt(3F - Phi);
	public static readonly float CubeCircumradius = float.Sqrt(3F);
	public static readonly float CubeInradius = 1F;
	public static readonly float CubeMidradius = float.Sqrt(2F);
	public static readonly float DodecahedronCircumradius = float.Sqrt(3F) * Phi;
	public static readonly float DodecahedronInradius = Phi * Phi / Xi;
	public static readonly float DodecahedronMidradius = Phi * Phi;
	public static readonly float IcosahedronCircumradius = Xi * Phi;
	public static readonly float IcosahedronInradius = Phi * Phi / float.Sqrt(3F);
	public static readonly float IcosahedronMidradius = Phi;
	public static readonly float OctahedronCircumradius = float.Sqrt(2F);
	public static readonly float OctahedronInradius = float.Sqrt(2F / 3F);
	public static readonly float OctahedronMidradius = 1F;
	public static readonly float TetrahedronCircumradius = float.Sqrt(3F / 2F);
	public static readonly float TetrahedronInradius = 1F / float.Sqrt(6F);
	public static readonly float TetrahedronMidradius = 1F / float.Sqrt(2F);

	private static readonly ColorHsv ConeColor = new(11F / 12F, 1F, 1F);
	private static readonly ColorHsv CubeFaceDownColor = new(2F / 12F, 1F, 1F);
	private static readonly ColorHsv CubeVertexDownColor = new(4F / 12F, 1F, 1F);
	private static readonly ColorHsv CylinderColor = new(10F / 12F, 1F, 1F);
	private static readonly ColorHsv DodecahedronFaceDownColor = new(6F / 12F, 1F, 1F);
	private static readonly ColorHsv DodecahedronVertexDownColor = new(8F / 12F, 1F, 1F);
	private static readonly ColorHsv IcosahedronFaceDownColor = new(9F / 12F, 1F, 1F);
	private static readonly ColorHsv IcosahedronVertexDownColor = new(7F / 12F, 1F, 1F);
	private static readonly ColorHsv OctahedronFaceDownColor = new(5F / 12F, 1F, 1F);
	private static readonly ColorHsv OctahedronVertexDownColor = new(3F / 12F, 1F, 1F);
	private static readonly ColorHsv TetrahedronFaceDownColor = new(0F / 12F, 1F, 1F);
	private static readonly ColorHsv TetrahedronVertexDownColor = new(1F / 12F, 1F, 1F);

	public static IScene4 CubeFaceDownWithCircumradius(float circumradius) =>
		CubeFaceDownWithInradius(circumradius * CubeInradius / CubeCircumradius);

	public static IScene4 CubeFaceDownWithInradius(float inradius)
	{
		var theta0 = 0F;
		var theta1 = float.Pi / 2F;
		var theta2 = float.Pi;

		var deltaPhi = float.Pi / 2F;

		return Polyhedron(
			new Vector3Spherical(inradius, 0F, theta0),
			new Vector3Spherical(inradius, 0F * deltaPhi, theta1),
			new Vector3Spherical(inradius, 1F * deltaPhi, theta1),
			new Vector3Spherical(inradius, 2F * deltaPhi, theta1),
			new Vector3Spherical(inradius, 3F * deltaPhi, theta1),
			new Vector3Spherical(inradius, 0F, theta2))
			.Painted(CubeFaceDownColor);
	}

	public static IScene4 CubeFaceDownWithMidradius(float midradius) =>
		CubeFaceDownWithInradius(midradius * CubeInradius / CubeMidradius);

	public static IScene4 Empty() =>
		new Empty4();

	public static IScene4 Full() =>
		new Full4();

	public static IScene4 Intersection(params List<IScene4> scenes) =>
		scenes.Aggregate(Full(), (scene, otherScene) => scene.IntersectedWith(otherScene));

	public static IScene4 Hyperplane(Vector4 normal) =>
		new Hyperplane(normal);

	public static IScene4 PlaneThroughOrigin(Vector4 normal) =>
		Hyperplane(normal).Translated(-normal);

	public static IScene4 Polyhedron(params List<Vector4> faces) =>
		Intersection([.. faces.Select(Hyperplane)]);

	public static IScene4 Union(params List<IScene4> scenes) =>
		scenes.Aggregate(Empty(), (scene, otherScene) => scene.UnitedWith(otherScene));
}
