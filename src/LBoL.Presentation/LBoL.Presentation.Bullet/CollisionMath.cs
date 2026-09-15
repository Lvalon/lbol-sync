using UnityEngine;

namespace LBoL.Presentation.Bullet;

public static class CollisionMath
{
	public struct TargetBounds
	{
		public bool valid;

		public bool isCircle;

		public Vector2 center;

		public Vector2 halfSize;

		public float radius;

		public static readonly TargetBounds Invalid;

		public static TargetBounds FromCollider(Collider2D col)
		{
			Bounds bounds = col.bounds;
			if (col is CircleCollider2D)
			{
				return new TargetBounds
				{
					valid = true,
					isCircle = true,
					center = bounds.center,
					radius = bounds.extents.x
				};
			}
			return new TargetBounds
			{
				valid = true,
				isCircle = false,
				center = bounds.center,
				halfSize = bounds.extents
			};
		}
	}

	public struct BoxBounds
	{
		public Vector2 center;

		public Vector2 halfSize;
	}

	public static BoxBounds ComputeLaserWorldBounds(Vector2 size, Vector2 offset, Transform laserTransform)
	{
		Vector2 vector = size * 0.5f;
		Vector2 lhs = laserTransform.TransformPoint(offset + new Vector2(0f - vector.x, 0f - vector.y));
		Vector2 rhs = laserTransform.TransformPoint(offset + new Vector2(vector.x, 0f - vector.y));
		Vector2 lhs2 = laserTransform.TransformPoint(offset + new Vector2(0f - vector.x, vector.y));
		Vector2 rhs2 = laserTransform.TransformPoint(offset + new Vector2(vector.x, vector.y));
		Vector2 vector2 = Vector2.Min(Vector2.Min(lhs, rhs), Vector2.Min(lhs2, rhs2));
		Vector2 vector3 = Vector2.Max(Vector2.Max(lhs, rhs), Vector2.Max(lhs2, rhs2));
		return new BoxBounds
		{
			center = (vector2 + vector3) * 0.5f,
			halfSize = (vector3 - vector2) * 0.5f
		};
	}

	public static bool OverlapCircleVsTarget(Vector2 circleWorldPos, float circleRadius, in TargetBounds target)
	{
		if (!target.valid)
		{
			return false;
		}
		if (!target.isCircle)
		{
			return OverlapCircleAABB(circleWorldPos, circleRadius, target.center, target.halfSize);
		}
		return OverlapCircleCircle(circleWorldPos, circleRadius, target.center, target.radius);
	}

	public static bool OverlapBoxVsTarget(in BoxBounds box, in TargetBounds target)
	{
		if (!target.valid)
		{
			return false;
		}
		if (!target.isCircle)
		{
			return OverlapAABBAABB(box.center, box.halfSize, target.center, target.halfSize);
		}
		return OverlapCircleAABB(target.center, target.radius, box.center, box.halfSize);
	}

	private static bool OverlapCircleCircle(Vector2 c1, float r1, Vector2 c2, float r2)
	{
		float num = c1.x - c2.x;
		float num2 = c1.y - c2.y;
		float num3 = r1 + r2;
		return num * num + num2 * num2 < num3 * num3;
	}

	private static bool OverlapCircleAABB(Vector2 circle, float r, Vector2 boxCenter, Vector2 halfSize)
	{
		Vector2 vector = boxCenter - halfSize;
		Vector2 vector2 = boxCenter + halfSize;
		float num = Mathf.Clamp(circle.x, vector.x, vector2.x);
		float num2 = Mathf.Clamp(circle.y, vector.y, vector2.y);
		float num3 = circle.x - num;
		float num4 = circle.y - num2;
		return num3 * num3 + num4 * num4 < r * r;
	}

	private static bool OverlapAABBAABB(Vector2 c1, Vector2 hs1, Vector2 c2, Vector2 hs2)
	{
		float num = Mathf.Abs(c1.x - c2.x);
		float num2 = Mathf.Abs(c1.y - c2.y);
		if (num < hs1.x + hs2.x)
		{
			return num2 < hs1.y + hs2.y;
		}
		return false;
	}
}
