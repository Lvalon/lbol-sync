using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace LBoL.Presentation;

public class PortraitGroup
{
	private readonly Dictionary<string, Sprite> _spriteTable = new Dictionary<string, Sprite>();

	private AsyncOperationHandle? _handle;

	public static PortraitGroup Load(string charName)
	{
		PortraitGroup portraitGroup = new PortraitGroup();
		Sprite[] array = Resources.LoadAll<Sprite>("Portraits/" + charName);
		foreach (Sprite sprite in array)
		{
			portraitGroup._spriteTable.Add(sprite.name, sprite);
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

	public Sprite Get(string name)
	{
		if (!_spriteTable.TryGetValue(name, out var value))
		{
			return null;
		}
		return value;
	}
}
