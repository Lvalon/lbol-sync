using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;

namespace LBoL.Core.Units;

public class BattleSet : GameEntity, IEnumerable<EnemyUnit>, IEnumerable
{
	private readonly List<EnemyUnit> _enemies = new List<EnemyUnit>();

	private int _index;

	public readonly Vector2 PlayerRootV2 = new Vector2(-4f, 0.5f);

	public EnemyGroupConfig Config { get; private set; }

	internal override GameEventPriority DefaultEventPriority => GameEventPriority.ConfigDefault;

	public EnemyType EnemyType => Config.EnemyType;

	public string FormationName => Config.FormationName;

	public string PreBattleDialogName => Config.PreBattleDialogName;

	public string PostBattleDialogName => Config.PostBattleDialogName;

	public float DebutTime => Config.DebutTime;

	public int Count => _enemies.Count;

	public IEnumerable<EnemyUnit> Alives => _enemies.Where((EnemyUnit e) => e.IsAlive);

	protected override string LocalizeProperty(string key, bool decorated = false, bool required = true)
	{
		return TypeFactory<BattleSet>.LocalizeProperty(Id, key, decorated, required);
	}

	public override void Initialize()
	{
		base.Initialize();
		Config = EnemyGroupConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find battle-set config for " + Id);
		}
		GenerateEnemies();
	}

	protected virtual void GenerateEnemies()
	{
		foreach (var (rootIndex, text) in Config.Enemies.WithIndices())
		{
			if (text != "Empty")
			{
				EnemyUnit enemyUnit = Library.CreateEnemyUnit(text);
				enemyUnit.RootIndex = rootIndex;
				_enemies.Add(enemyUnit);
			}
		}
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
