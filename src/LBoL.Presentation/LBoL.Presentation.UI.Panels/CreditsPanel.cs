using System.Collections;
using DG.Tweening;
using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class CreditsPanel : UiPanel, IInputActionHandler
{
	[SerializeField]
	private RectTransform content;

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private TextMeshProUGUI tipText;

	[SerializeField]
	private RawImage scrollBg;

	[SerializeField]
	private RawImage bg1;

	[SerializeField]
	private RawImage bg2;

	[SerializeField]
	private float totalDuration = 40f;

	[SerializeField]
	private float totalLength;

	private Sequence _mainSequence;

	private Coroutine _closer;

	private void Awake()
	{
		returnButton.onClick.AddListener(Hide);
	}

	protected override void OnShowing()
	{
		UiManager.PushActionHandler(this);
		tipText.text = string.Format("UI.SkipHint".Localize(), UiManager.GetSkipString());
		tipText.gameObject.SetActive(value: true);
		_closer = StartCoroutine("Closer");
	}

	private IEnumerator Closer()
	{
		yield return new WaitForSeconds(5f);
		tipText.gameObject.SetActive(value: false);
	}

	protected override void OnShown()
	{
		_mainSequence = DOTween.Sequence();
		_mainSequence.Join(content.DOAnchorPos(new Vector2(0f - totalLength, 0f), totalDuration).From(Vector2.zero).SetEase(Ease.Linear));
		float num = totalLength / 3840f;
		_mainSequence.Join(DOTween.To(() => scrollBg.uvRect, (Rect r) =>
		{
			scrollBg.uvRect = r;
		}, new Rect(num, 0f, 1f, 1f), totalDuration).From(new Rect(0f, 0f, 1f, 1f)).SetEase(Ease.Linear));
		_mainSequence.Join(DOTween.To(() => bg1.uvRect, (Rect r) =>
		{
			bg1.uvRect = r;
		}, new Rect(num / 3f, 0f, 1f, 1f), totalDuration).From(new Rect(0f, 0f, 1f, 1f)).SetEase(Ease.Linear));
		_mainSequence.Join(DOTween.To(() => bg2.uvRect, (Rect r) =>
		{
			bg2.uvRect = r;
		}, new Rect(num / 2f, 0f, 1f, 1f), totalDuration).From(new Rect(0f, 0f, 1f, 1f)).SetEase(Ease.Linear));
		_mainSequence.SetUpdate(isIndependentUpdate: true).SetDelay(2f).SetLink(gameObject)
			.OnComplete(() =>
			{
				if (_closer != null)
				{
					StopCoroutine(_closer);
				}
				tipText.text = "UI.SideCloseHint".Localize();
				tipText.gameObject.SetActive(value: true);
			});
	}

	protected override void OnHided()
	{
		_mainSequence?.Kill();
		_mainSequence = null;
		content.anchoredPosition = Vector2.zero;
		scrollBg.uvRect = new Rect(0f, 0f, 1f, 1f);
		bg1.uvRect = new Rect(0f, 0f, 1f, 1f);
		bg2.uvRect = new Rect(0f, 0f, 1f, 1f);
	}

	protected override void OnHiding()
	{
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		returnButton.onClick.Invoke();
	}

	void IInputActionHandler.BeginSkipDialog()
	{
		if (_mainSequence != null)
		{
			_mainSequence.timeScale = 5f;
		}
	}

	void IInputActionHandler.EndSkipDialog()
	{
		if (_mainSequence != null)
		{
			_mainSequence.timeScale = 1f;
		}
	}
}
