using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

[UsedImplicitly]
public sealed class YonglinUpgradeSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card.CanUpgradeAndPositive).ToList().SampleManyOrAll(Level, GameRun.BattleRng)
			.ToList();
		if (list.Count > 0)
		{
			NotifyActivating();
			yield return new UpgradeCardsAction(list);
		}
	}
}
