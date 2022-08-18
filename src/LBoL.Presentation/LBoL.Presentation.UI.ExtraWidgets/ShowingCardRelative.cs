using System;
using DG.Tweening;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(CardWidget))]
public class ShowingCardRelative : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	private UnityAction _clickEvent;

	private float NormalScale { get; set; }

	private float HoverScale { get; set; }

	private void Awake()
	{
		SetScale(1f, 1.2f);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Math.Abs(NormalScale - HoverScale) > 0.01f)
		{
			transform.DOScale(HoverScale, 0.2f).SetUpdate(isIndependentUpdate: true);
		}
		AudioManager.Card();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Math.Abs(NormalScale - HoverScale) > 0.01f)
		{
			transform.DOScale(NormalScale, 0.2f).SetUpdate(isIndependentUpdate: true);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_clickEvent();
	}

	public void SetScale(float normal, float hover)
	{
		NormalScale = normal;
		HoverScale = hover;
		transform.localScale = new Vector3(normal, normal, 1f);
	}

	public void AddListener(UnityAction call)
	{
		_clickEvent = call;
	}
}
