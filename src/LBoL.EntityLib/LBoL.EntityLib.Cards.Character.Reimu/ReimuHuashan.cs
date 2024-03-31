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

	public override bool Triggered
	{
		get
		{
			if (Active)
			{
				return Battle.HandZone.Any((Card card) => card != this && card.CardType == CardType.Ability);
			}
			return false;
		}
	}

	private bool Active
	{
		get
		{
			if (Battle != null)
			{
				return !Battle.BattleCardUsageHistory.Any((Card card) => card is ReimuHuashan reimuHuashan && reimuHuashan.GetMaxHp);
			}
			return true;
		}
	}

	public bool GetMaxHp { get; set; }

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
		List<Card> list = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = ((SelectCardInteraction)precondition)?.SelectedCards.FirstOrDefault();
		if (card != null)
		{
			yield return new ExileCardAction(card);
			yield return new GainPowerAction(Value2);
			if (Active && card.CardType == CardType.Ability)
			{
				GameRun.GainMaxHp(Value1);
				GetMaxHp = true;
			}
		}
	}
}
