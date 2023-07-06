using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class InfinityGemsSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Count = 2;
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && !Owner.HasStatusEffect<DragonBallSe>() && Owner.IsAlive && Count != 0)
		{
			int count = Count - 1;
			Count = count;
			NotifyActivating();
			List<Card> list = new List<Card>();
			list.AddRange(Battle.DrawZone);
			list.AddRange(Battle.DiscardZone);
			list.AddRange(Battle.HandZone);
			Card[] exileCards = list.SampleMany(list.Count / 2, GameRun.EnemyBattleRng);
			yield return PerformAction.Animation(Owner, "skill1", 0.8f);
			yield return new ExileManyCardAction(exileCards);
		}
	}
}
