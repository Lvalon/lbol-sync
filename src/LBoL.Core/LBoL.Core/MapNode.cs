using System;
using System.Collections.Generic;
using LBoL.Core.Stations;

namespace LBoL.Core;

public class MapNode
{
	private readonly WeakReference<GameMap> _map;

	public GameMap Map
	{
		get
		{
			if (!_map.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
	}

	public MapNodeStatus Status { get; internal set; }

	public StationType StationType { get; set; }

	public int X { get; }

	public int Y { get; }

	public int Act { get; }

	public List<int> AdjacencyList { get; } = new List<int>();

	internal MapNode(GameMap map, int x, int y, int act = 1)
	{
		_map = new WeakReference<GameMap>(map);
		X = x;
		Y = y;
		Act = act;
	}

	public MapNode(int act = 1)
	{
		Act = act;
	}
}
