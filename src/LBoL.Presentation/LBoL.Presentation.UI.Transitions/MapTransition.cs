using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Transitions;

public class MapTransition : UiTransition
{
	[SerializeField]
	private float duration = 0.2f;

	[SerializeField]
	protected Ease ease = Ease.Linear;

	[SerializeField]
	private RectMask2D mask;

	[SerializeField]
	private RectTransform scroll;

	[SerializeField]
	private CanvasGroup bg;

	private float _tweenValue;

	private Sequence Sequence { get; set; }

	private float DeltaX { get; set; }

	private float TweenValue
	{
		get
		{
			return _tweenValue;
		}
		set
		{
			_tweenValue = value;
			scroll.anchoredPosition = new Vector2(DeltaX * (1f - value), 0f);
			float b = scroll.anchoredPosition.x - scroll.sizeDelta.x / 2f;
			b = Mathf.Min(3840f, b);
			b = Mathf.Max(0f, b);
			mask.padding = new Vector4(b, 0f, 0f, 0f);
		}
	}

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		target.DOKill();
		CanvasGroup canvasGroup = target.GetComponent<CanvasGroup>();
		if ((bool)canvasGroup)
		{
			canvasGroup.DOKill();
		}
		DeltaX = 3840f + scroll.sizeDelta.x * 2f;
		Sequence sequence = DOTween.Sequence();
		if (isOut)
		{
			sequence.Join(DOTween.To(() => TweenValue, (float x) =>
			{
				TweenValue = x;
			}, 0f, duration).From(1f).SetEase(ease));
			if (bg != null)
			{
				sequence.Append(bg.DOFade(0f, 0.2f));
			}
		}
		else
		{
			target.DOKill();
			sequence.Join(DOTween.To(() => TweenValue, (float x) =>
			{
				TweenValue = x;
			}, 1f, duration).From(0f).SetEase(ease));
			if (bg != null)
			{
				sequence.Join(bg.DOFade(1f, 0.2f));
			}
		}
		sequence.SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			Cleanup(onComplete, target, canvasGroup);
		}).Play();
		Sequence = sequence;
	}

	public override void Kill(Transform target)
	{
		Sequence.Kill();
	}

	private static void Cleanup(Action onComplete, Transform trans, CanvasGroup canvasGroup)
	{
		onComplete();
	}
}
