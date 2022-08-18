using System;
using DG.Tweening;
using UnityEngine;

namespace LBoL.Presentation.UI.Transitions;

public class MusicRoomTransition : UiTransition
{
	[SerializeField]
	private float duration = 0.2f;

	[SerializeField]
	protected Ease ease = Ease.Linear;

	[SerializeField]
	private RectTransform leftPanel;

	[SerializeField]
	private RectTransform rightPanel;

	[SerializeField]
	private RectTransform bottomPanel;

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		target.DOKill();
		CanvasGroup canvasGroup = target.GetComponent<CanvasGroup>();
		if ((bool)canvasGroup)
		{
			canvasGroup.DOKill();
		}
		if (isOut)
		{
			canvasGroup.DOFade(0f, duration).From(1f).SetEase(ease)
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(target)
				.OnComplete(() =>
				{
					Cleanup(onComplete, target, canvasGroup);
				});
		}
		else
		{
			DOTween.Sequence().Join(canvasGroup.DOFade(1f, duration).From(0f).SetEase(ease)).Join(leftPanel.DOAnchorPosX(0f, duration).From(new Vector2(-2000f, 0f)).SetEase(ease))
				.Join(rightPanel.DOAnchorPosX(-1000f, duration).From(new Vector2(1000f, 0f)).SetEase(ease))
				.SetUpdate(isIndependentUpdate: true)
				.SetTarget(target)
				.OnComplete(() =>
				{
					Cleanup(onComplete, target, canvasGroup);
				});
		}
	}

	public override void Kill(Transform target)
	{
		target.DOKill();
	}

	private static void Cleanup(Action onComplete, Transform trans, CanvasGroup canvasGroup)
	{
		onComplete();
	}
}
