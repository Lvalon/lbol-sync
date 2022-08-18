using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace LBoL.Presentation;

public class PortraitGroup
{
	private readonly Dictionary<string, Sprite> _spriteTable = new Dictionary<string, Sprite>();

	private AsyncOperationHandle? _handle;

	public static async UniTask<PortraitGroup> LoadAsync(string charName)
	{
		PortraitGroup group = new PortraitGroup();
		PortraitGroup portraitGroup = group;
		portraitGroup._handle = await ResourcesHelper.LoadAllByLabel("Portraits/" + charName, group._spriteTable);
		return group;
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
