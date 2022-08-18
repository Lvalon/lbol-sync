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
	private readonly Program _program;

	private readonly Dialogue _dialogue;

	private readonly IDictionary<string, string> _stringTable;

	private bool _complete;

	public DialogPhase CurrentPhase { get; private set; }

	public IVariableStorage VariableStorage { get; }

	public static async UniTask<DialogRunner> Load(string name, IVariableStorage storage, Yarn.Library library)
	{
		DialogProgram data = await Addressables.LoadAssetAsync<DialogProgram>("Dialogs/" + name + ".yarn");
		Dictionary<string, string> stringTable = await Localization.LoadFileAsync<string>("Dialogs/" + name);
		DialogRunner result = new DialogRunner(data.bytes, stringTable, storage, library);
		Addressables.Release(data);
		return result;
	}

	private DialogRunner(byte[] byteCode, IDictionary<string, string> stringTable, IVariableStorage variableStorage, Yarn.Library library)
	{
		_program = Program.Parser.ParseFrom(byteCode);
		VariableStorage = variableStorage ?? new MemoryVariableStore();
		_dialogue = new Dialogue(VariableStorage)
		{
			LanguageCode = Localization.CurrentLocale.ToAlpha2Name(),
			LineHandler = (Line line) =>
			{
				CurrentPhase = new DialogLinePhase(LocalizeLine(line));
			},
			CommandHandler = (Command command) =>
			{
				CurrentPhase = new DialogCommandPhase(command.Text);
			},
			OptionsHandler = (OptionSet options) =>
			{
				IEnumerable<DialogOption> source = options.Options.Select((OptionSet.Option o) => new DialogOption(o.ID, LocalizeLine(o.Line), o.IsAvailable));
				CurrentPhase = new DialogOptionsPhase(source.ToArray());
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

	private string LocalizeLine(Line line)
	{
		if (!_stringTable.TryGetValue(line.ID, out var value))
		{
			return _program.Name + "." + line.ID;
		}
		string line2 = string.Format(value, line.Substitutions.Cast<object>().ToArray());
		return StringDecorator.Decorate(_dialogue.ParseMarkup(line2).Text);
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
