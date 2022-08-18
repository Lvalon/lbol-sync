using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.Core.Units;

public class EnemyGroupEntry : IEnumerable<EnemyGroupEntry.EntrySource>, IEnumerable
{
	public class EntrySource
	{
		public Type Type { get; }

		public int RootIndex { get; }

		public EntrySource(Type type, int rootIndex)
		{
			Type = type;
			RootIndex = rootIndex;
		}
	}

	private readonly List<EntrySource> _entries = new List<EntrySource>();

	private List<EntrySource> _list;

	public string Id { get; }

	public EnemyType EnemyType { get; }

	public bool RollBossExhibit { get; }

	public string FormationName { get; }

	public Vector2 PlayerRootV2 { get; }

	public string PreBattleDialogName { get; }

	public string PostBattleDialogName { get; }

	public EnemyGroupEntry(string id, EnemyType enemyType, bool rollBossExhibit, string formationName = null, Vector2 playerRootV2 = default(Vector2), string preBattleDialogName = null, string postBattleDialogName = null)
	{
		bool flag = rollBossExhibit;
		Id = id;
		EnemyType = enemyType;
		RollBossExhibit = flag;
		FormationName = formationName;
		PlayerRootV2 = playerRootV2;
		PreBattleDialogName = preBattleDialogName;
		PostBattleDialogName = postBattleDialogName;
	}

	public void Add(Type type)
	{
		_entries.Add(new EntrySource(type, _entries.Count));
	}

	public void Add(Type type, int rootIndex)
	{
		_entries.Add(new EntrySource(type, rootIndex));
	}

	internal EnemyGroup Generate(GameRunController gameRun)
	{
		EnemyGroup enemyGroup = new EnemyGroup(Id, _entries, EnemyType, FormationName, PlayerRootV2, PreBattleDialogName, PostBattleDialogName);
		foreach (EnemyUnit item in enemyGroup)
		{
			item.EnterGameRun(gameRun);
		}
		return enemyGroup;
	}

	public IEnumerator<EntrySource> GetEnumerator()
	{
		return _entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public List<EntrySource> ToList()
	{
		if (_list != null)
		{
			return _list;
		}
		_list = Enumerable.Repeat<EntrySource>(null, 5).ToList();
		foreach (EntrySource entry in _entries)
		{
			if (_list[entry.RootIndex] != null)
			{
				throw new InvalidOperationException("'" + Id + "' has duplicated root index");
			}
			_list[entry.RootIndex] = entry;
		}
		return _list;
	}
}
