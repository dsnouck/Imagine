namespace Imagine.Models;

public readonly record struct Vector4(float X, float Y, float Z, float W)
{
	public Vector4(Vector3 vector, float w)
		: this(vector.X, vector.Y, vector.Z, w)
	{
	}

	public static explicit operator Vector3(Vector4 value) =>
		new(value.X, value.Y, value.Z);

	public readonly float Dot(Vector4 other) =>
		(X * other.X) + (Y * other.Y) + (Z * other.Z) + (W * other.W);

	public readonly float Length() =>
		float.Sqrt(Dot(this));

	public readonly Vector4 Normalized() =>
		this / Length();

	public static Vector4 operator +(Vector4 left, Vector4 right) =>
		new(left.X + right.X, left.Y + right.Y, left.Z + right.Z, left.W + right.W);

	public static Vector4 operator -(Vector4 left, Vector4 right) =>
		new(left.X - right.X, left.Y - right.Y, left.Z - right.Z, left.W - right.W);

	public static Vector4 operator *(Vector4 left, float right) =>
		new(left.X * right, left.Y * right, left.Z * right, left.W * right);

	public static Vector4 operator /(Vector4 left, float right) =>
		left * (1F / right);
}
