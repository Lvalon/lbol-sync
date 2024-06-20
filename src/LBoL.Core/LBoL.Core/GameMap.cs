using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core.Stations;
using UnityEngine;

namespace LBoL.Core;

public class GameMap
{
	public enum UiType
	{
		SingleRoute,
		ThreeRoute,
		NormalGame
	}

	private readonly List<MapNode> _path = new List<MapNode>();

	public MapNode[,] Nodes { get; }

	public IEnumerable<MapNode> AllNodes => from MapNode node in Nodes
		where node != null
		select node;

	public MapNode StartNode { get; private set; }

	public MapNode EndNode { get; private set; }

	public MapNode BossNode { get; private set; }

	public UiType Type { get; }

	public string BossId { get; }

	public int Levels => Nodes.GetLength(0);

	public int Width => Nodes.GetLength(1);

	public MapNode VisitingNode { get; private set; }

	public IReadOnlyList<MapNode> Path => _path.AsReadOnly();

	private GameMap(int maxLevels, int maxLevelNotes, UiType type, [CanBeNull] string bossId)
	{
		Type = type;
		BossId = bossId;
		Nodes = new MapNode[maxLevels, maxLevelNotes];
	}

	public void EnterNode(MapNode node, bool freeMove, bool forced)
	{
		if (!forced && node.Status != MapNodeStatus.Active && node.Status != MapNodeStatus.CrossActive)
		{
			throw new InvalidOperationException(string.Format("Entering MapNode ({0}, {1}) status {2} != {3}", node.X, node.Y, node.Status, "Active"));
		}
		if (VisitingNode != null)
		{
			if (VisitingNode.Status != MapNodeStatus.Visiting)
			{
				throw new InvalidOperationException($"Leaving MapNode({node.X}, {node.Y}) is visiting");
			}
			if (!forced && !freeMove && !VisitingNode.FollowerList.Contains(node.Y))
			{
				throw new InvalidOperationException($"Entering MapNode({node.X}, {node.Y}) is not neighbor of MapNode({VisitingNode.X}, {VisitingNode.Y})");
			}
			VisitingNode.Status = MapNodeStatus.Visited;
		}
		node.Status = MapNodeStatus.Visiting;
		int num = VisitingNode?.X ?? 0;
		int x = node.X;
		for (int i = num; i < x; i++)
		{
			for (int num2 = 0; num2 < Width; num2++)
			{
				MapNode mapNode = Nodes[i, num2];
				bool flag;
				if (mapNode != null)
				{
					MapNodeStatus status = mapNode.Status;
					if ((uint)status <= 2u)
					{
						flag = true;
						goto IL_016b;
					}
				}
				flag = false;
				goto IL_016b;
				IL_016b:
				if (flag)
				{
					mapNode.Status = MapNodeStatus.Passed;
				}
			}
		}
		for (int j = 0; j < Width; j++)
		{
			if (j != node.Y)
			{
				MapNode mapNode2 = Nodes[x, j];
				if (mapNode2 != null)
				{
					mapNode2.Status = MapNodeStatus.Passed;
				}
			}
		}
		VisitingNode = node;
		_path.Add(node);
	}

	internal void SetAdjacentNodesStatus(GameRunMapMode mapMode)
	{
		if (VisitingNode == null || VisitingNode == EndNode)
		{
			return;
		}
		switch (mapMode)
		{
		case GameRunMapMode.Normal:
		{
			int num = VisitingNode.X + 1;
			{
				foreach (int follower in VisitingNode.FollowerList)
				{
					Nodes[num, follower].Status = MapNodeStatus.Active;
				}
				break;
			}
		}
		case GameRunMapMode.Crossing:
		{
			int num2 = VisitingNode.X + 1;
			foreach (int follower2 in VisitingNode.FollowerList)
			{
				Nodes[num2, follower2].Status = MapNodeStatus.Active;
			}
			for (int k = 0; k < Width; k++)
			{
				MapNode mapNode2 = Nodes[num2, k];
				if (mapNode2 != null && mapNode2.Status == MapNodeStatus.NotVisited)
				{
					mapNode2.Status = MapNodeStatus.CrossActive;
				}
			}
			break;
		}
		case GameRunMapMode.TeleportBoss:
			EndNode.Status = MapNodeStatus.Active;
			break;
		case GameRunMapMode.Free:
		{
			for (int i = VisitingNode.X + 1; i < Levels; i++)
			{
				for (int j = 0; j < Width; j++)
				{
					MapNode mapNode = Nodes[i, j];
					if (mapNode != null)
					{
						mapNode.Status = MapNodeStatus.Active;
					}
				}
			}
			break;
		}
		}
	}

