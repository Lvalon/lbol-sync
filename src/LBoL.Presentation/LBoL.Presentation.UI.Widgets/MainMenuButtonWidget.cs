using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MainMenuButtonWidget : CommonButtonWidget
{
	[SerializeField]
	private GameObject ps;

	[SerializeField]
	private CanvasGroup cg;

	[SerializeField]
	private Image image;

	[SerializeField]
	private float time;

	private bool _highlight;

	private Tween _fadeTween;

	private float _localX;

	protected override void OnDisable()
	{
		base.OnDisable();
		if (_highlight)
		{
			FadeOut(0f);
			_highlight = false;
		}
	}

	private void FadeIn(float duration)
	{
		_fadeTween.Kill();
		_fadeTween = DOTween.Sequence().Join(cg.DOFade(1f, duration)).Join(ps.transform.DOLocalMoveX(_localX, duration).From(_localX - 100f))
			.SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true);
	}

	private void FadeOut(float duration)
	{
		_fadeTween.Kill();
		_fadeTween = DOTween.Sequence().Join(cg.DOFade(0f, duration)).Join(ps.transform.DOLocalMoveX(_localX - 100f, duration).SetEase(Ease.OutCubic))
			.SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (!_highlight)
		{
			FadeIn(0.3f);
			_highlight = true;
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (_highlight)
		{
			FadeOut(0.6f);
			_highlight = false;
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		EventSystem.current.SetSelectedGameObject(null, null);
		base.OnPointerClick(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			_highlight = false;
			Sequence sequence = DOTween.Sequence();
			sequence.Insert(0f, ps.transform.DOScaleX(1.4f, time / 2f).From(1f));
			sequence.Insert(0f, ps.transform.DOScaleY(0.6f, time / 2f).From(1f));
			sequence.Insert(time / 2f, ps.transform.DOScaleX(0f, time).From(0.8f));
			sequence.Insert(time / 2f, ps.transform.DOScaleY(1.5f, time).From(1.2f));
			sequence.SetLink(gameObject);
			sequence.onComplete = (TweenCallback)Delegate.Combine(sequence.onComplete, (TweenCallback)(() =>
			{
				ps.transform.localScale = Vector3.one;
				FadeOut(0.6f);
				_highlight = false;
			}));
		}
	}
}
