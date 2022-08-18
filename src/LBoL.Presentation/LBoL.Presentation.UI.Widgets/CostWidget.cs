using LBoL.Base;
using LBoL.Core.Cards;
using LBoL.Core.Helpers;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CostWidget : MonoBehaviour
{
	public RectTransform rectTransform;

	[SerializeField]
	private TextMeshProUGUI costTmp;

	[SerializeField]
	private GameObject costTempChange;

	[SerializeField]
	private GameObject costUp;

	[SerializeField]
	private GameObject costDown;

	public void SetCost(Card card, bool hasEffect = true)
	{
		if (card.IsXCost)
		{
			ManaGroup xCostRequiredMana = card.XCostRequiredMana;
			if (xCostRequiredMana.IsEmpty)
			{
				costTmp.text = UiUtils.XCostText;
			}
			else
			{
				costTmp.text = UiUtils.XCostText + UiUtils.ManaGroupToText(xCostRequiredMana);
			}
		}
		else
		{
			ManaGroup cost = card.Cost;
			costTmp.text = UiUtils.ManaGroupToText(cost);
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
