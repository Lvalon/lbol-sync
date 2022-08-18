using UnityEngine;

namespace LBoL.Presentation.UI;

[ExecuteAlways]
public class ScenePositionTier : MonoBehaviour
{
	private RectTransform _parent;

	[field: SerializeField]
	public Transform TargetTransform { get; set; }

	private void OnEnable()
	{
		_parent = (RectTransform)transform.parent;
	}

	private void LateUpdate()
	{
		if ((bool)TargetTransform)
		{
			transform.localPosition = CameraController.ScenePositionToLocalPositionInRectTransform(TargetTransform.position, _parent);
		}
		else
		{
			Object.Destroy(this);
		}
	}
}