	public void RestorePath(IEnumerable<MapNode> nodes)
	{
		foreach (MapNode node in nodes)
		{
			node.Status = MapNodeStatus.Active;
			EnterNode(node, freeMove: true, forced: true);
		}
	}

	public static GameMap CreateSingleRoute([CanBeNull] string bossId, params StationType[] types)
	{
		GameMap gameMap = new GameMap(types.Length + 1, 1, UiType.SingleRoute, bossId);
		gameMap.Nodes[0, 0] = new MapNode(gameMap, 0, 0)
		{
			StationType = StationType.Entry,
			FollowerList = { 0 }
		};
		for (int i = 0; i < types.Length - 1; i++)
		{
			StationType stationType = types[i];
			if (stationType == StationType.Boss)
			{
				Debug.LogWarning("Creating single-route map with non-ending boss node");
			}
			gameMap.Nodes[i + 1, 0] = new MapNode(gameMap, i + 1, 0)
			{
				StationType = stationType,
				FollowerList = { 0 }
			};
		}
		gameMap.Nodes[types.Length, 0] = new MapNode(gameMap, types.Length, 0)
		{
			StationType = types.Last()
		};
		gameMap.StartNode = gameMap.Nodes[0, 0];
		gameMap.StartNode.Status = MapNodeStatus.Active;
		gameMap.EndNode = gameMap.Nodes[types.Length, 0];
		if (gameMap.EndNode.StationType == StationType.Boss)
		{
			gameMap.BossNode = gameMap.EndNode;
		}
		return gameMap;
	}

