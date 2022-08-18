using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class NextTurnLoseRandomMana : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		ManaGroup value = ManaGroup.Empty;
		if (Level > 0 && Battle.BattleMana.Amount > 0)
		{
			if (Level >= Battle.BattleMana.Amount)
			{
				value = Battle.BattleMana;
			}
			else
			{
				ManaColor[] array = Battle.BattleMana.EnumerateComponents().SampleManyOrAll(Level, GameRun.BattleRng);
				foreach (ManaColor color in array)
				{
					value += ManaGroup.Single(color);
				}
			}
		}
		yield return new LoseManaAction(value);
		yield return new RemoveStatusEffectAction(this);
	}
}
