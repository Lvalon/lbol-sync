using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ShopPanel : UiPanel<ShopStation>
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private Image box;

	[SerializeField]
	private GameObject shopBoard;

	[SerializeField]
	private Image cover;

	[SerializeField]
	private Image effect;

	[SerializeField]
	private List<ShopCard> shopCardList;

	[SerializeField]
	private List<ShopExhibit> shopExhibitList;

	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private GameObject cardServiceRoot;

	[SerializeField]
	private GameObject soldOutRoot;

	[SerializeField]
	private Button cardServiceButton;

	[SerializeField]
	private Button upgradeButton;

	[SerializeField]
	private Button removeButton;

	[SerializeField]
	private TextMeshProUGUI upgradePrice;

	[SerializeField]
	private TextMeshProUGUI removePrice;

	[SerializeField]
	private RectTransform talkRoot;

	[SerializeField]
	private Image talkImage;

	[SerializeField]
	private RectTransform talkActor;

	[SerializeField]
	private TextMeshProUGUI talkText;

	private bool _quotedSomething;

	public static readonly Color EnoughColor = Color.white;

	public static readonly Color NotEnoughColor = new Color(1f, 0.5f, 0.5f);

	public static readonly Color Discount = Color.green;

	private IList<string> _boughtQuotes;

	private IList<string> _cantAffordQuotes;

	private IList<string> _welcomeQuotes;

	private CardWidget _bufferedCardWidget;

	private GamepadNavigationOrigin _gamepadNavigationOrigin;

	private bool _interactable;

	private float _animationStartTime;

	private const float ShopOpenAnimationDuration = 1f;

	private bool _showDetailCardService;

	private const float ShakeS = 200f;

	private const int ShakeV = 20;

	private const float StartScale = 1.4f;

	private const float DownTime = 0.4f;

	private const float VibrationTime = 0.2f;

	private const float CoverTime = 0.4f;

	private const float TalkAmp = 10f;

	private const float TalkQuarterTime = 0.5f;

	private const float FadeTime = 0.2f;

	private bool _talkShowing;

	private static int MaxCardCount => 10;

	private static int MaxExhibitCount => 3;

	public override PanelLayer Layer => PanelLayer.Bottom;

	private ShopStation ShopStation { get; set; }

	public bool LockedByInteractionMinimized { get; set; }

	public bool CanPurchase
	{
		get
		{
			if (_interactable)
			{
				return Time.unscaledTime - _animationStartTime > 1f;
			}
			return false;
		}
	}

	public bool ShowDetailCardService
	{
		get
		{
			return _showDetailCardService;
		}
		set
		{
			_showDetailCardService = value;
			upgradeButton.gameObject.SetActive(value);
			removeButton.gameObject.SetActive(value);
		}
	}

	public void Awake()
	{
		foreach (var item5 in shopCardList.WithIndices())
		{
			int item = item5.index;
			ShopCard item2 = item5.elem;
			item2.ShopPanel = this;
			item2.Index = item;
		}
		foreach (var item6 in shopExhibitList.WithIndices())
		{
			int item3 = item6.index;
			ShopExhibit item4 = item6.elem;
			item4.ShopPanel = this;
			item4.Index = item3;
		}
		returnButton.onClick.AddListener(OnReturnButtonClicked);
		cardServiceButton.onClick.AddListener(OnCardServiceClicked);
		upgradeButton.onClick.AddListener(OnUpgradeClicked);
		removeButton.onClick.AddListener(OnRemoveClicked);
		SimpleTooltipSource.CreateWithGeneralKeyAndArgs(upgradeButton.gameObject, "Shop.Upgrade", "Shop.UpgradeTooltip", 50).WithPosition(TooltipDirection.Left, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKeyAndArgs(removeButton.gameObject, "Shop.Remove", "Shop.RemoveTooltip", 25).WithPosition(TooltipDirection.Left, TooltipAlignment.Max);
		Close();
	}

	public override void OnLocaleChanged()
	{
		_welcomeQuotes = "Shop.WelcomeQuotes".LocalizeStrings();
		_boughtQuotes = "Shop.BoughtQuotes".LocalizeStrings();
		_cantAffordQuotes = "Shop.CantAffordQuotes".LocalizeStrings();
		SetCardServicePrice();
	}

	private void SetCardServicePrice()
	{
		if (GameRun != null)
		{
			upgradePrice.text = string.Format("Shop.ShopUpgradePrice".Localize(), GameRun.UpgradeDeckCardPrice);
			removePrice.text = string.Format("Shop.ShopRemovePrice".Localize(), GameRun.RemoveDeckCardPrice);
			bool flag = GameRun.Money >= GameRun.UpgradeDeckCardPrice;
			upgradePrice.color = (flag ? EnoughColor : NotEnoughColor);
			flag = GameRun.Money >= GameRun.RemoveDeckCardPrice;
			removePrice.color = (flag ? EnoughColor : NotEnoughColor);
		}
	}

	protected override void OnShowing(ShopStation shopStation)
	{
		ShopStation = shopStation;
		_quotedSomething = false;
		SetShop();
		_interactable = false;
		GameMaster.ShowPoseAnimation = false;
		UiManager.GetPanel<VnPanel>().SetNextButton(active: false, 0);
	}

	protected override void OnShown()
	{
		StartCoroutine(CoShowAnimation());
	}

	private IEnumerator CoShowAnimation()
	{
		_animationStartTime = Time.unscaledTime;
		Transform target = box.transform;
		box.gameObject.SetActive(value: true);
		cover.DOColor(Color.white, 0.3f).From(Color.black).SetEase(Ease.InSine)
			.SetAutoKill(autoKillOnCompletion: true);
		box.DOColor(Color.white, 0.3f).From(Color.black).SetEase(Ease.InSine)
			.SetAutoKill(autoKillOnCompletion: true);
		target.DOScale(Vector3.one, 0.4f).From(new Vector3(1.4f, 1.4f, 1f)).SetEase(Ease.InQuad)
			.SetAutoKill(autoKillOnCompletion: true);
		target.DOLocalMoveY(0f, 0.4f).From(200f).SetEase(Ease.InSine)
			.SetAutoKill(autoKillOnCompletion: true);
		yield return new WaitForSecondsRealtime(0.4f);
		AudioManager.PlayUi("WoodBoxDrop");
		effect.gameObject.SetActive(value: true);
		effect.transform.DOScale(new Vector3(10f, 10f), 0.2f).From(new Vector3(6f, 6f)).OnComplete(() =>
		{
			effect.gameObject.SetActive(value: false);
		})
			.SetAutoKill(autoKillOnCompletion: true);
		effect.DOFade(0f, 0.2f).From(1f).SetAutoKill(autoKillOnCompletion: true);
		root.DOShakePosition(0.2f, 200f, 20).SetAutoKill(autoKillOnCompletion: true);
		yield return new WaitForSecondsRealtime(0.2f);
		shopBoard.SetActive(value: true);
		yield return cover.transform.DOLocalMoveX(3840f, 0.4f).WaitForCompletion();
		cover.gameObject.SetActive(value: false);
		if (GameMaster.ShowBriefHint && GameMaster.ShouldShowHint("XCost"))
		{
			ShopCard shopCard = shopCardList.FirstOrDefault((ShopCard w) => w.Card.IsXCost);
			if ((object)shopCard != null)
			{
				yield return UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
				{
					HintKey = "XCost",
					Target = shopCard.CardRectTransform,
					CopyedGameObject = shopCard.CloneCardWidget().RectTransform
				});
			}
		}
		if (GameMaster.ShowDetailedHint && GameMaster.ShouldShowHint("AbilityCard"))
		{
			ShopCard shopCard2 = shopCardList.FirstOrDefault((ShopCard w) => w.Card.CardType == CardType.Ability);
			if ((object)shopCard2 != null)
			{
				yield return UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
				{
					HintKey = "AbilityCard",
					Target = shopCard2.CardRectTransform,
					CopyedGameObject = shopCard2.CloneCardWidget().RectTransform
				});
			}
		}
		if (GameMaster.ShowDetailedHint && GameMaster.ShouldShowHint("FriendCard"))
		{
			ShopCard shopCard3 = shopCardList.FirstOrDefault((ShopCard w) => w.Card.CardType == CardType.Friend);
			if ((object)shopCard3 != null)
			{
				yield return UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
				{
					HintKey = "FriendCard",
					Target = shopCard3.CardRectTransform,
					CopyedGameObject = shopCard3.CloneCardWidget().RectTransform
				});
			}
		}
		if (GameMaster.ShowBriefHint && GameMaster.ShouldShowHint("ToolCard"))
		{
			ShopCard shopCard4 = shopCardList.FirstOrDefault((ShopCard w) => w.Card.CardType == CardType.Tool);
			if ((object)shopCard4 != null)
			{
				yield return UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
				{
					HintKey = "ToolCard",
					Target = shopCard4.CardRectTransform,
					CopyedGameObject = shopCard4.CloneCardWidget().RectTransform
				});
			}
		}
		_interactable = true;
		RefreshGamepadShopSelection(selectIfCurrentOutside: true);
		yield return new WaitForSecondsRealtime(2f);
		if (!_quotedSomething)
		{
			QuoteWelcome();
		}
	}

	protected override void OnHiding()
	{
		ClearShopGamepadOrigin();
		HideQuote();
	}

	protected override void OnHided()
	{
		Clear();
		Close();
		ShopStation = null;
		UiManager.GetPanel<VnPanel>().SetNextButton(active: true);
		if ((bool)_bufferedCardWidget)
		{
			UnityEngine.Object.Destroy(_bufferedCardWidget.gameObject);
		}
		GameMaster.ShowPoseAnimation = true;
	}

	private void Close()
	{
		cover.transform.localPosition = Vector3.zero;
		box.gameObject.SetActive(value: false);
		shopBoard.SetActive(value: false);
		cover.gameObject.SetActive(value: true);
		effect.gameObject.SetActive(value: false);
		talkRoot.gameObject.SetActive(value: false);
	}

	public void SetShopAfterBuying()
	{
		int money = ShopStation.GameRun.Money;
		int num = Math.Min(ShopStation.ShopCards.Count, MaxCardCount);
		_ = ShopStation.DiscountCardNo;
		for (int i = 0; i < num; i++)
		{
			ShopItem<Card> shopItem = ShopStation.ShopCards[i];
			if (shopItem != null && !shopItem.IsSoldOut)
			{
				if (shopItem.Content != shopCardList[i].Card)
				{
					shopCardList[i].SetCard(shopItem.Content, shopItem.Price, money >= shopItem.Price, shopItem.IsDiscounted);
				}
				else
				{
					shopCardList[i].SetPrice(shopItem.Price, money >= shopItem.Price, shopItem.IsDiscounted);
				}
			}
		}
		int num2 = Math.Min(ShopStation.ShopExhibits.Count, 3);
		for (int j = 0; j < num2; j++)
		{
			ShopItem<Exhibit> shopItem2 = ShopStation.ShopExhibits[j];
			if (shopItem2 != null && !shopItem2.IsSoldOut)
			{
				if (shopItem2.Content != shopExhibitList[j].Exhibit)
				{
					shopExhibitList[j].SetExhibit(shopItem2.Content, shopItem2.Price, money >= shopItem2.Price);
				}
				else
				{
					shopExhibitList[j].SetPrice(shopItem2.Price, money >= shopItem2.Price);
				}
			}
		}
		SetCardService();
		RefreshGamepadShopSelection(selectIfCurrentOutside: false);
	}

	private void SetShop()
	{
		int money = ShopStation.GameRun.Money;
		if (ShopStation.ShopCards.Count > MaxCardCount)
		{
			Debug.LogWarning("there's too many shopCards to show.");
		}
		for (int i = 0; i < MaxCardCount; i++)
		{
			ShopItem<Card> shopItem = ShopStation.ShopCards[i];
			if (shopItem != null)
			{
				if (shopItem.IsSoldOut)
				{
					shopCardList[i].ViewBought();
				}
				else
				{
					shopCardList[i].SetCard(shopItem.Content, shopItem.Price, money >= shopItem.Price, shopItem.IsDiscounted);
				}
			}
			else
			{
				shopCardList[i].ViewBought();
			}
		}
		if (ShopStation.ShopExhibits.Count > MaxExhibitCount)
		{
			Debug.LogWarning("there's too many shopExhibits to show.");
		}
		for (int j = 0; j < MaxExhibitCount; j++)
		{
			ShopItem<Exhibit> shopItem2 = ShopStation.ShopExhibits[j];
			if (shopItem2 != null)
			{
				if (shopItem2.IsSoldOut)
				{
					shopExhibitList[j].Close();
				}
				else if (shopItem2.Content != shopExhibitList[j].Exhibit)
				{
					shopExhibitList[j].SetExhibit(shopItem2.Content, shopItem2.Price, money >= shopItem2.Price);
				}
				else
				{
					shopExhibitList[j].SetExhibit(shopItem2.Content, shopItem2.Price, money >= shopItem2.Price);
				}
			}
			else
			{
				shopExhibitList[j].Close();
			}
		}
		ShowDetailCardService = false;
		SetCardService();
	}

	private void SetCardService()
	{
		if (ShopStation.CanUseCardService)
		{
			cardServiceRoot.SetActive(value: true);
			soldOutRoot.SetActive(value: false);
			SetCardServicePrice();
		}
		else
		{
			cardServiceRoot.SetActive(value: false);
			soldOutRoot.SetActive(value: true);
		}
	}

	private void RefreshGamepadShopSelection(bool selectIfCurrentOutside)
	{
		GameObject firstGamepadTarget = GetFirstGamepadTarget();
		if (firstGamepadTarget == null)
		{
			ClearShopGamepadOrigin();
			return;
		}
		SetShopGamepadOrigin(firstGamepadTarget);
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad && selectIfCurrentOutside && !IsCurrentSelectedInShop())
		{
			GamepadNavigationManager.AsnycSelectGameObject(firstGamepadTarget, forceAsnyc: true);
		}
	}

	private GameObject GetFirstGamepadTarget()
	{
		foreach (ShopCard shopCard in shopCardList)
		{
			GameObject gamepadTarget = shopCard.GamepadTarget;
			if (gamepadTarget != null && gamepadTarget.activeInHierarchy)
			{
				return gamepadTarget;
			}
		}
		if (cardServiceButton.gameObject.activeInHierarchy && cardServiceButton.interactable)
		{
			return cardServiceButton.gameObject;
		}
		if (returnButton.gameObject.activeInHierarchy && returnButton.interactable)
		{
			return returnButton.gameObject;
		}
		return null;
	}

	private bool IsCurrentSelectedInShop()
	{
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if (gameObject != null)
		{
			return gameObject.transform.IsChildOf(transform);
		}
		return false;
	}

	private void SetShopGamepadOrigin(GameObject target)
	{
		if (_gamepadNavigationOrigin != null && _gamepadNavigationOrigin.gameObject != target)
		{
			GamepadNavigationManager.RemoveOrigin(_gamepadNavigationOrigin);
			UnityEngine.Object.Destroy(_gamepadNavigationOrigin);
			_gamepadNavigationOrigin = null;
		}
		if (_gamepadNavigationOrigin == null)
		{
			_gamepadNavigationOrigin = target.GetComponent<GamepadNavigationOrigin>();
			if (_gamepadNavigationOrigin == null)
			{
				_gamepadNavigationOrigin = target.AddComponent<GamepadNavigationOrigin>();
			}
		}
		_gamepadNavigationOrigin.enabled = true;
	}

	private void ClearShopGamepadOrigin()
	{
		if (!(_gamepadNavigationOrigin == null))
		{
			GamepadNavigationManager.RemoveOrigin(_gamepadNavigationOrigin);
			UnityEngine.Object.Destroy(_gamepadNavigationOrigin);
			_gamepadNavigationOrigin = null;
		}
	}

	private void Clear()
	{
		foreach (ShopCard shopCard in shopCardList)
		{
			shopCard.ViewBought();
		}
		foreach (ShopExhibit shopExhibit in shopExhibitList)
		{
			shopExhibit.Close();
		}
	}

	public void BuyCard(int index)
	{
		if (!CanPurchase || LockedByInteractionMinimized)
		{
			return;
		}
		int money = ShopStation.GameRun.Money;
		ShopItem<Card> shopItem = ShopStation.ShopCards[index];
		if (shopItem != null)
		{
			ShopCard shopCard = shopCardList[index];
			_bufferedCardWidget = shopCard.CloneCardWidget(root);
			ShopStation.BuyCard(shopItem);
			if ((bool)_bufferedCardWidget)
			{
				Debug.LogWarning("[ShopPanel] buffered card for " + shopItem.Content.DebugName + " is not taken");
				UnityEngine.Object.Destroy(_bufferedCardWidget.gameObject);
				_bufferedCardWidget = null;
			}
			QuoteBought();
			ShopItem<Card> shopItem2 = ShopStation.ShopCards[index];
			if (shopItem != shopItem2)
			{
				shopCard.SetCard(shopItem2.Content, shopItem2.Price, money >= shopItem2.Price);
			}
			else
			{
				shopCard.ViewBought();
			}
			SetShopAfterBuying();
		}
	}

	public Vector3 GetExhibitPosition(int index)
	{
		return shopExhibitList[index].transform.position;
	}

	public void BuyExhibit(int index)
	{
		if (CanPurchase && !LockedByInteractionMinimized)
		{
			ShopItem<Exhibit> shopItem = ShopStation.ShopExhibits[index];
			if (shopItem != null)
			{
				StartCoroutine(CoBuyExhibit(shopItem, index));
			}
		}
	}

	private IEnumerator CoBuyExhibit(ShopItem<Exhibit> exhibitItem, int index)
	{
		yield return ShopStation.BuyExhibitRunner(exhibitItem);
		QuoteBought();
		ShopItem<Exhibit> shopItem = ShopStation.ShopExhibits[index];
		if (exhibitItem == shopItem)
		{
			shopExhibitList[index].Close();
		}
		SetShopAfterBuying();
	}

	private void OnReturnButtonClicked()
	{
		if (CanPurchase && !LockedByInteractionMinimized)
		{
			AudioManager.PlayUi("WoodClick");
			Hide();
		}
	}

	private void OnCardServiceClicked()
	{
		ShowDetailCardService = !ShowDetailCardService;
		AudioManager.Button((!ShowDetailCardService) ? 1 : 0);
		GameObject gameObject = GameObject.Find("EventSystem");
		if (gameObject != null && Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			gameObject.GetComponent<EventSystem>().SetSelectedGameObject(null);
		}
	}

	private void OnUpgradeClicked()
	{
		if (!LockedByInteractionMinimized)
		{
			if (GameRun.Money >= ShopStation.UpgradeDeckCardPrice)
			{
				StartCoroutine(CoUpgradeCard());
				AudioManager.Button();
			}
			else
			{
				QuoteCantAfford();
				AudioManager.PlayUi("NoMoney");
			}
		}
	}

	private void OnRemoveClicked()
	{
		if (!LockedByInteractionMinimized)
		{
			if (GameRun.Money >= ShopStation.RemoveDeckCardPrice)
			{
				StartCoroutine(CoRemoveCard());
				AudioManager.Button();
			}
			else
			{
				QuoteCantAfford();
				AudioManager.PlayUi("NoMoney");
			}
		}
	}

	public IEnumerator CoUpgradeCard()
	{
		ShowCardsPanel panel = UiManager.GetPanel<ShowCardsPanel>();
		yield return panel.ShowAsync(new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = "Cards.UpgradeTips".LocalizeFormat(),
			Cards = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade).ToList(),
			CanCancel = true,
			InteractionType = InteractionType.Upgrade
		});
		if (!panel.IsCanceled)
		{
			Card selectedCard = panel.SelectedCard;
			ShopStation.UpgradeDeckCard(selectedCard);
			QuoteBought();
			AudioManager.PlayUi("Bought");
			SetShopAfterBuying();
		}
	}

	public IEnumerator CoRemoveCard()
	{
		ShowCardsPanel panel = UiManager.GetPanel<ShowCardsPanel>();
		yield return panel.ShowAsync(new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = "Cards.RemoveTips".LocalizeFormat(),
			Cards = GameRun.BaseDeckRemovable.ToList(),
			CanCancel = true,
			InteractionType = InteractionType.Remove
		});
		if (!panel.IsCanceled)
		{
			Card selectedCard = panel.SelectedCard;
			ShopStation.RemoveDeckCard(selectedCard);
			QuoteBought();
			AudioManager.PlayUi("Bought");
			SetShopAfterBuying();
		}
	}

	public CardWidget ExtractBufferedCard()
	{
		if (!_bufferedCardWidget)
		{
			Debug.LogWarning("[RewardPanel] Cannot extract buffered card: no buffered card");
			return null;
		}
		CardWidget bufferedCardWidget = _bufferedCardWidget;
		_bufferedCardWidget = null;
		bufferedCardWidget.HideTooltip();
		return bufferedCardWidget;
	}

	private void QuoteWelcome()
	{
		int index = UnityEngine.Random.Range(0, _welcomeQuotes.Count);
		talkText.text = _welcomeQuotes[index];
		ShowQuote();
	}

	private void QuoteBought()
	{
		int index = UnityEngine.Random.Range(0, _boughtQuotes.Count);
		talkText.text = _boughtQuotes[index];
		ShowQuote();
	}

	public void QuoteCantAfford()
	{
		int index = UnityEngine.Random.Range(0, _cantAffordQuotes.Count);
		talkText.text = _cantAffordQuotes[index];
		ShowQuote();
	}

	private void ShowQuote()
	{
		if (_talkShowing)
		{
			HideQuote();
			StartCoroutine("ShowQuoteRunner");
		}
		else
		{
			StartCoroutine("ShowQuoteRunner");
		}
	}

	private IEnumerator ShowQuoteRunner()
	{
		_talkShowing = true;
		_quotedSomething = true;
		talkRoot.localPosition = new Vector3(UnityEngine.Random.Range(-1000, 1000), 1080f);
		talkActor.localPosition = Vector3.zero;
		talkRoot.gameObject.SetActive(value: true);
		talkImage.DOFade(1f, 0.2f).From(0f).SetAutoKill(autoKillOnCompletion: true);
		talkText.DOFade(1f, 0.2f).From(0f).SetAutoKill(autoKillOnCompletion: true);
		Sequence sequence = DOTween.Sequence();
		sequence.Append(talkActor.DOLocalMoveY(-10f, 0.5f).SetEase(Ease.OutSine).From(0f));
		sequence.Append(talkActor.DOLocalMoveY(0f, 0.5f).SetEase(Ease.InSine).From(-10f));
		sequence.Append(talkActor.DOLocalMoveY(10f, 0.5f).SetEase(Ease.OutSine).From(0f));
		sequence.Append(talkActor.DOLocalMoveY(0f, 0.5f).SetEase(Ease.InSine).From(10f)).SetAutoKill(autoKillOnCompletion: true);
		yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		talkImage.DOFade(0f, 0.2f).From(1f).SetAutoKill(autoKillOnCompletion: true);
		talkText.DOFade(0f, 0.2f).From(1f).OnComplete(HideQuote)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	private void HideQuote()
	{
		StopCoroutine("ShowQuoteRunner");
		talkActor.DOKill();
		talkImage.DOKill();
		talkText.DOKill();
		_talkShowing = false;
	}

	public void UI_EnterTalk()
	{
		HideQuote();
	}
}
