using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class DreamServant : StatusEffect
{
	private int TurnCounter { get; set; }

	public override string UnitEffectName => "DreamLoop";

	protected override void OnAdded(Unit unit)
	{
		TurnCounter = 0;
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
		ReactOwnerEvent(unit.TurnEnded, OnTurnEnded);
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		args.DamageInfo = args.DamageInfo.MultiplyBy(0);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		int turnCounter = TurnCounter + 1;
		TurnCounter = turnCounter;
		if (TurnCounter >= 2)
		{
			yield return new EscapeAction(Owner);
		}
	}
}
