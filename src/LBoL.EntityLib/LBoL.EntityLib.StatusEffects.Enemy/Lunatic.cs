using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class Lunatic : StatusEffect
{
	[UsedImplicitly]
	public ManaColor Color { get; set; } = ManaColor.Colorless;

	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Single(Color);

	protected override void OnAdded(Unit unit)
	{
		ManaColor color = ((unit is BlackFairy) ? ManaColor.Black : ((unit is WhiteFairy) ? ManaColor.White : ManaColor.Colorless));
		Color = color;
		ReactOwnerEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		yield return new GainManaAction(Mana);
	}
}
