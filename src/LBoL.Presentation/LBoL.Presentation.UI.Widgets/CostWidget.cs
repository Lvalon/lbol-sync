using LBoL.Base;
using LBoL.Core.Cards;
using LBoL.Core.Helpers;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CostWidget : MonoBehaviour
{
	private const float RegularCostFontSize = 48.3f;

	private const float LowResolutionCostFontSize = 65.3f;

	public RectTransform rectTransform;

	[SerializeField]
	private GameObject costParent;

	[SerializeField]
	private TextMeshProUGUI costTmp;

	[SerializeField]
	private GameObject costTempChange;

	[SerializeField]
	private GameObject costUp;

	[SerializeField]
	private GameObject costDown;

	[SerializeField]
	private GameObject loyaltyParent;

	[SerializeField]
	private TextMeshProUGUI loyaltyTmp;

	private bool _showLoyalty;

	public bool ShowLoyalty
	{
		get
		{
			return _showLoyalty;
		}
		set
		{
			if (_showLoyalty != value)
			{
				_showLoyalty = value;
				if (_showLoyalty)
				{
					costParent.SetActive(value: false);
					loyaltyParent.SetActive(value: true);
				}
				else
				{
					costParent.SetActive(value: true);
					loyaltyParent.SetActive(value: false);
				}
			}
		}
	}

	private void Awake()
	{
		ApplyPresentationSettings();
	}

	private void OnEnable()
	{
		ApplyPresentationSettings();
	}

	private void ApplyPresentationSettings()
	{
		if (costTmp != null)
		{
			costTmp.fontSize = (PlatformPresentationSettings.isLowResolution ? 65.3f : 48.3f);
		}
	}

	public void SetCost(Card card, bool hasEffect = true)
	{
		ApplyPresentationSettings();
		ShowLoyalty = card.Summoned;
		if (card.Summoned)
		{
			loyaltyTmp.text = card.Loyalty.ToString();
		}
		else if (card.IsXCost)
		{
			ManaGroup xCostRequiredMana = card.XCostRequiredMana;
			if (xCostRequiredMana.IsEmpty)
			{
				costTmp.text = UiUtils.XCostText;
			}
			else
			{
				costTmp.text = UiUtils.XCostText + UiUtils.ManaGroupToText(xCostRequiredMana, GameMaster.IsLoopOrder);
			}
		}
		else
		{
			ManaGroup cost = card.Cost;
			costTmp.text = UiUtils.ManaGroupToText(cost, GameMaster.IsLoopOrder);
			costUp.SetActive(hasEffect && IsCostUp(card.Cost, card.ConfigCost));
			costDown.SetActive(hasEffect && IsCostDown(card.Cost, card.ConfigCost));
			costTempChange.SetActive(hasEffect && card.Cost + card.AuraCost != card.BaseCost);
		}
	}

	private static bool IsCostUp(ManaGroup cost, ManaGroup baseCose)
	{
		int num = cost.Amount.CompareTo(baseCose.Amount);
		if (num <= 0)
		{
			if (num == 0)
			{
				return cost.Any < baseCose.Any;
			}
			return false;
		}
		return true;
	}

	private static bool IsCostDown(ManaGroup cost, ManaGroup baseCose)
	{
		int num = cost.Amount.CompareTo(baseCose.Amount);
		if (num <= 0)
		{
			if (num == 0)
			{
				return cost.Any > baseCose.Any;
			}
			return true;
		}
		return false;
	}
}
