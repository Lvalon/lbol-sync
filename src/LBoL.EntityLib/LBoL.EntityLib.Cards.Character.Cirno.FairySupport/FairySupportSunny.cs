using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Character.Cirno.FairySupport;

[UsedImplicitly]
public sealed class FairySupportSunny : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageDealing, OnDamageDealing);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (Zone == CardZone.Hand && args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.IncreaseBy(Value1);
			args.AddModifier(this);
		}
	}

	public override IEnumerable<BattleAction> OnExile(CardZone srcZone)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return BuffAction<Firepower>(Value1);
		}
	}
}
