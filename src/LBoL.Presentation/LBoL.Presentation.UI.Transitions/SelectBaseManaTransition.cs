using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Transitions;

public class SelectBaseManaTransition : UiTransition
{
	[SerializeField]
	private Image ring1;

	[SerializeField]
	private Image ring2;

	[SerializeField]
	private Image ring3;

	[SerializeField]
	private Image ring4;

	[SerializeField]
	private ParticleSystem particle;

	[SerializeField]
	private Transform ringGroup;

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
			ringGroup.DOKill();
			ringGroup.DOScale(1f, fadeTime * 2f).From(0f).SetLink(gameObject);
			ring1.transform.DOKill();
			ring1.transform.DOLocalRotate(new Vector3(0f, 0f, 360f), 50f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear)
				.SetLink(gameObject);
			ring2.transform.DOKill();
			ring2.transform.DOLocalRotate(new Vector3(0f, 0f, 360f), 40f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear)
				.SetLink(gameObject);
			ring3.transform.DOKill();
			ring3.transform.DOLocalRotate(new Vector3(0f, 0f, -360f), 50f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear)
				.SetLink(gameObject);
			ring4.transform.DOKill();
			ring4.transform.DOLocalRotate(new Vector3(0f, 0f, -360f), 40f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear)
				.SetLink(gameObject);
		}
		else
		{
			GetComponent<CanvasGroup>().DOFade(0f, fadeTime).From(1f).OnComplete(() =>
			{
				onComplete();
			});
		}
	}

	public override void Kill(Transform target)
	{
		target.DOKill();
	}
}
