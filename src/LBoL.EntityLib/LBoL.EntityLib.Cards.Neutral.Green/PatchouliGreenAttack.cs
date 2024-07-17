using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class PatchouliGreenAttack : Card
{
	public override bool Triggered => CanUse;

	public override bool CanUse => BattleAmount > BaseAmount;

	[UsedImplicitly]
	public int BattleAmount
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return Battle.BattleMana.Amount;
		}
	}

	[UsedImplicitly]
	public int BaseAmount => GameRun.BaseMana.Amount;

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(battle.ManaGained, (ManaEventArgs _) =>
		{
			NotifyChanged();
		});
		HandleBattleEvent(battle.ManaLost, (ManaEventArgs _) =>
		{
			NotifyChanged();
		});
	}
}
