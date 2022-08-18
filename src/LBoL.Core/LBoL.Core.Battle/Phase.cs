using System;
using System.Collections;
using JetBrains.Annotations;

namespace LBoL.Core.Battle;

public class Phase
{
	private readonly WeakReference<BattleAction> _action = new WeakReference<BattleAction>(null);

	[CanBeNull]
	private readonly Action _handler;

	[CanBeNull]
	private readonly IEnumerator _coroutineHandler;

	private readonly bool _hasViewer;

	public BattleAction Action
	{
		get
		{
			if (!_action.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		private set
		{
			_action.SetTarget(value);
		}
	}

	public string Name { get; }

	public string DebugDetails => Action.ExportDebugDetails();

	public bool IsModified => Action.IsModified;

	public string[] Modifiers => Action.Modifiers;

	public bool IsCanceled => Action.IsCanceled;

	public CancelCause CancelCause => Action.CancelCause;

	[CanBeNull]
	public GameEntity CancelSource => Action.CancelSource;

	[CanBeNull]
	public Exception Exception { get; private set; }

	public void ClearModifiers()
	{
		Action.ClearModifiers();
	}

	internal Phase(BattleAction action, string name, Action handler, bool hasViewer = false)
	{
		Action = action;
		Name = name;
		_handler = handler;
		_hasViewer = hasViewer;
	}

	internal Phase(BattleAction action, string name, IEnumerator handler, bool hasViewer = false)
	{
		Action = action;
		Name = name;
		_coroutineHandler = handler;
		_hasViewer = hasViewer;
	}

	public IEnumerator Flow()
	{
		if (IsCanceled)
		{
			yield break;
		}
		if (_handler != null)
		{
			try
			{
				_handler();
			}
			catch (Exception exception)
			{
				Exception = exception;
			}
		}
		else if (_coroutineHandler != null)
		{
			while (true)
			{
				try
				{
					if (!_coroutineHandler.MoveNext())
					{
						break;
					}
				}
				catch (Exception exception2)
				{
					Exception = exception2;
					yield break;
				}
				yield return _coroutineHandler.Current;
			}
		}
		if (!IsCanceled && _hasViewer && Exception == null)
		{
			yield return Action.Battle.ActionViewer.View(Action);
		}
	}
}
