using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Yarn;

namespace LBoL.Core.Dialogs;

public class DialogRunner
{
	public static readonly string[] CharacterVariantSuffixes = new string[5] { "Reimu", "Marisa", "Sakuya", "Cirno", "Koishi" };

	private readonly string _name;

	private readonly Program _program;

	private readonly Dialogue _dialogue;

	private readonly string _playerId;

	private IDictionary<string, string> _stringTable;

	private bool _complete;

	public DialogPhase CurrentPhase { get; private set; }

	public IVariableStorage VariableStorage { get; }

	public LineArgumentHandler LineArgumentHandler { get; set; }

	public static async UniTask<DialogRunner> LoadAsync(string name, IVariableStorage storage, Yarn.Library library, string playerId = null)
	{
		DialogProgram data = await Addressables.LoadAssetAsync<DialogProgram>("Dialogs/" + name + ".yarn");
		Dictionary<string, string> stringTable = await Localization.LoadFileAsync<string>("Dialogs/" + name);
		DialogRunner result = new DialogRunner(name, data.bytes, stringTable, storage, library, playerId);
		Addressables.Release(data);
		return result;
	}

	public async UniTask ReloadLocalizationAsync()
	{
		_stringTable = await Localization.LoadFileAsync<string>("Dialogs/" + _name);
	}

	private DialogRunner(string name, byte[] byteCode, IDictionary<string, string> stringTable, IVariableStorage variableStorage, Yarn.Library library, string playerId)
	{
		_name = name;
		_program = Program.Parser.ParseFrom(byteCode);
		_playerId = (name.StartsWith("Adventure/", StringComparison.Ordinal) ? playerId : null);
		VariableStorage = variableStorage ?? new DialogStorage();
		_dialogue = new Dialogue(VariableStorage)
		{
			LanguageCode = Localization.CurrentLocale.ToAlpha2Name(),
			LineHandler = (Line line) =>
			{
				CurrentPhase = new DialogLinePhase(line);
			},
			CommandHandler = (Command command) =>
			{
				CurrentPhase = new DialogCommandPhase(command.Text);
			},
			OptionsHandler = (OptionSet options) =>
			{
				CurrentPhase = new DialogOptionsPhase(options.Options.Select((OptionSet.Option o) => new DialogOption(o.Line, o.ID, o.IsAvailable)));
			},
			DialogueCompleteHandler = () =>
			{
				CurrentPhase = null;
				_complete = true;
			},
			NodeStartHandler = (string _) =>
			{
			},
			NodeCompleteHandler = (string _) =>
			{
			},
			LogDebugMessage = (string _) =>
			{
			},
			LogErrorMessage = (string message) =>
			{
				Debug.LogError("[Yarn] " + message);
			}
		};
		_dialogue.Library.ImportLibrary(library);
		_stringTable = stringTable;
		_complete = false;
		_dialogue.AddProgram(_program);
	}

	internal string LocalizeLine(string lineId, string[] args)
	{
		if (!string.IsNullOrEmpty(_playerId) && _stringTable.TryGetValue(lineId + "." + _playerId, out var value) && !string.IsNullOrEmpty(value))
		{
			return LocalizeText(value, args);
		}
		if (!_stringTable.TryGetValue(lineId, out value))
		{
			return _program.Name + "." + lineId;
		}
		return LocalizeText(value, args);
	}

	private string LocalizeText(string localized, string[] args)
	{
		if (string.IsNullOrEmpty(localized))
		{
			return string.Empty;
		}
		try
		{
			localized = localized.RuntimeFormat((string key, string format) =>
			{
				if (!int.TryParse(key, out var result))
				{
					if (RuntimeFormatter.BuiltinVariables.TryGetValue(key, out var value))
					{
						return RuntimeFormatter.FormatArgument(value(), format);
					}
					throw new ArgumentException("Invalid sequence format string");
				}
				if (result < 0 || result >= args.Length)
				{
					throw new ArgumentException("Element '" + key + "' not found when formatting with args [" + string.Join(", ", args.Select((string o) => o.ToString())) + "]'");
				}
				return LineArgumentHandler?.Invoke(args[result], format) ?? args[result];
			});
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] failed to format " + localized + ": " + ex.Message);
			return "<Error>";
		}
		return StringDecorator.Decorate(localized);
	}

	public IEnumerable<DialogPhase> Phases([MaybeNull] string startNode = null)
	{
		_dialogue.SetNode(startNode ?? _dialogue.NodeNames.First());
		while (!_complete)
		{
			_dialogue.Continue();
			if (CurrentPhase != null)
			{
				yield return CurrentPhase;
			}
		}
	}

	public void SelectOption(int id)
	{
		_dialogue.SetSelectedOption(id);
	}

	public void Jump(string nodeName)
	{
		_dialogue.SetNode(nodeName);
	}

	public void ImportLibrary(Yarn.Library library)
	{
		_dialogue.Library.ImportLibrary(library);
	}
}
