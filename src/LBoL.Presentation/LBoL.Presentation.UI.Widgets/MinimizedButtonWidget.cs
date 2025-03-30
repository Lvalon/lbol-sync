using DG.Tweening;
using LBoL.Presentation.UI.Panels;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MinimizedButtonWidget : CommonButtonWidget
{
	[SerializeField]
	private Image icon;

	[SerializeField]
	private Image backIcon;

	[SerializeField]
	private GameObject tipText;

	[SerializeField]
	private CanvasGroup minimizedRoot;

	[SerializeField]
	private Sprite onSprite;

	[SerializeField]
	private Sprite offSprite;

	public bool IsMinimized { get; private set; }

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			SwitchMinimized();
		}
	}

	public void SwitchMinimized()
	{
		if (IsMinimized)
		{
			minimizedRoot.alpha = 1f;
			minimizedRoot.blocksRaycasts = true;
			tipText.SetActive(value: false);
			icon.sprite = onSprite;
			UiManager.GetPanel<PlayBoard>().IsTempLockedFromMinimize = false;
			UiManager.GetPanel<VnPanel>().IsTempLocked = false;
			UiManager.GetPanel<ShopPanel>().LockedByInteractionMinimized = false;
			backIcon.DOFade(0f, 1f).From(1f).SetLoops(-1)
				.SetTarget(icon)
				.SetUpdate(isIndependentUpdate: true)
				.SetLink(gameObject);
			backIcon.transform.DOScale(1.8f, 1f).From(1f).SetLoops(-1)
				.SetTarget(icon)
				.SetUpdate(isIndependentUpdate: true)
				.SetLink(gameObject);
			backIcon.gameObject.SetActive(value: true);
		}
		else
		{
			minimizedRoot.alpha = 0f;
			minimizedRoot.blocksRaycasts = false;
			tipText.SetActive(value: true);
			icon.sprite = offSprite;
			UiManager.GetPanel<PlayBoard>().IsTempLockedFromMinimize = true;
			UiManager.GetPanel<VnPanel>().IsTempLocked = true;
			UiManager.GetPanel<ShopPanel>().LockedByInteractionMinimized = true;
			icon.DOKill();
			backIcon.gameObject.SetActive(value: false);
		}
		Cursor.visible = true;
		IsMinimized = !IsMinimized;
	}

	public void Init()
	{
		icon.DOKill();
		IsMinimized = false;
		minimizedRoot.alpha = 1f;
		minimizedRoot.blocksRaycasts = true;
		tipText.SetActive(value: false);
		icon.sprite = onSprite;
		UiManager.GetPanel<PlayBoard>().IsTempLockedFromMinimize = false;
		UiManager.GetPanel<VnPanel>().IsTempLocked = false;
		UiManager.GetPanel<ShopPanel>().LockedByInteractionMinimized = false;
		backIcon.DOFade(0f, 1f).From(1f).SetLoops(-1)
			.SetTarget(icon)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		backIcon.transform.DOScale(1.8f, 1f).From(1f).SetLoops(-1)
			.SetTarget(icon)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(gameObject);
		backIcon.gameObject.SetActive(value: true);
	}
}
