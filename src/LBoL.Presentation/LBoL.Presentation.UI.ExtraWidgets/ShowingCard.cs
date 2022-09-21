using System;
using DG.Tweening;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(CardWidget))]
[DisallowMultipleComponent]
public sealed class ShowingCard : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public bool leftToDetail;

	public bool canDetail = true;

	private float NormalScale { get; set; }

	private float HoverScale { get; set; }

	private CardWidget CardWidget { get; set; }

	private void Awake()
	{
		CardWidget = GetComponent<CardWidget>();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Math.Abs(NormalScale - HoverScale) > 0.01f)
		{
			transform.DOScale(HoverScale, 0.2f).SetUpdate(isIndependentUpdate: true);
		}
		CardWidget.ShowTooltip();
		AudioManager.Card();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Math.Abs(NormalScale - HoverScale) > 0.01f)
		{
			transform.DOScale(NormalScale, 0.2f).SetUpdate(isIndependentUpdate: true);
		}
		CardWidget.HideTooltip();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (canDetail && (eventData.button == PointerEventData.InputButton.Right || leftToDetail))
		{
			AudioManager.Card(3);
			UiManager.GetPanel<CardDetailPanel>().Show(new CardDetailPayload(GetComponent<RectTransform>(), CardWidget.Card));
		}
	}

	public void SetScale(float normal, float hover)
	{
		NormalScale = normal;
		HoverScale = hover;
		transform.localScale = new Vector3(normal, normal, 1f);
	}
}
