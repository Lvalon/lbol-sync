using System;
using DG.Tweening;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.UI.Transitions;

public class ProfileTransition : UiTransition
{
	[SerializeField]
	private ProfileWidget widget0;

	[SerializeField]
	private ProfileWidget widget1;

	[SerializeField]
	private ProfileWidget widget2;

	[SerializeField]
	private float fadeTime;

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		target.DOKill();
		if (!isOut)
		{
			GetComponent<CanvasGroup>().DOFade(1f, fadeTime).From(0f).OnComplete(() =>
			{
				onComplete();
			});
		}
		else
		{
			GetComponent<CanvasGroup>().DOFade(0f, fadeTime).From(1f).OnComplete(() =>
			{
				onComplete();
			});
		}
		widget0.Animate(0f, isOut);
		widget1.Animate(0.1f, isOut);
		widget2.Animate(0.2f, isOut);
	}

	public override void Kill(Transform target)
	{
		target.DOKill();
	}
}
