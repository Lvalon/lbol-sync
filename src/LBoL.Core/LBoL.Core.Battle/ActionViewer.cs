using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.Core.Battle;

public class ActionViewer
{
	private abstract class ViewerEntryBase
	{
		public abstract IEnumerator DynamicView(BattleAction action);
	}

	private class ViewerEntry<TAction> : ViewerEntryBase where TAction : BattleAction
	{
		private readonly List<(BattleActionViewer<TAction> viewer, Predicate<TAction> filter)> _viewers = new List<(BattleActionViewer<TAction>, Predicate<TAction>)>();

		public void Register(BattleActionViewer<TAction> viewer, Predicate<TAction> filter)
		{
			_viewers.Add((viewer, filter));
		}

		public void Unregister(BattleActionViewer<TAction> viewer)
		{
			_viewers.RemoveAll(((BattleActionViewer<TAction> viewer, Predicate<TAction> filter) pair) => pair.viewer == viewer);
		}

		public override IEnumerator DynamicView(BattleAction action)
		{
			if (!(action is TAction val))
			{
				throw new InvalidOperationException("ActionViewer<" + typeof(TAction).Name + "> views unmatched " + action.GetType().Name);
			}
			foreach (var (battleActionViewer, predicate) in _viewers)
			{
				if (predicate == null || predicate(val))
				{
					IEnumerator enumerator2 = battleActionViewer(val);
					if (enumerator2 != null)
					{
						return enumerator2;
					}
				}
			}
			return null;
		}
	}

	private static readonly Dictionary<Type, Type> ViewerTypeTable = new Dictionary<Type, Type>();

	private readonly Dictionary<Type, ViewerEntryBase> _viewerDict = new Dictionary<Type, ViewerEntryBase>();

	private static Type GetActionTypeForViewer(Type type)
	{
		if (ViewerTypeTable.TryGetValue(type, out var value))
		{
			return value;
		}
		ActionViewerTypeAttribute customAttribute = type.GetCustomAttribute<ActionViewerTypeAttribute>();
		if (customAttribute != null && (object)customAttribute.Type != null)
		{
			value = customAttribute.Type;
			if (!type.IsSubclassOf(value))
			{
				throw new InvalidOperationException($"Cannot set {value} as {type}'s viewer type");
			}
		}
		else
		{
			value = type;
		}
		ViewerTypeTable.Add(type, value);
		return value;
	}

	public void Register<TAction>(BattleActionViewer<TAction> viewer, Predicate<TAction> filter = null) where TAction : BattleAction
	{
		ViewerEntry<TAction> viewerEntry;
		if (_viewerDict.TryGetValue(typeof(TAction), out var value))
		{
			viewerEntry = (ViewerEntry<TAction>)value;
		}
		else
		{
			viewerEntry = new ViewerEntry<TAction>();
			_viewerDict.Add(typeof(TAction), viewerEntry);
		}
		viewerEntry.Register(viewer, filter);
	}

	public void Unregister<TAction>(BattleActionViewer<TAction> viewer) where TAction : BattleAction
	{
		if (_viewerDict.TryGetValue(typeof(TAction), out var value))
		{
			((ViewerEntry<TAction>)value).Unregister(viewer);
		}
	}

	internal IEnumerator View(BattleAction action)
	{
		if (!_viewerDict.TryGetValue(GetActionTypeForViewer(action.GetType()), out var value))
		{
			return null;
		}
		return value.DynamicView(action);
	}
}
