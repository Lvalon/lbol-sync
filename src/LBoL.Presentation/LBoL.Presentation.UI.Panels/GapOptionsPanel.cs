using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.GapOptions;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Exhibits.Common;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

public class GapOptionsPanel : UiPanel<GapStation>
{
	[SerializeField]
	private TextMeshProUGUI header;

	[SerializeField]
	private TextMeshProUGUI info;

	[SerializeField]
	private GapOptionWidget template;

	[SerializeField]
	private Transform optionsLayout;

	[SerializeField]
	private AssociationList<GapOptionType, Sprite> spriteTable;

	[SerializeField]
	private Vector3 defaultOptionPos;

	[SerializeField]
	private Vector3 optionPadding;

	private bool _headerChanged;

	private Vector3 _headerPos;

	private GapStation _gapStation;

	private string _headerInitial;

	private IList<string> _headers;

	private readonly List<GapOptionWidget> _options = new List<GapOptionWidget>();

	private bool _selected;

	private bool _optionActive;

	public override PanelLayer Layer => PanelLayer.Bottom;

	public override void OnLocaleChanged()
	{
		_headerInitial = "Gap.HeaderInitial".Localize();
		_headers = "Gap.Headers".LocalizeStrings();
		foreach (GapOptionWidget option in _options)
		{
			option.OnLocalizeChanged();
		}
	}

	public void Awake()
	{
		info.alpha = 0f;
		_headerPos = header.transform.localPosition;
	}

	protected override void OnShowing(GapStation gapStation)
	{
		_gapStation = gapStation;
		header.text = _headerInitial;
		_headerChanged = false;
		_optionActive = true;
		List<GapOption> list = _gapStation.GapOptions.ToList();
		Vector3 vector = new Vector3(optionPadding.x + (float)(list.Count * 10), optionPadding.y);
		bool flag = list.Count > 4;
		foreach (var (num, gapOption) in list.WithIndices())
		{
			if (!spriteTable.TryGetValue(gapOption.Type, out var value))
			{
				Debug.LogError($"Cannot find sprite for GapOptionType {gapOption.Type}");
			}
			GapOptionWidget gapOptionWidget = Object.Instantiate(template, optionsLayout);
			_options.Add(gapOptionWidget);
			gapOptionWidget.Parent = this;
			gapOptionWidget.SetOption(gapOption, value);
			Vector3 vector2;
			if (flag)
			{
				vector2 = defaultOptionPos - new Vector3(500f, 0f, 0f) + vector * (num % 4) + new Vector3(900f, -200f) * (num / 4);
				gapOptionWidget.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
			}
			else
			{
				vector2 = defaultOptionPos + vector * num;
			}
			gapOptionWidget.transform.DOLocalMove(vector2, 1f).From(vector2 - new Vector3(4000f, 0f, 0f)).SetEase(Ease.OutCubic);
			gapOptionWidget.transform.SetAsFirstSibling();
			if (num == 0)
			{
				gapOptionWidget.gameObject.AddComponent<GamepadNavigationOrigin>();
			}
		}
	}

	protected override void OnHided()
	{
		_gapStation = null;
		optionsLayout.DestroyChildren();
		_options.Clear();
	}

	public IEnumerator WaitUntilOptionSelected()
	{
		_selected = false;
		return new WaitUntil(() => _selected);
	}

	public void SelectedAndHide()
	{
		_selected = true;
		Hide();
	}

	public void StartHoverOption(GapOption option)
	{
		if (!_headerChanged)
		{
			_headerChanged = true;
			int index = Random.Range(0, _headers.Count);
			header.text = _headers[index];
		}
		info.text = option.Description;
		info.DOFade(1f, 0.1f);
	}

	public void EndHoverOption()
	{
		info.DOFade(0f, 0.1f);
	}

	public void OptionClicked(GapOption option)
	{
		if (_optionActive)
		{
			switch (option.Type)
			{
			case GapOptionType.DrinkTea:
				DrinkTea(option);
				break;
			case GapOptionType.UpgradeCard:
				UpgradeCard(option);
				break;
			case GapOptionType.FindExhibit:
				FindExhibit();
				break;
			case GapOptionType.GetMoney:
				GetMoney();
				break;
			case GapOptionType.RemoveCard:
				RemoveCard();
				break;
			case GapOptionType.GetRareCard:
				InternalGetRareCard(option);
				break;
			case GapOptionType.UpgradeBaota:
				UpgradeBaota();
				break;
			default:
				Debug.LogWarning("Option " + option.Name + " doesn't work now!");
				SelectedAndHide();
				break;
			}
		}
	}

