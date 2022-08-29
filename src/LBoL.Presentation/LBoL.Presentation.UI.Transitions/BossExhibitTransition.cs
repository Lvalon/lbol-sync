using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Transitions;

public class BossExhibitTransition : UiTransition
{
	[Header("组件引用")]
	[SerializeField]
	private Transform ring;

	[SerializeField]
	private Transform circle;

	[SerializeField]
	private Transform balance;

	[SerializeField]
	private Transform trayLeft;

	[SerializeField]
	private Transform trayRight;

	[SerializeField]
	private Transform lightImage;

	[SerializeField]
	private Transform lightImage2;

	[SerializeField]
	private Transform rainbow;

	[SerializeField]
	private UILineRenderer line;

	public void Awake()
	{
		GetComponentInChildren<UILineConnector>().enabled = true;
	}

	public override void Animate(Transform target, bool isOut, Action onComplete)
	{
		target.DOKill();
		GameObject gameObject = target.gameObject;
		CanvasGroup component = target.GetComponent<CanvasGroup>();
		if ((bool)component)
		{
			component.DOKill();
		}
		if (isOut)
		{
			component.DOFade(0f, 0.4f).From(1f).OnComplete(() =>
			{
				onComplete();
			});
			return;
		}
		component.DOFade(1f, 0.3f).From(0f).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		ring.GetComponent<Image>().DOFade(1f, 1.6f).From(0.2f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		ring.DOScale(1f, 1f).From(3f).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		ring.DOLocalRotate(new Vector3(0f, 0f, -90f), 6f, RotateMode.FastBeyond360).From(Vector3.zero).SetLoops(-1, LoopType.Incremental)
			.SetEase(Ease.Linear)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		circle.DOLocalRotate(Vector3.zero, 1.2f, RotateMode.FastBeyond360).From(new Vector3(0f, 0f, 210f)).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		circle.DOScaleX(1f, 1f).From(0.3f).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		balance.DOLocalMoveY(0f, 1.2f).From(300f).SetEase(Ease.OutSine)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		balance.GetComponent<Image>().DOFade(1f, 1.4f).From(0.2f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		trayLeft.DOLocalMoveY(-250f, 1.2f).From(-700f).SetEase(Ease.OutSine)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		trayRight.DOLocalMoveY(-250f, 1.2f).From(-700f).SetEase(Ease.OutSine)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		trayLeft.GetComponent<Image>().DOFade(1f, 1.4f).From(0.2f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		trayRight.GetComponent<Image>().DOFade(1f, 1.4f).From(0.2f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage.DOLocalRotate(new Vector3(0f, 0f, 90f), 0.8f, RotateMode.FastBeyond360).From(Vector3.zero).SetEase(Ease.Linear)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage.GetComponent<Image>().DOFade(0f, 0.3f).From(1f)
			.SetDelay(0.5f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage.GetComponent<Image>().DOFade(0.4f, 0.4f).SetDelay(0.8f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage2.GetComponent<Image>().DOFade(0f, 0f).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage2.GetComponent<Image>().DOFade(0.4f, 0.4f).SetDelay(0.8f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage.DOScale(2f, 0.6f).From(6f).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage.DOLocalRotate(new Vector3(0f, 0f, 90f), 4f, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear)
			.SetDelay(0.8f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		lightImage2.DOLocalRotate(new Vector3(0f, 0f, -90f), 4f, RotateMode.FastBeyond360).From(Vector3.zero).SetLoops(-1, LoopType.Incremental)
			.SetEase(Ease.Linear)
			.SetDelay(0.8f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		rainbow.DOScale(1f, 1.2f).From(0.6f).SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		rainbow.GetComponent<Image>().DOFade(0f, 1f).From(1f)
			.SetDelay(0.5f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		line.DOFade(1f, 0.6f).From(0f).SetDelay(0.5f)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		line.enabled = true;
		DOTween.Sequence().AppendInterval(1f).AppendCallback(() =>
		{
			onComplete();
		})
			.SetTarget(target)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
	}

	public override void Kill(Transform target)
	{
		target.DOKill();
	}
}
