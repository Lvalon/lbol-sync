using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuHuashan : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	public override bool CanUse
	{
		get
		{
			if (Active)
			{
				return Battle.HandZone.Any((Card card) => card != this && card.CardType == CardType.Ability);
			}
			return true;
		}
	}

	public override string CantUseMessage => "ErrorChat.NoAbilityCardInHand".Localize();

	private bool Active
	{
		get
		{
			if (Battle != null)
			{
				return !Battle.BattleCardUsageHistory.Any((Card card) => card is ReimuHuashan);
			}
			return true;
		}
	}

	protected override string GetBaseDescription()
	{
		if (!Active)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	public override Interaction Precondition()
	{
		if (!Active || !CanUse)
		{
			return null;
		}
		List<Card> list = Battle.HandZone.Where((Card card) => card != this && card.CardType == CardType.Ability).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Active)
		{
			Card card = ((SelectCardInteraction)precondition)?.SelectedCards.FirstOrDefault();
			if (card != null)
			{
				yield return new ExileCardAction(card);
				GameRun.GainMaxHp(Value1);
				yield return new GainPowerAction(Value2);
			}
		}
	}
}
