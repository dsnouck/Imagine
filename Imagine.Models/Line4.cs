namespace Imagine.Models;

public readonly record struct Line4(Vector4 Origin, Vector4 Direction)
{
	public Vector4 At(float distance) =>
		Origin + (Direction * distance);
}
