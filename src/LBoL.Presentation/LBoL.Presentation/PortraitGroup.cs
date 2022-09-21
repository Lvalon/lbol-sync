using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace LBoL.Presentation;

public class PortraitGroup
{
	private readonly Dictionary<string, Texture> _spriteTable = new Dictionary<string, Texture>();

	private AsyncOperationHandle? _handle;

	public static PortraitGroup Load(string charName)
	{
		PortraitGroup portraitGroup = new PortraitGroup();
		Texture[] array = Resources.LoadAll<Texture>("Portraits/" + charName);
		foreach (Texture texture in array)
		{
			portraitGroup._spriteTable.Add(texture.name, texture);
		}
		return portraitGroup;
	}

	public void Release()
	{
		if (_handle.HasValue)
		{
			ResourcesHelper.Release(_handle.Value);
		}
		_spriteTable.Clear();
	}

	public Texture Get(string name)
	{
		if (!_spriteTable.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}
}
