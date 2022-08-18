using System;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class SpawnEnemyAction : SimpleEventBattleAction<UnitEventArgs>
{
	private readonly EnemyUnit _spawner;

	private readonly Type _enemyType;

	private readonly int _rootIndex;

	private readonly bool _isServant;

	public float OccupationTime { get; }

	public float FadeInDelay { get; }

	public SpawnEnemyAction(EnemyUnit spawner, Type enemyType, int rootIndex, float occupationTime = 0f, float fadeInDelay = 0.3f, bool isServant = true)
	{
		Args = new UnitEventArgs();
		_spawner = spawner;
		_enemyType = enemyType;
		_rootIndex = rootIndex;
		OccupationTime = occupationTime;
		FadeInDelay = fadeInDelay;
		_isServant = isServant;
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.EnemySpawning);
	}

	protected override void MainPhase()
	{
		Args.Unit = Battle.Spawn(_spawner, _enemyType, _rootIndex, _isServant);
		Args.IsModified = true;
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.EnemySpawned);
	}
}
[ActionViewerType(typeof(SpawnEnemyAction))]
public sealed class SpawnEnemyAction<TEnemyUnit> : SpawnEnemyAction where TEnemyUnit : EnemyUnit
{
	public SpawnEnemyAction(EnemyUnit spawner, int rootIndex, float occupationTime = 0f, float fadeInDelay = 0.3f, bool isServant = true)
		: base(spawner, typeof(TEnemyUnit), rootIndex, occupationTime, fadeInDelay, isServant)
	{
	}
}
