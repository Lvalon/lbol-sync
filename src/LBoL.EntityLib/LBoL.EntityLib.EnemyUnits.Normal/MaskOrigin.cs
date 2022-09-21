using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public abstract class MaskOrigin : EnemyUnit
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<Servant>(this);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(PerformAction.Sfx("GhostSpawn"));
	}

	private IEnumerable<BattleAction> Debuff()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		if (EnemyBattleRng.NextInt(0, 1) == 0)
		{
			yield return new ApplyStatusEffectAction<TempFirepowerNegative>(Battle.Player, Count1);
		}
		else
		{
			yield return new ApplyStatusEffectAction<TempSpiritNegative>(Battle.Player, Count1);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if ((TurnCounter + RootIndex) % 3 == 0)
		{
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), Debuff());
		}
		else
		{
			yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, Damage2));
		}
	}
}
