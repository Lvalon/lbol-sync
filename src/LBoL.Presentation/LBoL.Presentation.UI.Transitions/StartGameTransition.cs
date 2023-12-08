using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Transitions;

public class StartGameTransition : UiTransition
{
	[SerializeField]
	private float duration = 0.2f;

	[SerializeField]
	protected Ease ease = Ease.Linear;

	[SerializeField]
	private Image blackMask;

	[SerializeField]
	private RectTransform background;

	[SerializeField]
	private RectTransform backgroundManaRotationRoot;

	[SerializeField]
	private RectTransform bottomGroupRoot;

	[SerializeField]
	private RectTransform nameGroupRoot;

	[SerializeField]
	private RectTransform setupGroupRoot;

	[SerializeField]
	private List<RectTransform> characters;

	[SerializeField]
	private RectTransform confirmButton;

	[SerializeField]
	private RectTransform returnButton;

	[SerializeField]
	private RectTransform reviewButton;

	[SerializeField]
	private RectTransform replayOpeningButton;

	private readonly float[] _standPicX = new float[5] { -400f, -200f, 0f, 200f, 400f };

	private Sequence Sequence { get; set; }

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		target.DOKill();
		CanvasGroup canvasGroup = target.GetComponent<CanvasGroup>();
		if ((bool)canvasGroup)
		{
			canvasGroup.DOKill();
		}
		if (!isOut)
		{
			canvasGroup.alpha = 1f;
			Sequence sequence = DOTween.Sequence();
			sequence.Join(blackMask.DOFade(0f, duration * 2f).From(1f));
			sequence.Join(background.DOScale(1f, duration * 2f).From(3f));
			sequence.Join(backgroundManaRotationRoot.DOScale(1f, duration * 2f).From(3f));
			sequence.Join(bottomGroupRoot.DOLocalMoveY(-1500f, duration).From().SetRelative());
			sequence.Join(bottomGroupRoot.GetComponent<CanvasGroup>().DOFade(1f, duration).From(0f));
			sequence.Join(nameGroupRoot.DOAnchorPos(new Vector2(1000f, 1000f), duration).From().SetRelative());
			sequence.Join(nameGroupRoot.GetComponent<CanvasGroup>().DOFade(1f, duration).From(0f));
			for (int i = 0; i < characters.Count; i++)
			{
				if (i == 2)
				{
					sequence.Join(characters[i].DOAnchorPosY(-200f, duration).From().SetRelative());
				}
				else
				{
					sequence.Join(characters[i].DOAnchorPosX(_standPicX[i], duration).From().SetRelative());
				}
			}
			sequence.Join(confirmButton.DOAnchorPosX(500f, duration).From().SetRelative());
			sequence.Join(returnButton.DOAnchorPosX(-500f, duration).From().SetRelative());
			sequence.Join(reviewButton.DOAnchorPosX(-500f, duration).From().SetRelative());
			sequence.Join(replayOpeningButton.DOAnchorPosX(-500f, duration).From().SetRelative());
			sequence.Join(setupGroupRoot.DOAnchorPosY(-500f, duration).From().SetRelative()
				.SetDelay(0.4f));
			sequence.Join(setupGroupRoot.GetComponent<CanvasGroup>().DOFade(1f, duration).From(0f)
				.SetDelay(0.4f));
			sequence.SetUpdate(isIndependentUpdate: true).OnComplete(() =>
			{
				Cleanup(onComplete, target, canvasGroup);
			}).Play();
			Sequence = sequence;
		}
		else
		{
			Sequence sequence2 = DOTween.Sequence();
			sequence2.Join(canvasGroup.DOFade(0f, 0.2f).From(1f));
			sequence2.SetUpdate(isIndependentUpdate: true).OnComplete(() =>
			{
				Cleanup(onComplete, target, canvasGroup);
			}).Play();
			Sequence = sequence2;
		}
	}

	public override void Kill(Transform target)
	{
		Sequence.Complete(withCallbacks: false);
		Sequence.Kill();
	}

	private static void Cleanup(Action onComplete, Transform trans, CanvasGroup canvasGroup)
	{
		onComplete();
	}
}
