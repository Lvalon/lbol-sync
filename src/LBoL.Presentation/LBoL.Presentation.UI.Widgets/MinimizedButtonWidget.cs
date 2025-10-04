using DG.Tweening;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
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

	private bool _isMinimized;

	public bool IsMinimized
	{
		get
		{
			return _isMinimized;
		}
		private set
		{
			Singleton<GamepadNavigationManager>.Instance.SetPlayBoardTempLockActive(!value);
			if (_isMinimized != value)
			{
				if (!value)
				{
					GamepadNavigationManager.RefreshSelection();
				}
				else if (UiManager.GetPanel<VnPanel>().IsRunning)
				{
					UiManager.GetPanel<SystemBoard>().SelectDeckButtonForGamepad();
				}
				else
				{
					GamepadNavigationManager.RefreshSelection();
				}
			}
			_isMinimized = value;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (Singleton<GamepadNavigationManager>.Instance != null)
		{
			Singleton<GamepadNavigationManager>.Instance.SetPlayBoardTempLockActive(active: false);
		}
	}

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
			minimizedRoot.gameObject.SetActive(value: true);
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
			minimizedRoot.gameObject.SetActive(value: false);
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
		minimizedRoot.gameObject.SetActive(value: true);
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

	public void OnGamepadClick()
	{
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			button = PointerEventData.InputButton.Left
		};
		OnPointerClick(eventData);
	}
}
