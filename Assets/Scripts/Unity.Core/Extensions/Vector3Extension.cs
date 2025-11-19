using UnityEngine;

public static class Vector3Extension
{
	public static Vector3 RotateAround(this Vector3 point, Vector3 pivot, Vector3 axis, float angle)
	{
		Vector3 result = point;

		Vector3 vector3 = Quaternion.AngleAxis(angle, axis) * (result - pivot);
		result = pivot + vector3;
		return result;
	}


	public static Vector2 ToVector2(this Vector3 vector3)
	{
		return new Vector2(vector3.x, vector3.z);
	}

	public static Vector3 ToVector3(this Vector2 vector2)
	{
		return new Vector3(vector2.x,0, vector2.y);
	}

	public static Vector2 PerpendicularClockwise(this Vector2 vector2)
	{
		return new Vector2(vector2.y, -vector2.x);
	}

	public static Vector2 PerpendicularCounterClockwise(this Vector2 vector2)
	{
		return new Vector2(-vector2.y, vector2.x);
	}

	public static Vector2 Rotate(this Vector2 v, float degrees)
	{
		float radians = degrees * Mathf.Deg2Rad;
		float sin = Mathf.Sin(radians);
		float cos = Mathf.Cos(radians);

		float tx = v.x;
		float ty = v.y;

		return new Vector2(cos * tx - sin * ty, sin * tx + cos * ty);
	}
}
