using LBoL.Base;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class BaseManaWidget : MonoBehaviour
{
	[SerializeField]
	private Image image;

	public ManaColor ManaColor { get; private set; }

	public Vector3 CenterWorldPosition
	{
		get
		{
			RectTransform rectTransform = (RectTransform)transform;
			Vector2 center = rectTransform.rect.center;
			return rectTransform.TransformPoint(center);
		}
	}

	public void SetColor(ManaColor color, Sprite sprite)
	{
		ManaColor = color;
		image.sprite = sprite;
	}
}
