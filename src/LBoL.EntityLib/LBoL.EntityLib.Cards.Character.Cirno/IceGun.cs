using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class IceGun : Card
{
	protected override void SetGuns()
	{
		CardGuns = new Guns(GunName, Value1);
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageDealing, OnPlayerDamageDealing, GameEventPriority.ConfigDefault);
	}

	private void OnPlayerDamageDealing(DamageDealingEventArgs args)
	{
		if (args.ActionSource == this && args.Targets != null && args.Targets.Any((Unit target) => target.HasStatusEffect<Cold>()))
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(Value2);
			args.AddModifier(this);
		}
	}
}
