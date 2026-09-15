using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using LBoL.Core;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

public static class GamepadInputFormatter
{
	private readonly struct FormattedTextState(string text, bool applyMapping)
	{
		public string Text { get; } = text;

		public bool ApplyMapping { get; } = applyMapping;
	}

	private static readonly Regex GamepadSpriteRegex = new Regex("<sprite=\"(?:XboxInput|SwitchInput|SteamdeckInput)\" name=\"([^\"]+)\">", RegexOptions.Compiled);

	private static readonly Dictionary<TextMeshProUGUI, FormattedTextState> OriginalTexts = new Dictionary<TextMeshProUGUI, FormattedTextState>();

	public static GamepadInputStyle CurrentStyle
	{
		get
		{
			if (!Application.isPlaying)
			{
				return GamepadInputStyle.Xbox;
			}
			PlatformHandlerRunner instance = PlatformHandlerRunner.Instance;
			if (!(instance != null) || instance.PlatformHandler == null)
			{
				return GamepadInputStyle.Xbox;
			}
			return instance.PlatformHandler.PreferredGamepadInputStyle;
		}
	}

	private static IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> CurrentBindings
	{
		get
		{
			if (!Application.isPlaying)
			{
				return GamepadFaceButtonBindings.CreateDefault();
			}
			if (!GameMaster.TryGetGamepadButtonBindings(out var bindings))
			{
				return GamepadFaceButtonBindings.CreateDefault();
			}
			return bindings;
		}
	}

	public static string FormatSpriteTag(GamepadButtonKey key)
	{
		return FormatSpriteTag(key, CurrentStyle, CurrentBindings);
	}

	public static string FormatSpriteTag(GamepadButtonKey key, bool applyMapping)
	{
		return FormatSpriteTag(key, CurrentStyle, CurrentBindings, applyMapping);
	}

	public static string FormatSpriteTag(GamepadButtonKey key, GamepadInputStyle style, IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings, bool applyMapping = true)
	{
		return FormatSpriteTag(key.ToString(), style, bindings, applyMapping);
	}

	public static string FormatSpriteTag(GamepadFaceButton key, GamepadInputStyle style, IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings, bool applyMapping = true)
	{
		return FormatSpriteTag((applyMapping ? NormalizeBindings(bindings)[key] : key).ToString(), style, bindings, applyMapping: false);
	}

	public static string FormatText(string text)
	{
		return FormatText(text, CurrentStyle, CurrentBindings);
	}

	public static string FormatText(string text, bool applyMapping)
	{
		return FormatText(text, CurrentStyle, CurrentBindings, applyMapping);
	}

	public static string FormatText(string text, GamepadInputStyle style, IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings, bool applyMapping = true)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> normalized = NormalizeBindings(bindings);
		return GamepadSpriteRegex.Replace(text, (Match match) => FormatSpriteTag(match.Groups[1].Value, style, normalized, applyMapping));
	}

	public static void SetFormattedText(TextMeshProUGUI text, string logicalText, bool applyMapping = true)
	{
		if (!(text == null))
		{
			if (ContainsGamepadSprite(logicalText))
			{
				OriginalTexts[text] = new FormattedTextState(logicalText, applyMapping);
				text.text = FormatText(logicalText, CurrentStyle, CurrentBindings, applyMapping);
			}
			else
			{
				OriginalTexts.Remove(text);
				text.text = logicalText;
			}
		}
	}

	public static void SetPhysicalFaceButtonText(TextMeshProUGUI text, GamepadFaceButton physical)
	{
		if (!(text == null))
		{
			SetFormattedText(text, FormatSpriteTag(physical, GamepadInputStyle.Xbox, GamepadFaceButtonBindings.CreateDefault(), applyMapping: false), applyMapping: false);
		}
	}

	public static void RefreshIn(GameObject root)
	{
		if (!(root == null))
		{
			TextMeshProUGUI[] componentsInChildren = root.GetComponentsInChildren<TextMeshProUGUI>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				RefreshText(componentsInChildren[i]);
			}
		}
	}

	public static void RefreshAllLoadedTexts()
	{
		List<TextMeshProUGUI> list = new List<TextMeshProUGUI>();
		foreach (KeyValuePair<TextMeshProUGUI, FormattedTextState> originalText in OriginalTexts)
		{
			if (originalText.Key == null)
			{
				list.Add(originalText.Key);
			}
		}
		foreach (TextMeshProUGUI item in list)
		{
			OriginalTexts.Remove(item);
		}
		TextMeshProUGUI[] array = UnityEngine.Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			RefreshText(array[i]);
		}
	}

	private static bool ContainsGamepadSprite(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			return GamepadSpriteRegex.IsMatch(text);
		}
		return false;
	}

	private static void RefreshText(TextMeshProUGUI text)
	{
		if (text == null)
		{
			return;
		}
		if (!OriginalTexts.TryGetValue(text, out var value))
		{
			if (!ContainsGamepadSprite(text.text))
			{
				return;
			}
			value = new FormattedTextState(text.text, applyMapping: true);
			OriginalTexts.Add(text, value);
		}
		text.text = FormatText(value.Text, CurrentStyle, CurrentBindings, value.ApplyMapping);
	}

	private static string FormatSpriteTag(string key, GamepadInputStyle style, IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings, bool applyMapping = true)
	{
		string text = key;
		if (applyMapping && Enum.TryParse<GamepadFaceButton>(key, out var result))
		{
			text = NormalizeBindings(bindings)[result].ToString();
		}
		return "<sprite=\"" + GetSpriteAssetName(style) + "\" name=\"" + text + "\">";
	}

	private static string GetSpriteAssetName(GamepadInputStyle style)
	{
		return style switch
		{
			GamepadInputStyle.Switch => "SwitchInput", 
			GamepadInputStyle.SteamDeck => "SteamdeckInput", 
			_ => "XboxInput", 
		};
	}

	private static IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> NormalizeBindings(IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings)
	{
		if (bindings == null)
		{
			return GamepadFaceButtonBindings.CreateDefault();
		}
		return GamepadFaceButtonBindings.Normalize(bindings.ToDictionary((KeyValuePair<GamepadFaceButton, GamepadFaceButton> pair) => pair.Key.ToString(), (KeyValuePair<GamepadFaceButton, GamepadFaceButton> pair) => pair.Value.ToString()));
	}
}
