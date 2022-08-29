using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaGraze : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return BuffAction<Graze>(Value1);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Reshuffling, Reshuffling);
	}

	private IEnumerable<BattleAction> Reshuffling(GameEventArgs args)
	{
		if (Zone == CardZone.Discard)
		{
			yield return new MoveCardAction(this, CardZone.Hand);
		}
	}
}
