using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class RSakuyaU1 : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Reshuffled, (GameEventArgs _) =>
		{
			if (Zone != CardZone.Hand && Zone != CardZone.Exile && Battle.HandZone.Count < 10)
			{
				React(new MoveCardAction(this, CardZone.Hand));
			}
		});
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return new ApplyStatusEffectAction<TempFirepower>(Battle.Player, Value1);
	}
}
