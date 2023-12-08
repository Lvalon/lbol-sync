using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.Core;

[Localizable]
public abstract class JadeBox : GameEntity
{
	private readonly GameEventHandlerHolder _gameRunHandlerHolder = new GameEventHandlerHolder();

	private readonly GameEventHandlerHolder _battleHandlerHolder = new GameEventHandlerHolder();

	public JadeBoxConfig Config { get; private set; }

	public override string Description
	{
		get
		{
			try
			{
				string baseDescription = GetBaseDescription();
				return (baseDescription == null) ? "" : baseDescription.RuntimeFormat(FormatWrapper);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				return "<Error>";
			}
		}
	}

	public virtual string IconName => Id;

	internal override GameEventPriority DefaultEventPriority => (GameEventPriority)Config.Order;

	public int Value1 => Config.Value1 ?? throw new InvalidDataException(DebugName + " has no 'Value1' in config");

	public int Value2 => Config.Value2 ?? throw new InvalidDataException(DebugName + " has no 'Value2' in config");

	public int Value3 => Config.Value3 ?? throw new InvalidDataException(DebugName + " has no 'Value3' in config");

	[UsedImplicitly]
	public ManaGroup Mana => Config.Mana ?? throw new InvalidDataException("<" + Id + "> has empty Mana config");

	public BattleController Battle => GameRun?.Battle;

	public event Action Activating;

	protected override string LocalizeProperty(string key, bool decorated = false, bool required = true)
	{
		return TypeFactory<JadeBox>.LocalizeProperty(Id, key, decorated, required);
	}

	protected virtual IReadOnlyList<string> LocalizeListProperty(string key, bool required = true)
	{
		return TypeFactory<JadeBox>.LocalizeListProperty(Id, key, required);
	}

	public override void Initialize()
	{
		base.Initialize();
		Config = JadeBoxConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find JadeBox config for <" + Id + ">");
		}
	}

	internal void TriggerGain(GameRunController gameRun)
	{
		OnGain(gameRun);
	}

	internal void TriggerAdded()
	{
		OnAdded();
	}

	internal void EnterBattle()
	{
		OnEnterBattle();
	}

	internal void LeaveBattle()
	{
		OnLeaveBattle();
		_battleHandlerHolder.ClearEventHandlers();
	}

	protected virtual void OnGain(GameRunController gameRun)
	{
	}

	protected virtual void OnAdded()
	{
	}

	protected virtual void OnEnterBattle()
	{
	}

	protected virtual void OnLeaveBattle()
	{
	}

	public void NotifyActivating()
	{
		Activating?.Invoke();
	}

	protected override void React(Reactor reactor)
	{
		if (Battle == null)
		{
			Debug.LogError("[JadeBox: " + DebugName + "] Cannot react outside battle");
		}
		else
		{
			Battle.React(reactor, this, ActionCause.JadeBox);
		}
	}

	public virtual IEnumerable<IDisplayWord> EnumerateDisplayWords(bool verbose)
	{
		return Library.InternalEnumerateDisplayWords(GameRun, Config.Keywords, Config.RelativeEffects, verbose);
	}

	public virtual IEnumerable<Card> EnumerateRelativeCards()
	{
		IReadOnlyList<string> readOnlyList = Config.RelativeCards ?? Array.Empty<string>();
		foreach (string item in readOnlyList)
		{
			Card card;
			if (item.Last() == '+')
			{
				string text = item;
				card = Library.CreateCard(text.Substring(0, text.Length - 1));
				card.Upgrade();
			}
			else
			{
				card = Library.CreateCard(item);
			}
			card.GameRun = GameRun;
			yield return card;
		}
	}

	protected void HandleGameRunEvent<TEventArgs>(GameEvent<TEventArgs> @event, GameEventHandler<TEventArgs> handler, GameEventPriority priority) where TEventArgs : GameEventArgs
	{
		_gameRunHandlerHolder.HandleEvent(@event, handler, priority);
	}

	protected void HandleGameRunEvent<TEventArgs>(GameEvent<TEventArgs> @event, GameEventHandler<TEventArgs> handler) where TEventArgs : GameEventArgs
	{
		HandleGameRunEvent(@event, handler, DefaultEventPriority);
	}

	protected void HandleBattleEvent<TEventArgs>(GameEvent<TEventArgs> @event, GameEventHandler<TEventArgs> handler, GameEventPriority priority) where TEventArgs : GameEventArgs
	{
		_battleHandlerHolder.HandleEvent(@event, handler, priority);
	}

	protected void HandleBattleEvent<TEventArgs>(GameEvent<TEventArgs> @event, GameEventHandler<TEventArgs> handler) where TEventArgs : GameEventArgs
	{
		HandleBattleEvent(@event, handler, DefaultEventPriority);
	}

	protected void ReactBattleEvent<TEventArgs>(GameEvent<TEventArgs> @event, EventSequencedReactor<TEventArgs> reactor, GameEventPriority priority) where TEventArgs : GameEventArgs
	{
		HandleBattleEvent(@event, (TEventArgs args) =>
		{
			React(reactor(args));
		}, priority);
	}

	protected void ReactBattleEvent<TEventArgs>(GameEvent<TEventArgs> @event, EventSequencedReactor<TEventArgs> reactor) where TEventArgs : GameEventArgs
	{
		ReactBattleEvent(@event, reactor, DefaultEventPriority);
	}
}
