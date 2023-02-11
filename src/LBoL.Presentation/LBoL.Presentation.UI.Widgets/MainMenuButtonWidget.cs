using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MainMenuButtonWidget : CommonButtonWidget
{
	[SerializeField]
	private GameObject select;

	[SerializeField]
	private Image image;

	[SerializeField]
	private float time;

	private bool _highlight;

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (!_highlight)
		{
			select.SetActive(value: true);
			select.transform.localScale = Vector3.one;
			_highlight = true;
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (_highlight)
		{
			select.SetActive(value: false);
			_highlight = false;
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			_highlight = false;
			Sequence sequence = DOTween.Sequence();
			sequence.Insert(0f, select.transform.DOScaleX(1.4f, time / 2f).From(1f));
			sequence.Insert(0f, select.transform.DOScaleY(0.6f, time / 2f).From(1f));
			sequence.Insert(time / 2f, select.transform.DOScaleX(0f, time).From(0.8f));
			sequence.Insert(time / 2f, select.transform.DOScaleY(1.5f, time).From(1.2f));
			sequence.SetLink(gameObject);
			sequence.onComplete = (TweenCallback)Delegate.Combine(sequence.onComplete, (TweenCallback)(() =>
			{
				select.SetActive(value: false);
				_highlight = false;
			}));
		}
	}
}
