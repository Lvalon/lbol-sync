using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.Core.Units;

public class EnemyGroup : IEnumerable<EnemyUnit>, IEnumerable
{
	private readonly List<EnemyUnit> _enemies;

	private int _index;

	public string Id { get; }

	public EnemyType EnemyType { get; }

	public string FormationName { get; }

	public Vector2 PlayerRootV2 { get; }

	public string PreBattleDialogName { get; }

	public string PostBattleDialogName { get; }

	public bool Hidden { get; }

	public float DebutTime { get; }

	public string Environment { get; }

	public int Count => _enemies.Count;

	public IEnumerable<EnemyUnit> Alives => _enemies.Where((EnemyUnit e) => e.IsAlive);

	public IEnumerable<EnemyUnit> Dyings => _enemies.Where((EnemyUnit e) => e.IsDying);

	public IEnumerable<EnemyUnit> Deads => _enemies.Where((EnemyUnit e) => e.IsDead);

	internal EnemyGroup(string id, IEnumerable<EnemyGroupEntry.EntrySource> entries, EnemyType enemyType, string formationName, Vector2 playerRootV2, string preBattleDialogName, string postBattleDialogName, bool hidden, float debutTime, string environment)
	{
		Id = id;
		_enemies = new List<EnemyUnit>();
		foreach (EnemyGroupEntry.EntrySource entry in entries)
		{
			EnemyUnit enemyUnit = TypeFactory<EnemyUnit>.CreateInstance(entry.Type);
			enemyUnit.Index = ++_index;
			enemyUnit.RootIndex = entry.RootIndex;
			_enemies.Add(enemyUnit);
		}
		EnemyType = enemyType;
		FormationName = formationName;
		PlayerRootV2 = playerRootV2;
		PreBattleDialogName = preBattleDialogName;
		PostBattleDialogName = postBattleDialogName;
		Hidden = hidden;
		DebutTime = debutTime;
		Environment = environment;
	}

	public IEnumerator<EnemyUnit> GetEnumerator()
	{
		return _enemies.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal void Add(EnemyUnit enemy)
	{
		enemy.Index = ++_index;
		_enemies.Add(enemy);
	}
}
