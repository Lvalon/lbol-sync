using System;
using System.Collections.Generic;
using System.Linq;

namespace LBoL.Core;

public static class GamepadFaceButtonBindings
{
	public static readonly GamepadFaceButton[] All = new GamepadFaceButton[4]
	{
		GamepadFaceButton.A,
		GamepadFaceButton.B,
		GamepadFaceButton.X,
		GamepadFaceButton.Y
	};

	public static Dictionary<string, string> CreateDefaultSaveData()
	{
		return All.ToDictionary((GamepadFaceButton button) => button.ToString(), (GamepadFaceButton button) => button.ToString());
	}

	public static Dictionary<GamepadFaceButton, GamepadFaceButton> CreateDefault()
	{
		return All.ToDictionary((GamepadFaceButton button) => button, (GamepadFaceButton button) => button);
	}

	public static Dictionary<GamepadFaceButton, GamepadFaceButton> Normalize(IReadOnlyDictionary<string, string> bindings)
	{
		if (bindings == null || bindings.Count == 0)
		{
			return CreateDefault();
		}
		Dictionary<GamepadFaceButton, GamepadFaceButton> dictionary = new Dictionary<GamepadFaceButton, GamepadFaceButton>();
		HashSet<GamepadFaceButton> used = new HashSet<GamepadFaceButton>();
		List<GamepadFaceButton> list = new List<GamepadFaceButton>();
		GamepadFaceButton[] all = All;
		for (int i = 0; i < all.Length; i++)
		{
			GamepadFaceButton gamepadFaceButton = all[i];
			if (bindings.TryGetValue(gamepadFaceButton.ToString(), out var value) && Enum.TryParse<GamepadFaceButton>(value, out var result) && Enumerable.Contains(All, result) && used.Add(result))
			{
				dictionary.Add(gamepadFaceButton, result);
			}
			else
			{
				list.Add(gamepadFaceButton);
			}
		}
		GamepadFaceButton[] array = All.Where((GamepadFaceButton button) => !used.Contains(button)).ToArray();
		for (int num = 0; num < list.Count; num++)
		{
			dictionary.Add(list[num], array[num]);
		}
		return dictionary;
	}

	public static Dictionary<string, string> ToSaveData(IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings)
	{
		Dictionary<GamepadFaceButton, GamepadFaceButton> normalized = Normalize(ToStringDictionary(bindings));
		return All.ToDictionary((GamepadFaceButton button) => button.ToString(), (GamepadFaceButton button) => normalized[button].ToString());
	}

	public static Dictionary<GamepadFaceButton, GamepadFaceButton> SwapTo(IReadOnlyDictionary<string, string> bindings, GamepadFaceButton logical, GamepadFaceButton physical)
	{
		return SwapTo(Normalize(bindings), logical, physical);
	}

	public static Dictionary<GamepadFaceButton, GamepadFaceButton> SwapTo(IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings, GamepadFaceButton logical, GamepadFaceButton physical)
	{
		Dictionary<GamepadFaceButton, GamepadFaceButton> dictionary = Normalize(ToStringDictionary(bindings));
		GamepadFaceButton gamepadFaceButton = dictionary[logical];
		if (gamepadFaceButton == physical)
		{
			return dictionary;
		}
		GamepadFaceButton key = dictionary.First((KeyValuePair<GamepadFaceButton, GamepadFaceButton> pair) => pair.Value == physical).Key;
		dictionary[logical] = physical;
		dictionary[key] = gamepadFaceButton;
		return dictionary;
	}

	private static Dictionary<string, string> ToStringDictionary(IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings)
	{
		return bindings?.ToDictionary((KeyValuePair<GamepadFaceButton, GamepadFaceButton> pair) => pair.Key.ToString(), (KeyValuePair<GamepadFaceButton, GamepadFaceButton> pair) => pair.Value.ToString());
	}
}
