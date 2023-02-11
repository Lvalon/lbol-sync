using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuSakura : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
	}

	private void OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		StatusEffect effect = args.Effect;
		if (effect is YouxiangGrowSe)
		{
			DecreaseBaseCost(Mana * effect.Level);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return HealAction(Value1);
	}

	public override BattleAction AfterUseAction()
	{
		DecreaseBaseCost(Mana);
		return base.AfterUseAction();
	}
}
