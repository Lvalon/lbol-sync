using DG.Tweening;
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
	private GameObject tipText;

	[SerializeField]
	private RawImage scrollBg;

	[SerializeField]
	private RawImage bg1;

	[SerializeField]
	private RawImage bg2;

	[SerializeField]
	private float totalDuration = 60f;

	[SerializeField]
	private float totalLength;

	private Sequence _mainSequence;

	private void Awake()
	{
		returnButton.onClick.AddListener(Hide);
		tipText.SetActive(value: false);
	}

	protected override void OnShowing()
	{
		tipText.SetActive(value: false);
		UiManager.PushActionHandler(this);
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
				tipText.SetActive(value: true);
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
