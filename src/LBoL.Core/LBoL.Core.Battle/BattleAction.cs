using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using LBoL.Base.Extensions;

namespace LBoL.Core.Battle;

public abstract class BattleAction
{
	private readonly WeakReference<BattleController> _battle = new WeakReference<BattleController>(null);

	private readonly WeakReference<GameEntity> _source = new WeakReference<GameEntity>(null);

	internal bool Resolved { get; set; }

	public BattleController Battle
	{
		get
		{
			if (!_battle.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		internal set
		{
			_battle.SetTarget(value);
		}
	}

	public GameEntity Source
	{
		get
		{
			if (!_source.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		private set
		{
			_source.SetTarget(value);
		}
	}

	public ActionCause Cause { get; private set; }

	public abstract bool IsModified { get; }

	public abstract string[] Modifiers { get; }

	public abstract bool IsCanceled { get; }

	public abstract CancelCause CancelCause { get; }

	public virtual GameEntity CancelSource => null;

	public virtual string Name => GetType().Name.TryRemoveEnd("Action");

	internal abstract IEnumerable<Phase> GetPhases();

	protected BattleAction()
		: this(ActionCause.None)
	{
	}

	private BattleAction(ActionCause cause)
	{
		Cause = cause;
	}

	public virtual BattleAction SetCause(ActionCause cause)
	{
		Cause = cause;
		return this;
	}

	public virtual BattleAction SetSource(GameEntity source)
	{
		Source = source;
		return this;
	}

	public abstract void ClearModifiers();

	internal Phase CreateEventPhase<TEventArgs>(string name, TEventArgs args, [MaybeNull] GameEvent<TEventArgs> e) where TEventArgs : GameEventArgs
	{
		return CreatePhase(name, () =>
		{
			e?.Execute(args);
		});
	}

	internal Phase CreatePhase(string name, Action handler, bool hasViewer = false)
	{
		return new Phase(this, name, handler, hasViewer);
	}

	internal Phase CreatePhase(string name, IEnumerator handler, bool hasViewer = false)
	{
		return new Phase(this, name, handler, hasViewer);
	}

	protected void React(Reactor reactor, GameEntity source = null, ActionCause? cause = null)
	{
		Battle.React(reactor, source ?? Source, cause ?? Cause);
	}

	[return: MaybeNull]
	public abstract string ExportDebugDetails();
}
