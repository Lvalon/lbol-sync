using System;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Dialogs;

public class UpgradeCardDialog : UiDialog<UpgradeCardContent>, IInputActionHandler
{
	[SerializeField]
	private CardWidget card;

	[SerializeField]
	private CardWidget upgradedCard;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button cancelButton;

	[SerializeField]
	private TextMeshProUGUI moneyText;

	private UpgradeCardContent _content;

	private CanvasGroup _canvasGroup;

	public DialogResult Result { get; private set; } = DialogResult.Cancel;

	public void Awake()
	{
		confirmButton.onClick.AddListener(OnConfirm);
		cancelButton.onClick.AddListener(OnCancel);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
	}

	protected override void OnShowing(UpgradeCardContent payload)
	{
		if (!payload.Card.CanUpgrade)
		{
			throw new InvalidOperationException("Cannot upgrade " + payload.Card.DebugName);
		}
		_content = payload;
		this.card.Card = payload.Card.Clone(setGameRun: true);
		Card card = payload.Card.Clone(setGameRun: true);
		card.Upgrade();
		upgradedCard.Card = card;
		if (payload.Price > 0)
		{
			moneyText.text = string.Format("Cards.UpgradePrice".Localize(), payload.Price, payload.Money);
			moneyText.gameObject.SetActive(value: true);
			confirmButton.interactable = payload.Price <= payload.Money;
		}
		else
		{
			moneyText.gameObject.SetActive(value: false);
			confirmButton.interactable = true;
		}
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
		switch (Result)
		{
		case DialogResult.Confirm:
			_content.OnConfirm?.Invoke();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case DialogResult.Cancel:
			break;
		}
	}

	protected override void OnHided()
	{
		_content = null;
		card.Card = null;
		upgradedCard.Card = null;
	}

	public void OnConfirm()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button();
		}
		Result = DialogResult.Confirm;
		Hide();
	}

	public void OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		Result = DialogResult.Cancel;
		Hide();
	}
}
