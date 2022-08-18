using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.ExtraWidgets;

public sealed class DifficultyGroup : MonoBehaviour
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private Image clearIcon;

	[SerializeField]
	private Image pClearIcon;

	[SerializeField]
	private Image lockIcon;

	private CanvasGroup _canvasGroup;

	private static readonly Color LockedColor = new Color(0.5f, 0.5f, 0.5f);

	private CanvasGroup GetCanvasGroup()
	{
		if ((bool)_canvasGroup)
		{
			return _canvasGroup;
		}
		_canvasGroup = gameObject.GetOrAddComponent<CanvasGroup>();
		return _canvasGroup;
	}

	private void Awake()
	{
		SimpleTooltipSource.CreateWithGeneralKey(lockIcon.gameObject, "StartGame.NeedClear").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Center);
	}

	public void SetDifficultyActive(bool active)
	{
		gameObject.SetActive(active);
		transform.localPosition = Vector3.zero;
		GetCanvasGroup().alpha = 1f;
	}

	public void SetLocked(bool locked)
	{
		lockIcon.gameObject.SetActive(locked);
		icon.color = (locked ? LockedColor : Color.white);
	}

	public void SetClearState(ClearState state)
	{
		switch (state)
		{
		case ClearState.NotCleared:
			clearIcon.gameObject.SetActive(value: false);
			pClearIcon.gameObject.SetActive(value: false);
			break;
		case ClearState.Cleared:
			clearIcon.gameObject.SetActive(value: true);
			pClearIcon.gameObject.SetActive(value: false);
			break;
		case ClearState.PerfectCleared:
			clearIcon.gameObject.SetActive(value: false);
			pClearIcon.gameObject.SetActive(value: true);
			break;
		default:
			throw new ArgumentOutOfRangeException("state", state, null);
		}
	}

	public void FadeIn(float fromX, float duration)
	{
		this.DOKill();
		DOTween.Sequence().Join(transform.DOLocalMoveX(0f, duration).From(fromX).SetEase(Ease.OutCubic)).Join(GetCanvasGroup().DOFade(1f, duration).From(0f).SetEase(Ease.OutCubic))
			.SetUpdate(isIndependentUpdate: true)
			.SetTarget(this)
			.SetLink(gameObject);
	}

	public void FadeOut(float toX, float duration)
	{
		this.DOKill();
		DOTween.Sequence().Join(transform.DOLocalMoveX(toX, duration).From(0f).SetEase(Ease.OutCubic)).Join(GetCanvasGroup().DOFade(0f, duration).From(1f).SetEase(Ease.OutCubic))
			.OnComplete(() =>
			{
				gameObject.SetActive(value: false);
			})
			.SetUpdate(isIndependentUpdate: true)
			.SetTarget(this)
			.SetLink(gameObject);
	}
}
