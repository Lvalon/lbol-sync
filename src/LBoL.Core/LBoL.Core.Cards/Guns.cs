using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LBoL.Core.Cards;

public class Guns
{
	private readonly List<string> _gunNames;

	private bool HasGun
	{
		get
		{
			List<string> gunNames = _gunNames;
			if (gunNames != null)
			{
				return gunNames.Count > 0;
			}
			return false;
		}
	}

	public int Count
	{
		get
		{
			if (HasGun)
			{
				return _gunNames.Count;
			}
			return 0;
		}
	}

	public List<GunPair> GunPairs
	{
		get
		{
			if (HasGun)
			{
				List<GunPair> list = _gunNames.Select((string gun) => new GunPair(gun, GunType.Middle)).ToList();
				int count = list.Count;
				if (count <= 1)
				{
					if (count == 1)
					{
						list.First().GunType = GunType.Single;
					}
				}
				else
				{
					list.First().GunType = GunType.First;
					list.Last().GunType = GunType.Last;
				}
				return list;
			}
			return null;
		}
	}

	public Guns()
	{
		_gunNames = new List<string>();
	}

	public Guns(string gunName)
	{
		_gunNames = new List<string> { gunName };
	}

	public Guns(string gunName, int times, bool multiGun = true)
	{
		if (times < 1)
		{
			Debug.LogError("Creating Guns with times blow 0.");
		}
		_gunNames = new List<string> { gunName };
		for (int i = 1; i < times; i++)
		{
			_gunNames.Add(multiGun ? gunName : "Instant");
		}
	}

	public Guns(IEnumerable<string> gunNames)
	{
		_gunNames = new List<string>();
		foreach (string gunName in gunNames)
		{
			_gunNames.Add(gunName);
		}
	}

	public void Add(string gunName)
	{
		_gunNames.Add(gunName);
	}

	public void Add(string gunName, int times)
	{
		for (int i = 0; i < times; i++)
		{
			_gunNames.Add(gunName);
		}
	}
}
