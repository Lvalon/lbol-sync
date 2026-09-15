using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadScrollRectItem : GamepadBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
	private ScrollRect scrollRect;

	private RectTransform rectTransform;

	[SerializeField]
	private bool disableHorizontal;

	[SerializeField]
	private bool disableVertical;

	public bool DisableHorizontal
	{
		get
		{
			return disableHorizontal;
		}
		set
		{
			disableHorizontal = value;
		}
	}

	public bool DisableVertical
	{
		get
		{
			return disableVertical;
		}
		set
		{
			disableVertical = value;
		}
	}

	public void OnDeselect(BaseEventData eventData)
	{
		_ = scrollRect == null;
	}

	public void OnSelect(BaseEventData eventData)
	{
		if (scrollRect == null)
		{
			ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
			if (componentInParent == null)
			{
				Debug.Log("No scrollrect when trigger OnSelect in GamepadScrollRectItem.");
				return;
			}
			scrollRect = componentInParent;
		}
		RectTransform rectTransform = ((scrollRect.viewport == null) ? scrollRect.GetComponent<RectTransform>() : scrollRect.viewport);
		RectTransform content = scrollRect.content;
		if (content != null)
		{
			LayoutRebuilder.ForceRebuildLayoutImmediate(content);
		}
		Vector2 anchoredPositionIn = GetAnchoredPositionIn(this.rectTransform, rectTransform);
		float num = anchoredPositionIn.y + this.rectTransform.rect.height * 0.5f;
		num += this.rectTransform.rect.height * (this.rectTransform.pivot.y - 0.5f);
		float num2 = anchoredPositionIn.y - this.rectTransform.rect.height * 0.5f;
		num2 -= this.rectTransform.rect.height * (this.rectTransform.pivot.y - 0.5f);
		float num3 = anchoredPositionIn.x - this.rectTransform.rect.width * 0.5f;
		float num4 = anchoredPositionIn.x + this.rectTransform.rect.width * 0.5f;
		float yMax = rectTransform.rect.yMax;
		float yMin = rectTransform.rect.yMin;
		float xMin = rectTransform.rect.xMin;
		float xMax = rectTransform.rect.xMax;
		Vector2 anchoredPosition = content.anchoredPosition;
		if (num > yMax)
		{
			float num5 = num - yMax + 70f;
			anchoredPosition.y -= num5;
			if (anchoredPosition.y < 0f)
			{
				anchoredPosition.y = 0f;
			}
		}
		else if (num2 < yMin)
		{
			float num6 = num2 - yMin - 70f;
			anchoredPosition.y -= num6;
			if (anchoredPosition.y > content.rect.height - rectTransform.rect.height)
			{
				anchoredPosition.y = content.rect.height - rectTransform.rect.height;
			}
		}
		if (num4 > xMax)
		{
			float num7 = num4 - xMax + 50f;
			anchoredPosition.x -= num7;
			if (anchoredPosition.x < rectTransform.rect.width - content.rect.width)
			{
				anchoredPosition.x = rectTransform.rect.width - content.rect.width;
			}
		}
		else if (num3 < xMin)
		{
			float num8 = num3 - xMin - 50f;
			anchoredPosition.x -= num8;
			if (anchoredPosition.x > 0f)
			{
				anchoredPosition.x = 0f;
			}
		}
		if (disableHorizontal)
		{
			anchoredPosition.x = content.anchoredPosition.x;
		}
		if (disableVertical)
		{
			anchoredPosition.y = content.anchoredPosition.y;
		}
		content.DOAnchorPos(anchoredPosition, 0.2f).SetEase(Ease.OutCubic);
	}

	private void Awake()
	{
		rectTransform = GetComponent<RectTransform>();
	}

	protected override void Start()
	{
		base.Start();
		if (!(scrollRect != null))
		{
			ScrollRect componentInParent = GetComponentInParent<ScrollRect>();
			if (componentInParent == null)
			{
				enabled = false;
			}
			else
			{
				scrollRect = componentInParent;
			}
		}
	}

	public static Vector2 GetAnchoredPositionIn(RectTransform a, RectTransform b)
	{
		Vector3 position = a.position;
		return b.InverseTransformPoint(position);
	}
}
