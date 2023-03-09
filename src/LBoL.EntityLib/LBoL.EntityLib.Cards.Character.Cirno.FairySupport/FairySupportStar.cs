using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportStar : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		NotifyActivating();
		foreach (BattleAction item in DebuffAction<TempFirepowerNegative>(Battle.AllAliveEnemies, Value1))
		{
			yield return item;
		}
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return DebuffAction<LockedOn>(Battle.RandomAliveEnemy, Value2);
		}
	}
}
