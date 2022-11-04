using System.Collections.Generic;
using LBoL.Base;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class BaseManaWidget : MonoBehaviour
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> baseManaSpriteTable;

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

	public void SetColor(ManaColor color)
	{
		ManaColor = color;
		image.sprite = baseManaSpriteTable.GetValueOrDefault(color);
	}
}
