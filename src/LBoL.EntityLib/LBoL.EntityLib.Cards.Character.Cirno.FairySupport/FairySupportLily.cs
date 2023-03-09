using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportLily : Card
{
	[UsedImplicitly]
	public ManaGroup ExileMana => Mana * 2;

	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new GainManaAction(Mana);
		}
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new GainManaAction(ExileMana);
		}
	}
}
