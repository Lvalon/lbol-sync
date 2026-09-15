using System;
using UnityEngine;

namespace LBoL.Presentation.UI;

[ExecuteAlways]
public sealed class TooltipPositioner : MonoBehaviour
{
	private struct PlaceResult
	{
		public bool Fit;

		public Vector2 Position;
	}

	private RectTransform _parentRectTrans;

	private readonly Vector3[] _corners = new Vector3[4];

	public RectTransform TargetTransform { get; set; }

	public TooltipPosition[] TooltipPositions { get; set; }

	public Vector2 TooltipSize { get; set; }

	public float Gap { get; set; }

	private Vector2 GetAlignedPositionX(TooltipAlignment alignment, bool top)
	{
		if (top)
		{
			float y = (_corners[1].y + _corners[2].y) / 2f + TooltipSize.y / 2f + Gap;
			return alignment switch
			{
				TooltipAlignment.Min => new Vector2(_corners[1].x + TooltipSize.x / 2f, y), 
				TooltipAlignment.Center => new Vector2((_corners[1].x + _corners[2].x) / 2f, y), 
				TooltipAlignment.Max => new Vector2(_corners[2].x - TooltipSize.x / 2f, y), 
				_ => throw new ArgumentOutOfRangeException("alignment", alignment, null), 
			};
		}
		float y2 = (_corners[0].y + _corners[3].y) / 2f - TooltipSize.y / 2f - Gap;
		return alignment switch
		{
			TooltipAlignment.Min => new Vector2(_corners[0].x + TooltipSize.x / 2f, y2), 
			TooltipAlignment.Center => new Vector2((_corners[0].x + _corners[3].x) / 2f, y2), 
			TooltipAlignment.Max => new Vector2(_corners[3].x - TooltipSize.x / 2f, y2), 
			_ => throw new ArgumentOutOfRangeException("alignment", alignment, null), 
		};
	}

	private Vector2 GetAlignedPositionY(TooltipAlignment alignment, bool left)
	{
		if (left)
		{
			float x = (_corners[0].x + _corners[1].x) / 2f - TooltipSize.x / 2f - Gap;
			return alignment switch
			{
				TooltipAlignment.Min => new Vector2(x, _corners[0].y + TooltipSize.y / 2f), 
				TooltipAlignment.Center => new Vector2(x, (_corners[0].y + _corners[1].y) / 2f), 
				TooltipAlignment.Max => new Vector2(x, _corners[1].y - TooltipSize.y / 2f), 
				_ => throw new ArgumentOutOfRangeException("alignment", alignment, null), 
			};
		}
		float x2 = (_corners[2].x + _corners[3].x) / 2f + TooltipSize.x / 2f + Gap;
		return alignment switch
		{
			TooltipAlignment.Min => new Vector2(x2, _corners[3].y + TooltipSize.y / 2f), 
			TooltipAlignment.Center => new Vector2(x2, (_corners[3].y + _corners[2].y) / 2f), 
			TooltipAlignment.Max => new Vector2(x2, _corners[2].y - TooltipSize.y / 2f), 
			_ => throw new ArgumentOutOfRangeException("alignment", alignment, null), 
		};
	}

	private PlaceResult TryPlaceTooltip(Rect rect, TooltipPosition position)
	{
		Vector2 position2 = position.Direction switch
		{
			TooltipDirection.Left => GetAlignedPositionY(position.Alignment, left: true), 
			TooltipDirection.Top => GetAlignedPositionX(position.Alignment, top: true), 
			TooltipDirection.Right => GetAlignedPositionY(position.Alignment, left: false), 
			TooltipDirection.Bottom => GetAlignedPositionX(position.Alignment, top: false), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		bool fit = position2.x - TooltipSize.x / 2f >= rect.xMin && position2.x + TooltipSize.x / 2f <= rect.xMax && position2.y - TooltipSize.y / 2f >= rect.yMin && position2.y + TooltipSize.y / 2f <= rect.yMax;
		return new PlaceResult
		{
			Position = position2,
			Fit = fit
		};
	}

	private void Awake()
	{
		_parentRectTrans = (RectTransform)transform.parent;
	}

	private void LateUpdate()
	{
		if (TooltipPositions == null)
		{
			Debug.LogError(name + " has no TooltipPositions");
			UnityEngine.Object.Destroy(this);
			return;
		}
		RectTransform targetTransform = TargetTransform;
		if ((bool)targetTransform)
		{
			ForceUpdateTo(targetTransform);
		}
		else
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	public void ForceUpdateTo(RectTransform trans)
	{
		Rect rect = _parentRectTrans.rect;
		PlaceResult placeResult = default;
		float num = float.MinValue;
		trans.GetWorldCorners(_corners);
		Matrix4x4 worldToLocalMatrix = _parentRectTrans.worldToLocalMatrix;
		for (int i = 0; i < 4; i++)
		{
			_corners[i] = worldToLocalMatrix.MultiplyPoint(_corners[i]);
		}
		TooltipPosition[] tooltipPositions = TooltipPositions;
		foreach (TooltipPosition position in tooltipPositions)
		{
			PlaceResult placeResult2 = TryPlaceTooltip(rect, position);
			if (placeResult2.Fit)
			{
				placeResult = placeResult2;
				break;
			}
			Vector2 vector = TooltipSize / 2f;
			Vector2 position2 = placeResult2.Position;
			float num2 = Mathf.Max(0f, rect.xMin + vector.x - position2.x);
			float num3 = Mathf.Max(0f, position2.x + vector.x - rect.xMax);
			float num4 = Mathf.Max(0f, rect.yMin + vector.y - position2.y);
			float num5 = Mathf.Max(0f, position2.y + vector.y - rect.yMax);
			float num6 = 0f - (num2 + num3 + num4 + num5);
			if (num6 > num)
			{
				num = num6;
				placeResult = placeResult2;
			}
		}
		Vector2 position3 = placeResult.Position;
		Vector2 vector2 = TooltipSize / 2f;
		position3.x = Mathf.Clamp(position3.x, rect.xMin + vector2.x, rect.xMax - vector2.x);
		position3.y = Mathf.Clamp(position3.y, rect.yMin + vector2.y, rect.yMax - vector2.y);
		transform.localPosition = position3;
	}
}