	private void DrinkTea(GapOption option)
	{
		_gapStation.DrinkTea((DrinkTea)option);
		SelectedAndHide();
	}

	private void UpgradeCard(GapOption option)
	{
		StartCoroutine(UpgradeCardRunner((UpgradeCard)option));
	}

	private IEnumerator UpgradeCardRunner(UpgradeCard upgradeCard)
	{
		ShowCardsPanel upgradeCardPanel = UiManager.GetPanel<ShowCardsPanel>();
		ShowCardsPayload payload = new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = "Cards.UpgradeTips".LocalizeFormat(),
			Cards = _gapStation.GameRun.BaseDeck.Where((Card card) => card.CanUpgrade).ToList(),
			CanCancel = true,
			InteractionType = InteractionType.Upgrade,
			Price = upgradeCard.Price,
			Money = GameRun.Money,
			PayCards = _gapStation.GameRun.BaseDeck.Where((Card card) => card.CanUpgrade && !card.IsBasic).ToList()
		};
		yield return upgradeCardPanel.ShowAsync(payload);
		if (!upgradeCardPanel.IsCanceled)
		{
			Card selectedCard = upgradeCardPanel.SelectedCard;
			_gapStation.GameRun.UpgradeDeckCards(new Card[1] { selectedCard });
			if (upgradeCard.Price > 0 && !selectedCard.IsBasic)
			{
				_gapStation.GameRun.ConsumeMoney(upgradeCard.Price);
				AudioManager.PlayUi("Bought");
			}
			SelectedAndHide();
		}
	}

	private void FindExhibit()
	{
		StartCoroutine(CoFindExhibit());
	}

	private IEnumerator CoFindExhibit()
	{
		_optionActive = false;
		yield return _gapStation.FindExhibitRunner();
		SelectedAndHide();
	}

	private void GetMoney()
	{
		GetMoney getMoney = _gapStation.GapOptions.OfType<GetMoney>().FirstOrDefault();
		if (getMoney != null)
		{
			_gapStation.GameRun.GainMoney(getMoney.Value, triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Gap
			});
		}
		SelectedAndHide();
	}

	private void RemoveCard()
	{
		StartCoroutine(RemoveCardRunner());
	}

	private IEnumerator RemoveCardRunner()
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
			_gapStation.GameRun.RemoveDeckCard(selectedCard);
			SelectedAndHide();
			AudioManager.PlayUi("Jingshen");
		}
	}

	private void InternalGetRareCard(GapOption option)
	{
		StartCoroutine(GetRareCardRunner(option));
	}

	private IEnumerator GetRareCardRunner(GapOption option)
	{
		foreach (GapOptionWidget option2 in _options)
		{
			option2.Active = false;
		}
		int value = ((GetRareCard)option).Value;
		Card[] cards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), value, applyFactors: true);
		GameRun.UpgradeNewDeckCardOnFlags(cards);
		SelectCardPanel panel = UiManager.GetPanel<SelectCardPanel>();
		yield return panel.ShowMiniSelect(new SelectCardPayload
		{
			Name = option.Name,
			Cards = cards,
			Min = 1,
			Max = 1,
			CanSkip = true,
			IsAddCardToDeck = true
		});
		if (!panel.IsCanceled)
		{
			Card card = panel.SelectedCards?.FirstOrDefault();
			if (card != null)
			{
				GameRun.AddDeckCard(card, triggerVisual: true, new VisualSourceData
				{
					SourceType = VisualSourceType.CardSelect
				});
				AudioManager.PlayUi("Faxiang");
			}
		}
		SelectedAndHide();
	}

	private void UpgradeBaota()
	{
		Baota exhibit = GameRun.Player.GetExhibit<Baota>();
		if (exhibit != null)
		{
			exhibit.GapOption();
			AudioManager.PlayUi("Baota");
		}
		else
		{
			Debug.LogError("[GapOptionPanel] Cannot upgrade Baota without Baota");
		}
		SelectedAndHide();
	}

	public Vector3 GetOptionPosition(int index)
	{
		return _options.TryGetValue(index)?.transform.position ?? transform.TransformPoint(Vector3.zero);
	}
}
