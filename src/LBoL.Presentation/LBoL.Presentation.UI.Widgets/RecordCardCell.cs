using System;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.SaveData;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

[DisallowMultipleComponent]
public sealed class RecordCardCell : MonoBehaviour, ICardTooltipSource, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	private static readonly TooltipPosition[] DefaultTooltipPositions = new TooltipPosition[5]
	{
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Left, TooltipAlignment.Min),
		new TooltipPosition(TooltipDirection.Right, TooltipAlignment.Max),
		new TooltipPosition(TooltipDirection.Top, TooltipAlignment.Center),
		new TooltipPosition(TooltipDirection.Bottom, TooltipAlignment.Center)
	};

	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private RawImage image;

	[SerializeField]
	private TextMeshProUGUI nameText;

	[SerializeField]
	private TextMeshProUGUI numText;

	[SerializeField]
	private Transform numMask;

	[SerializeField]
	private Image borderImage;

	private Material _loadingMaterial;

	private Texture _loadingTexture;

	private Card _card;

	private int _cardImageLoadVersion;

	private int _tooltipId;

	public RectTransform RectTransform => rectTransform;

	public TooltipPosition[] TooltipPositions => DefaultTooltipPositions;

	public Card Card
	{
		get
		{
			return _card;
		}
		set
		{
			_card = value;
			nameText.color = (_card.IsUpgraded ? GlobalConfig.UpgradedGreen : Color.white);
			numText.color = (_card.IsUpgraded ? GlobalConfig.UpgradedGreen : Color.white);
			TextMeshProUGUI textMeshProUGUI = nameText;
			string text;
			if (!_card.IsUpgraded)
			{
				text = _card.Name;
			}
			else
			{
				int? upgradeCounter = _card.UpgradeCounter;
				text = ((upgradeCounter.HasValue && upgradeCounter.GetValueOrDefault() > 0) ? (_card.Name + "+" + _card.UpgradeCounter.Value) : (_card.Name + "+"));
			}
			textMeshProUGUI.text = text;
			SetImage();
		}
	}

	private void Awake()
	{
		_loadingTexture = image.texture;
		Material material = image.material;
		_loadingMaterial = ((material == image.defaultMaterial) ? null : material);
	}

	private void SetImage()
	{
		string preferredCardIllustrator = GameMaster.GetPreferredCardIllustrator(_card);
		string text;
		if (_card.Config.UpgradeImageId.IsNullOrEmpty() || !_card.IsUpgraded)
		{
			text = (_card.Config.ImageId.IsNullOrEmpty() ? _card.Id : _card.Config.ImageId);
		}
		else
		{
			text = _card.Config.UpgradeImageId;
		}
		SetImageTexture(text + preferredCardIllustrator);
	}

	private void SetImageTexture(string imageKey)
	{
		_cardImageLoadVersion++;
		int cardImageLoadVersion = _cardImageLoadVersion;
		Texture texture = ResourcesHelper.TryGetCardImage(imageKey);
		if ((bool)texture)
		{
			image.texture = texture;
			CardImageLoadComplete();
			return;
		}
		ShowCardImageLoading();
		if (GameEntry.PostJobEnd)
		{
			CardImageLoadComplete();
		}
		else
		{
			WaitForCardImageAsync(imageKey, cardImageLoadVersion).Forget();
		}
	}

	private async UniTask WaitForCardImageAsync(string imageKey, int version)
	{
		while ((bool)this && version == _cardImageLoadVersion)
		{
			await UniTask.Delay(TimeSpan.FromSeconds(UnityEngine.Random.Range(0.5f, 2f)));
			if (!this || version != _cardImageLoadVersion)
			{
				break;
			}
			Texture texture = ResourcesHelper.TryGetCardImage(imageKey);
			if ((bool)texture)
			{
				image.texture = texture;
				CardImageLoadComplete();
				break;
			}
			if (GameEntry.PostJobEnd)
			{
				CardImageLoadComplete();
				break;
			}
		}
	}

	private void ShowCardImageLoading()
	{
	}

	private void CardImageLoadComplete()
	{
		image.material = null;
	}

	public void SetNum(int value)
	{
		numText.text = "×" + value;
		numText.gameObject.SetActive(value > 1);
		numMask.gameObject.SetActive(value > 1);
	}

	public void SetBorderColor(Color color)
	{
		borderImage.color = color;
	}

	private void OnEnable()
	{
		GameMaster.SettingsChanged += OnSettingsChanged;
	}

	private void OnDisable()
	{
		GameMaster.SettingsChanged -= OnSettingsChanged;
		TooltipsLayer.Hide(_tooltipId);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_tooltipId = TooltipsLayer.ShowCard(this, showSelfInstead: true);
		UiManager.HoveringRightClickInteractionElements = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		TooltipsLayer.Hide(_tooltipId);
		UiManager.HoveringRightClickInteractionElements = false;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		AudioManager.Card(3);
		CardDetailPanel panel = UiManager.GetPanel<CardDetailPanel>();
		if (panel.IsVisible)
		{
			panel.ShowRelativeCard(this);
			return;
		}
		string topPanel = Singleton<GamepadNavigationManager>.Instance.GetTopPanel();
		GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
		panel.Show(new CardDetailPayload(GetComponent<RectTransform>(), _card));
		GamepadNavigationManager.SetOverrideOrigin(currentSelectedGameObject, topPanel);
	}

	private void OnSettingsChanged(GameSettingsSaveData settings)
	{
		SetImage();
	}

	public void OnGamepadSelectedChanged(bool value)
	{
		if (value)
		{
			_tooltipId = TooltipsLayer.ShowCard(this, showSelfInstead: true);
		}
		else
		{
			TooltipsLayer.Hide(_tooltipId);
		}
	}

	public void OnGamepadClick()
	{
		OnPointerClick(null);
	}
}
