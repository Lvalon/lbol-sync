using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using JetBrains.Annotations;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using UnityEngine;
using UnityEngine.Scripting;

namespace LBoL.Core;

[RequireDerived]
public abstract class GameEntity : IInitializable, INotifyChanged
{
	public string Id { get; private set; }

	public string DebugName => "<" + Id + ">(" + Name + ")";

	[UsedImplicitly]
	[LocalizeProperty(Name = "Name")]
	public string BaseName { get; internal set; }

	[LocalizeProperty(Name = "Description", IsDecorated = true)]
	[UsedImplicitly]
	public string BaseDescription { get; internal set; }

	public virtual string Name => BaseName;

	public virtual string IconName => Id;

	public virtual string OverrideIconName
	{
		[return: MaybeNull]
		get
		{
			return null;
		}
	}

	[UsedImplicitly]
	public virtual string PlayerName => GameRun?.Player.NarrativeShortName ?? "Game.DefaultPlayerName".Localize();

	public virtual string Description
	{
		get
		{
			try
			{
				string baseDescription = GetBaseDescription();
				if (baseDescription == null)
				{
					Debug.LogError("<" + DebugName + ">.GetBaseDescription() returns null");
					return "";
				}
				return baseDescription.RuntimeFormat(_descriptionWrapper);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return "<Error>";
			}
		}
	}

	internal abstract GameEventPriority DefaultEventPriority { get; }

	internal GameEntityDescriptionWrapper _descriptionWrapper { get; private set; }

	public GameRunController GameRun { get; internal set; }

	public event Action PropertyChanged;

	public abstract void Relocalize();

	protected virtual string GetBaseDescription()
	{
		return BaseDescription;
	}

	protected virtual void React(Reactor reactor)
	{
		throw new NotSupportedException("Cannot react from " + GetType().Name);
	}

	protected void React(IEnumerable<BattleAction> sequencedReactor)
	{
		React(new Reactor(sequencedReactor));
	}

	protected void React(LazyActionReactor lazyActionReactor)
	{
		React(new Reactor(lazyActionReactor));
	}

	protected void React(LazySequencedReactor lazySequencedReactor)
	{
		React(new Reactor(lazySequencedReactor));
	}

	public virtual void Initialize()
	{
		Id = GetType().Name;
		_descriptionWrapper = CreateDescriptionWrapper();
	}

	internal virtual GameEntityDescriptionWrapper CreateDescriptionWrapper()
	{
		return new GameEntityDescriptionWrapper(this);
	}

	public virtual void NotifyChanged()
	{
		PropertyChanged?.Invoke();
	}
}
