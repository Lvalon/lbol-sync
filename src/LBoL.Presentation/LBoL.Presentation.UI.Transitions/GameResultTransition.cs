using System;
using System.Collections.Generic;
using DG.Tweening;
using LBoL.Base.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Transitions;

public class GameResultTransition : UiTransition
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
	private List<Image> waveImageList;

	[SerializeField]
	private RawImage bambooImage;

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
			scroll.anchoredPosition = new Vector2(DeltaX * (1f - value), -110f);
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
		DeltaX = 3840f + scroll.sizeDelta.x;
		Sequence sequence = DOTween.Sequence();
		if (isOut)
		{
			sequence.Join(DOTween.To(() => TweenValue, (float x) =>
			{
				TweenValue = x;
			}, 0f, duration).From(1f).SetEase(ease));
			sequence.Append(canvasGroup.DOFade(0f, 0.2f).From(1f));
		}
		else
		{
			target.DOKill();
			sequence.Join(canvasGroup.DOFade(1f, 0.4f).From(0f));
			sequence.Join(DOTween.To(() => TweenValue, (float x) =>
			{
				TweenValue = x;
			}, 1f, duration).From(0f).SetEase(ease));
			foreach (Image waveImage in waveImageList)
			{
				waveImage.transform.DOKill();
				int num = waveImageList.IndexOf(waveImage);
				waveImage.transform.DOLocalMoveY(40f, 1f).SetRelative().SetLoops(-1, LoopType.Yoyo)
					.SetEase(Ease.InOutSine)
					.SetDelay((float)num * 0.33f)
					.SetLink(waveImage.gameObject)
					.SetUpdate(isIndependentUpdate: true);
			}
			float lerp = 0f;
			DOTween.To(() => lerp, (float v) =>
			{
				lerp = v;
				v.Lerp(0f, 1f);
				bambooImage.uvRect = new Rect(lerp, 0f, 1f, 1f);
			}, 1f, 24f).SetLoops(-1, LoopType.Restart).SetLink(gameObject)
				.SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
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
