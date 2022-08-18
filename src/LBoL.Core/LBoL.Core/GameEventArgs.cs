using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;

namespace LBoL.Core;

public class GameEventArgs
{
	private const string DebugNullStr = "<null>";

	private bool _isCanceled;

	private readonly WeakReference<GameEntity> _cancelSource = new WeakReference<GameEntity>(null);

	private readonly List<WeakReference<GameEntity>> _modifiers = new List<WeakReference<GameEntity>>();

	public bool IsModified { get; internal set; }

	public GameEntity ActionSource { get; internal set; }

	public ActionCause Cause { get; internal set; }

	public bool CanCancel { get; internal set; } = true;

	public bool IsCanceled
	{
		get
		{
			return _isCanceled;
		}
		private set
		{
			if (!CanCancel)
			{
				throw new InvalidOperationException(GetType().Name + " cannot be canceled.");
			}
			_isCanceled = value;
		}
	}

	public CancelCause CancelCause { get; private set; }

	public GameEntity CancelSource
	{
		get
		{
			if (!_cancelSource.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
	}

	internal string[] Modifiers
	{
		get
		{
			List<string> list = new List<string>();
			foreach (WeakReference<GameEntity> modifier in _modifiers)
			{
				if (modifier.TryGetTarget(out var target))
				{
					list.Add(target.Name);
				}
			}
			return list.ToArray();
		}
	}

	protected static string DebugString(GameEntity entity)
	{
		if (entity != null)
		{
			return entity.Name ?? entity.Id;
		}
		return "<null>";
	}

	protected static string DebugString(UnitSelector selector)
	{
		if (selector != null)
		{
			if (selector.Type != TargetType.SingleEnemy)
			{
				return selector.Type.ToString();
			}
			return DebugString(selector.SelectedEnemy);
		}
		return "<null>";
	}

	protected static string DebugString(StatusEffect effect)
	{
		if (effect != null)
		{
			string value = effect.Name ?? effect.Id;
			StringBuilder stringBuilder = new StringBuilder().Append('{').Append(value);
			if (effect.HasLevel)
			{
				stringBuilder.Append(" L: ").Append(effect.Level);
			}
			if (effect.HasDuration)
			{
				stringBuilder.Append(" D: ").Append(effect.Duration);
			}
			if (effect.HasCount)
			{
				stringBuilder.Append(" C: ").Append(effect.Count).Append("/")
					.Append(effect.Limit);
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}
		return "<null>";
	}

	public void CancelBy([JetBrains.Annotations.NotNull] GameEntity source)
	{
		IsCanceled = true;
		CanCancel = false;
		CancelCause = CancelCause.Reaction;
		_cancelSource.SetTarget(source);
	}

	internal void ForceCancelBecause(CancelCause cause)
	{
		_isCanceled = true;
		CanCancel = false;
		CancelCause = cause;
	}

	public void AddModifier(GameEntity entity)
	{
		_modifiers.Add(new WeakReference<GameEntity>(entity));
		IsModified = true;
	}

	internal void ClearModifiers()
	{
		_cancelSource.SetTarget(null);
		IsModified = false;
		_modifiers.Clear();
	}

	protected virtual string GetBaseDebugString()
	{
		return string.Empty;
	}

	[return: MaybeNull]
	public string ExportDebugDetails()
	{
		return GetBaseDebugString();
	}
}
