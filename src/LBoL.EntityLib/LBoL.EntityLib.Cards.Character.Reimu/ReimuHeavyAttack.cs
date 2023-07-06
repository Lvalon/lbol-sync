using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class ReimuHeavyAttack : Card
{
	private int PlayerTotalFire
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.Player.TotalFirepower;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.DamageDealing, OnPlayerDamageDealing);
	}

	private void OnPlayerDamageDealing(DamageDealingEventArgs args)
	{
		if (args.ActionSource == this && args.DamageInfo.DamageType == DamageType.Attack && PlayerTotalFire > 0)
		{
			args.DamageInfo = args.DamageInfo.IncreaseBy(PlayerTotalFire * (Value1 - 1));
			args.AddModifier(this);
		}
	}
}
