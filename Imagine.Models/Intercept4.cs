namespace Imagine.Models;

public readonly record struct Intercept4(
	float Distance,
	Vector4 Normal,
	Color Color)
{
	public Intercept4(float distance, Vector4 normal)
		: this(
			  Distance: distance,
			  Normal: normal,
			  Color: Color.White)
	{
	}
}
