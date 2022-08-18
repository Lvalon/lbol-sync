using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using UnityEngine;
using YamlDotNet.Serialization;

namespace LBoL.Core.Battle.BattleActionRecord;

public class ActionRecord
{
	private static readonly Color Green = new Color(0.65f, 0.89f, 0.18f);

	private static readonly string GreenText = "#A5E22D";

	private static readonly Color Blue = new Color(0.4f, 0.85f, 0.94f);

	private static readonly string BlueText = "#66D8EF";

	private static readonly Color Orange = new Color(0.99f, 0.59f, 0.12f);

	private static readonly string OrangeText = "#FD971F";

	private static readonly Color Red = new Color(0.98f, 0.14f, 0.45f);

	private static readonly string RedText = "#F92472";

	public static List<ActionRecord> ActionRecords { get; } = new List<ActionRecord>();

	public static Action<ActionRecord> ActionResolvedHandler { get; set; }

	public List<PhaseRecord> Phases { get; } = new List<PhaseRecord>();

	public string Name { get; }

	public string Details { get; }

	[CanBeNull]
	public string Source { get; }

	internal static void TriggerResolved(ActionRecord record)
	{
		ActionResolvedHandler?.Invoke(record);
	}

	public ActionRecord(BattleAction action, [CanBeNull] string name = null)
	{
		Name = name ?? action.Name;
		Details = action.ExportDebugDetails();
		Source = ((action.Source != null) ? (action.Source.Name ?? action.Source.Id) : null);
	}

	private static void DumpActions(IReadOnlyCollection<ActionRecord> actions, StringBuilder builder, string prefix)
	{
		foreach (var (num, actionRecord) in actions.WithIndices())
		{
			if (num == actions.Count - 1)
			{
				builder.Append(prefix).Append("     └── ").Append(ActionToSingleLine(actionRecord))
					.AppendLine();
				DumpPhases(actionRecord.Phases, builder, prefix + "         ");
			}
			else
			{
				builder.Append(prefix).Append("     ├── ").Append(ActionToSingleLine(actionRecord))
					.AppendLine();
				DumpPhases(actionRecord.Phases, builder, prefix + "     │   ");
			}
		}
	}

	private static void DumpPhases(IReadOnlyCollection<PhaseRecord> phases, StringBuilder builder, string prefix)
	{
		List<(string, PhaseRecord)> list = new List<(string, PhaseRecord)>();
		foreach (PhaseRecord phase in phases)
		{
			string text = PhaseArgsToString(phase);
			if (text != null || !phase.Reactions.Empty())
			{
				string text2 = "<color=" + BlueText + ">" + phase.Name + "</color>";
				if (text != null)
				{
					list.Add((text2 + ": " + text, phase));
				}
				else
				{
					list.Add((text2, phase));
				}
			}
		}
		foreach (var (num, (value, phaseRecord)) in list.WithIndices())
		{
			if (num == list.Count - 1)
			{
				builder.Append(prefix).Append("     └── ").Append(value)
					.AppendLine();
				DumpActions(phaseRecord.Reactions, builder, prefix + "         ");
			}
			else
			{
				builder.Append(prefix).Append("     ├── ").Append(value)
					.AppendLine();
				DumpActions(phaseRecord.Reactions, builder, prefix + "     │   ");
			}
		}
	}

	private static string ActionToSingleLine(ActionRecord actionRecord)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (actionRecord.Source != null)
		{
			stringBuilder.AppendWithColor(OrangeText, actionRecord.Source).Append(": ");
		}
		stringBuilder.Append('[').AppendWithColor(GreenText, actionRecord.Name);
		if (!actionRecord.Details.IsNullOrWhiteSpace())
		{
			stringBuilder.Append(": ").Append(actionRecord.Details);
		}
		stringBuilder.Append(']');
		return stringBuilder.ToString();
	}

	private static string PhaseArgsToString(PhaseRecord phaseRecord)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (phaseRecord.IsModified)
		{
			if (!phaseRecord.Details.IsNullOrWhiteSpace())
			{
				stringBuilder.Append(phaseRecord.Details);
			}
			if (!phaseRecord.Modifiers.Empty())
			{
				bool flag = true;
				stringBuilder.Append(" (Modified by ");
				string[] modifiers = phaseRecord.Modifiers;
				foreach (string text in modifiers)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.AppendWithColor(OrangeText, text);
				}
				stringBuilder.Append(")");
			}
		}
		if (phaseRecord.IsCanceled)
		{
			if (phaseRecord.CancelCause == CancelCause.Reaction)
			{
				stringBuilder.AppendWithColor(RedText, " (Canceled by: <color=").Append(OrangeText).Append(">")
					.Append(phaseRecord.CancelSource ?? "missing-ref")
					.Append("</color>)");
			}
			else
			{
				stringBuilder.AppendWithColor(RedText, " (Canceled because: ", phaseRecord.CancelCause.ToString(), ")");
			}
		}
		if (phaseRecord.ExceptionString != null)
		{
			stringBuilder.AppendWithColor(RedText, "Error (see log for details): ", phaseRecord.ExceptionString);
		}
		if (stringBuilder.Length <= 0)
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	public static string Dump(ActionRecord root)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ActionToSingleLine(root));
		DumpPhases(root.Phases, stringBuilder, "     ");
		return stringBuilder.ToString();
	}

	public static string ToYaml(ActionRecord root)
	{
		using StringWriter stringWriter = new StringWriter
		{
			NewLine = "\n"
		};
		new Serializer().Serialize(stringWriter, root);
		return stringWriter.ToString();
	}
}
