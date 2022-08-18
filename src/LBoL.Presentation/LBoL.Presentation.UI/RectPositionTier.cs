using UnityEngine;

namespace LBoL.Presentation.UI;

[ExecuteAlways]
public class RectPositionTier : MonoBehaviour
{
	[field: SerializeField]
	public RectTransform TargetTransform { get; set; }

	[field: SerializeField]
	public Vector2 TiedAnchor { get; set; }

	private void LateUpdate()
	{
		RectTransform targetTransform = TargetTransform;
		if ((bool)targetTransform)
		{
			Transform transform = base.transform;
			Rect rect = targetTransform.rect;
			Vector2 vector = new Vector2(Mathf.Lerp(rect.xMin, rect.xMax, TiedAnchor.x), Mathf.Lerp(rect.yMin, rect.yMax, TiedAnchor.y));
			transform.position = targetTransform.TransformPoint(vector);
		}
		else
		{
			Object.Destroy(this);
		}
	}

	private void OnDrawGizmos()
	{
		RectTransform targetTransform = TargetTransform;
		if ((bool)targetTransform)
		{
			_ = transform;
			Rect rect = targetTransform.rect;
			Vector2 vector = new Vector2(Mathf.Lerp(rect.xMin, rect.xMax, TiedAnchor.x), Mathf.Lerp(rect.yMin, rect.yMax, TiedAnchor.y));
			Vector3 vector2 = targetTransform.TransformPoint(vector);
			Gizmos.color = Color.cyan;
			Gizmos.DrawLine(vector2 + Vector3.left, vector2 + Vector3.right);
			Gizmos.DrawLine(vector2 + Vector3.down, vector2 + Vector3.up);
		}
	}
}
