using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceLaser : Card
{
	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageDealing, OnDamageDealing);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.ActionSource == this)
		{
			Unit[] targets = args.Targets;
			if (targets != null && targets.Length > 0 && args.Targets[0].HasStatusEffect<Cold>())
			{
				args.DamageInfo = args.DamageInfo.MultiplyBy(DamageRate);
				args.AddModifier(this);
			}
		}
	}
}
