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
	private readonly string _name;

	private readonly Program _program;

	private readonly Dialogue _dialogue;

	private IDictionary<string, string> _stringTable;

	private bool _complete;

	public DialogPhase CurrentPhase { get; private set; }

	public IVariableStorage VariableStorage { get; }

	public static async UniTask<DialogRunner> LoadAsync(string name, IVariableStorage storage, Yarn.Library library)
	{
		DialogProgram data = await Addressables.LoadAssetAsync<DialogProgram>("Dialogs/" + name + ".yarn");
		Dictionary<string, string> stringTable = await Localization.LoadFileAsync<string>("Dialogs/" + name);
		DialogRunner result = new DialogRunner(name, data.bytes, stringTable, storage, library);
		Addressables.Release(data);
		return result;
	}

	public async UniTask ReloadLocalizationAsync()
	{
		_stringTable = await Localization.LoadFileAsync<string>("Dialogs/" + _name);
	}

	private DialogRunner(string name, byte[] byteCode, IDictionary<string, string> stringTable, IVariableStorage variableStorage, Yarn.Library library)
	{
		_name = name;
		_program = Program.Parser.ParseFrom(byteCode);
		VariableStorage = variableStorage ?? new MemoryVariableStore();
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

	internal string LocalizeLine(string lineId, object[] args)
	{
		if (!_stringTable.TryGetValue(lineId, out var value))
		{
			return _program.Name + "." + lineId;
		}
		try
		{
			value = value.SequenceFormat(args);
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] failed to format " + value + ": " + ex.Message);
			value = "<Error>";
		}
		return StringDecorator.Decorate(_dialogue.ParseMarkup(value).Text);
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
