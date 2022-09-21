using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Transitions;

public class SimpleTransition : UiTransition
{
	[SerializeField]
	private float duration = 0.2f;

	[SerializeField]
	private bool doMove;

	[SerializeField]
	private Vector2 deltaPosition;

	[SerializeField]
	private bool doScale;

	[SerializeField]
	private Vector2 scale;

	[SerializeField]
	private bool doFade;

	[SerializeField]
	protected Ease ease = Ease.Linear;

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		target.DOKill();
		CanvasGroup canvasGroup = target.gameObject.GetOrAddComponent<CanvasGroup>();
		if ((bool)canvasGroup)
		{
			canvasGroup.DOKill();
		}
		Sequence sequence = DOTween.Sequence();
		if (isOut)
		{
			if (doMove)
			{
				sequence.Join(target.DOLocalMove(deltaPosition, duration).From(Vector3.zero).SetEase(ease));
			}
			if (doScale)
			{
				sequence.Join(target.DOScale(scale, duration).From(Vector3.one).SetEase(ease));
			}
			if (doFade && (bool)canvasGroup)
			{
				sequence.Join(canvasGroup.DOFade(0f, duration).From(1f).SetEase(ease));
			}
		}
		else
		{
			target.DOKill();
			if (doMove)
			{
				sequence.Join(target.DOLocalMove(Vector3.zero, duration).From(deltaPosition).SetEase(ease));
			}
			if (doScale)
			{
				sequence.Join(target.DOScale(Vector3.one, duration).From(scale).SetEase(ease));
			}
			if (doFade && (bool)canvasGroup)
			{
				sequence.Join(canvasGroup.DOFade(1f, duration).From(0f).SetEase(ease));
			}
		}
		sequence.SetUpdate(isIndependentUpdate: true).SetLink(target.gameObject).SetTarget(target)
			.OnComplete(() =>
			{
				Cleanup(onComplete, target, canvasGroup);
			})
			.Play();
	}

	public override void Kill(Transform target)
	{
		target.DOComplete();
	}

	private static void Cleanup(Action onComplete, Transform trans, CanvasGroup canvasGroup)
	{
		onComplete();
		trans.localPosition = Vector3.zero;
		trans.localScale = Vector3.one;
		if ((bool)canvasGroup)
		{
			canvasGroup.alpha = 1f;
		}
	}
}
