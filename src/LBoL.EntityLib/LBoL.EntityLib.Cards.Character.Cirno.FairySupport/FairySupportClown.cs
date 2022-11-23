using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportClown : FairySupport
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.CardUsed, OnCardUsed);
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (args.ConsumingMana.Amount > 3)
		{
			NotifyActivating();
			NotifyChanged();
			DeltaValue1 += Value1;
		}
	}

	protected override IEnumerable<BattleAction> FairySupportActions(int times)
	{
		yield return new DamageAction(Battle.Player, Battle.RandomAliveEnemy, DamageInfo.Reaction(Value1));
	}
}
