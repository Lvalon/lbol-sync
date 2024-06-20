using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Red;

[UsedImplicitly]
public sealed class MogongAttack : Card
{
	private int CopiedDamage { get; set; }

	private int CopiedBlock { get; set; }

	protected override int AdditionalDamage
	{
		get
		{
			if (Battle == null || CopiedDamage <= 1)
			{
				return 0;
			}
			return CopiedDamage - 1;
		}
	}

	protected override int AdditionalBlock
	{
		get
		{
			if (Battle == null || CopiedBlock <= 1)
			{
				return 0;
			}
			return CopiedBlock - 1;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (Zone == CardZone.Hand)
		{
			Card card = args.Card;
			CardConfig config = card.Config;
			if (config.Damage.HasValue && card.RawDamage > 0)
			{
				CopiedDamage = Math.Max(args.Card.RawDamage, CopiedDamage);
			}
			if (config.Block.HasValue && card.RawBlock > 0)
			{
				CopiedBlock = Math.Max(args.Card.RawBlock, CopiedBlock);
			}
			if (config.Shield.HasValue && card.RawShield > 0)
			{
				CopiedBlock = Math.Max(args.Card.RawShield, CopiedBlock);
			}
			NotifyChanged();
		}
	}

	public override void OnLeaveHand()
	{
		base.OnLeaveHand();
		CopiedDamage = 0;
		CopiedBlock = 0;
		NotifyChanged();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction(cast: false);
		yield return AttackAction(selector);
	}
}
