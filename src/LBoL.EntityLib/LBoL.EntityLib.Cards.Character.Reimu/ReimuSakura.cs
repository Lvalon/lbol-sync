using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.EntityLib.Cards.Neutral.Green;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuSakura : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
		HandleBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private void OnBattleStarted(GameEventArgs args)
	{
		if (Battle.CardExtraGrowAmount > 0)
		{
			DecreaseBaseCost(Mana * Battle.CardExtraGrowAmount);
		}
	}

	private void OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		StatusEffect effect = args.Effect;
		if (effect is YouxiangMoonSe)
		{
			DecreaseBaseCost(Mana * effect.Level);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return HealAction(Value1);
	}

	public override IEnumerable<BattleAction> AfterUseAction()
	{
		DecreaseBaseCost(Mana);
		return base.AfterUseAction();
	}
}
