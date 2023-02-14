using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class SihunYuSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
		React(FirstGain(unit));
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Owner is Seija { ItemCount: >=4 })
		{
			for (int i = 0; i < 5; i++)
			{
			}
		}
		return null;
	}

	private IEnumerable<BattleAction> FirstGain(Unit unit)
	{
		yield return PerformAction.EffectMessage(unit, "SeijaExhibitLoop", "OnPropertyChanged", this);
	}
}
