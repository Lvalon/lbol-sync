using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class JianruiSixiang : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.StatusEffectAdded, OnStatusEffectAdded);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if ((args.Effect is Benwo || args.Effect is Chaowo || args.Effect is Dunwu) && Zone == CardZone.Discard)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<Reflect>(Value1);
	}
}