	public static GameMap CreateThreeRoute([CanBeNull] string bossId, params StationType[] types)
	{
		int num = Mathf.CeilToInt((float)types.Length / 3f);
		GameMap gameMap = new GameMap(num + 2, 3, UiType.ThreeRoute, bossId);
		gameMap.Nodes[0, 0] = new MapNode(gameMap, 0, 0)
		{
			StationType = StationType.Entry
		};
		for (int i = 1; i < num + 1; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				StationType stationType = types.TryGetValue(i * 3 + j - 3);
				gameMap.Nodes[i, j] = new MapNode(gameMap, i, j)
				{
					StationType = stationType
				};
			}
		}
		gameMap.Nodes[num + 1, 0] = new MapNode(gameMap, num + 1, 0)
		{
			StationType = StationType.Boss
		};
		foreach (MapNode allNode in gameMap.AllNodes)
		{
			foreach (MapNode allNode2 in gameMap.AllNodes)
			{
				if (allNode2.X == allNode.X + 1)
				{
					allNode.FollowerList.Add(allNode2.Y);
				}
			}
		}
		gameMap.StartNode = gameMap.Nodes[0, 0];
		gameMap.StartNode.Status = MapNodeStatus.Active;
		gameMap.EndNode = gameMap.Nodes[num + 1, 0];
		if (gameMap.EndNode.StationType == StationType.Boss)
		{
			gameMap.BossNode = gameMap.EndNode;
		}
		return gameMap;
	}

	public static GameMap CreateFourRoute([CanBeNull] string bossId, params StationType[] types)
	{
		int num = Mathf.CeilToInt((float)types.Length / 4f);
		GameMap gameMap = new GameMap(num + 2, 5, UiType.NormalGame, bossId);
		gameMap.Nodes[0, 0] = new MapNode(gameMap, 0, 0)
		{
			StationType = StationType.Entry
		};
		for (int i = 1; i < num + 1; i++)
		{
			for (int j = 1; j < 5; j++)
			{
				StationType stationType = types.TryGetValue(i * 4 + j - 5);
				if (stationType == StationType.None)
				{
					stationType = StationType.Adventure;
				}
				gameMap.Nodes[i, j] = new MapNode(gameMap, i, j)
				{
					StationType = stationType
				};
			}
		}
		gameMap.Nodes[num + 1, 0] = new MapNode(gameMap, num + 1, 0)
		{
			StationType = StationType.Boss
		};
		foreach (MapNode allNode in gameMap.AllNodes)
		{
			foreach (MapNode allNode2 in gameMap.AllNodes)
			{
				if (allNode2.X == allNode.X + 1)
				{
					allNode.FollowerList.Add(allNode2.Y);
				}
			}
		}
		gameMap.StartNode = gameMap.Nodes[0, 0];
		gameMap.StartNode.Status = MapNodeStatus.Active;
		gameMap.EndNode = gameMap.Nodes[num + 1, 0];
		if (gameMap.EndNode.StationType == StationType.Boss)
		{
			gameMap.BossNode = gameMap.EndNode;
		}
		return gameMap;
	}

	public static GameMap CreateNormalMap(RandomGen rng, [CanBeNull] string bossId, bool isSelectingBoss)
	{
		GameMap gameMap = new GameMap(17, 5, UiType.NormalGame, bossId);
		gameMap.Nodes[0, 0] = new MapNode(gameMap, 0, 0)
		{
			StationType = StationType.Entry
		};
		gameMap.Nodes[5, 0] = new MapNode(gameMap, 5, 0)
		{
			StationType = (isSelectingBoss ? StationType.Select : StationType.Trade)
		};
		gameMap.Nodes[10, 0] = new MapNode(gameMap, 10, 0, 2)
		{
			StationType = StationType.Supply
		};
		gameMap.Nodes[15, 0] = new MapNode(gameMap, 15, 0, 3)
		{
			StationType = StationType.Gap
		};
		gameMap.Nodes[16, 0] = new MapNode(gameMap, 16, 0, 3)
		{
			StationType = StationType.Boss
		};
		for (int i = 1; i < 5; i++)
		{
			gameMap.Nodes[0, 0].FollowerList.Add(i);
			gameMap.Nodes[5, 0].FollowerList.Add(i);
			gameMap.Nodes[10, 0].FollowerList.Add(i);
		}
		gameMap.Nodes[15, 0].FollowerList.Add(0);
		StationType[,] act = GetAct1(rng);
		for (int j = 1; j < 5; j++)
		{
			for (int k = 1; k < 5; k++)
			{
				gameMap.Nodes[j, k] = new MapNode(gameMap, j, k)
				{
					StationType = act[j - 1, k - 1]
				};
				gameMap.Nodes[j, k].FollowerList.Add((j != 4) ? k : 0);
			}
		}
		act = GetAct2(rng);
		for (int l = 6; l < 10; l++)
		{
			for (int m = 1; m < 5; m++)
			{
				gameMap.Nodes[l, m] = new MapNode(gameMap, l, m, 2)
				{
					StationType = act[l - 6, m - 1]
				};
				gameMap.Nodes[l, m].FollowerList.Add((l != 9) ? m : 0);
			}
		}
		act = GetAct3(rng);
		for (int n = 11; n < 15; n++)
		{
			for (int num = 1; num < 5; num++)
			{
				gameMap.Nodes[n, num] = new MapNode(gameMap, n, num, 3)
				{
					StationType = act[n - 11, num - 1]
				};
				gameMap.Nodes[n, num].FollowerList.Add((n != 14) ? num : 0);
			}
		}
		CreateSideWays(gameMap, rng, 1, 5);
		CreateSideWays(gameMap, rng, 6, 10);
		CreateSideWays(gameMap, rng, 11, 15);
		gameMap.StartNode = gameMap.Nodes[0, 0];
		gameMap.StartNode.Status = MapNodeStatus.Active;
		MapNode bossNode = (gameMap.EndNode = gameMap.Nodes[16, 0]);
		gameMap.BossNode = bossNode;
		return gameMap;
	}

	private static StationType[,] GetAct1(RandomGen rng)
	{
		StationType[,] array = new StationType[4, 4];
		List<int> list = new List<int> { 1, 2, 3, 4, 5 };
		list.Shuffle(rng);
		for (int i = 0; i < 4; i++)
		{
			array[0, i] = StationType.Enemy;
			switch (list[i])
			{
			case 1:
			case 2:
				array[1, i] = StationType.Enemy;
				array[2, i] = StationType.Adventure;
				break;
			case 3:
			case 4:
				array[1, i] = StationType.Adventure;
				array[2, i] = StationType.Enemy;
				break;
			case 5:
				array[1, i] = StationType.Enemy;
				array[2, i] = StationType.Enemy;
				break;
			}
		}
		List<StationType> list2 = new List<StationType>
		{
			StationType.EliteEnemy,
			StationType.Gap,
			StationType.Shop
		};
		list2.Shuffle(rng);
		float num = rng.NextFloat(0f, 1f);
		if (!(num < 0.6f))
		{
			if (num < 0.8f)
			{
				list2.Add(StationType.Gap);
			}
			else
			{
				list2.Add(StationType.Shop);
			}
		}
		else
		{
			list2.Add(StationType.EliteEnemy);
		}
		for (int j = 0; j < 4; j++)
		{
			array[3, j] = list2[j];
		}
		return array;
	}

	private static StationType[,] GetAct2(RandomGen rng)
	{
		StationType[,] array = new StationType[4, 4];
		List<int> list = new List<int> { 1, 2, 3, 4, 5 };
		list.Shuffle(rng);
		for (int i = 0; i < 4; i++)
		{
			switch (list[i])
			{
			case 1:
			case 2:
				array[0, i] = StationType.Enemy;
				array[1, i] = StationType.Adventure;
				break;
			case 3:
			case 4:
				array[0, i] = StationType.Adventure;
				array[1, i] = StationType.Enemy;
				break;
			case 5:
				array[0, i] = StationType.Enemy;
				array[1, i] = StationType.Enemy;
				break;
			}
		}
		List<int> list2 = new List<int> { 1, 2, 3, 4, 5 };
		list2.Shuffle(rng);
		for (int j = 0; j < 4; j++)
		{
			switch (list2[j])
			{
			case 1:
				array[2, j] = StationType.Gap;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 2:
				array[2, j] = StationType.Gap;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 3:
				array[2, j] = StationType.Shop;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 4:
				array[2, j] = StationType.Gap;
				array[3, j] = StationType.Enemy;
				break;
			case 5:
				array[2, j] = StationType.Shop;
				array[3, j] = StationType.Enemy;
				break;
			}
		}
		return array;
	}

	private static StationType[,] GetAct3(RandomGen rng)
	{
		StationType[,] array = new StationType[4, 4];
		List<int> list = new List<int> { 1, 2, 3, 4, 5 };
		list.Shuffle(rng);
		for (int i = 0; i < 4; i++)
		{
			switch (list[i])
			{
			case 1:
			case 2:
				array[0, i] = StationType.Enemy;
				array[1, i] = StationType.Adventure;
				break;
			case 3:
			case 4:
				array[0, i] = StationType.Adventure;
				array[1, i] = StationType.Enemy;
				break;
			case 5:
				array[0, i] = StationType.Enemy;
				array[1, i] = StationType.Enemy;
				break;
			}
		}
		List<int> list2 = new List<int> { 1, 2, 3, 4, 5 };
		list2.Shuffle(rng);
		for (int j = 0; j < 4; j++)
		{
			switch (list2[j])
			{
			case 1:
				array[2, j] = StationType.Gap;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 2:
				array[2, j] = StationType.Gap;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 3:
				array[2, j] = StationType.Shop;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 4:
				array[2, j] = StationType.Shop;
				array[3, j] = StationType.EliteEnemy;
				break;
			case 5:
				array[2, j] = StationType.Shop;
				array[3, j] = StationType.Enemy;
				break;
			}
		}
		return array;
	}

	private static void CreateSideWays(GameMap map, RandomGen rng, int xFloor, int xCeil)
	{
		List<int> list = new List<int> { 1, 2, 3 };
		list.Shuffle(rng);
		if (rng.NextFloat(0f, 1f) < 0.75f)
		{
			list.Remove(list[0]);
		}
		foreach (int item in list)
		{
			int num = rng.NextInt(xFloor, xCeil - 2);
			if (rng.NextFloat(0f, 1f) < 0.5f)
			{
				map.Nodes[num, item].FollowerList.Add(item + 1);
			}
			else
			{
				map.Nodes[num, item + 1].FollowerList.Add(item);
			}
		}
	}
}
