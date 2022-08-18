using System;
using System.Collections.Generic;

namespace LBoL.Core;

public sealed class GameEvent<T> where T : GameEventArgs
{
	private class HandlerEntry
	{
		public GameEventHandler<T> Handler { get; set; }

		public Predicate<T> Filter { get; set; }
	}

	private readonly SortedDictionary<GameEventPriority, List<HandlerEntry>> _invocationListDict = new SortedDictionary<GameEventPriority, List<HandlerEntry>>();

	internal void AddHandler(GameEventHandler<T> handler, Predicate<T> filter, GameEventPriority priority)
	{
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		if (!_invocationListDict.TryGetValue(priority, out var value))
		{
			value = new List<HandlerEntry>();
			_invocationListDict.Add(priority, value);
		}
		value.Add(new HandlerEntry
		{
			Handler = handler,
			Filter = filter
		});
	}

	public void AddHandler(GameEventHandler<T> handler, GameEventPriority priority)
	{
		AddHandler(handler, null, priority);
	}

	public void RemoveHandler(GameEventHandler<T> handler, GameEventPriority priority)
	{
		if (!_invocationListDict.TryGetValue(priority, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].Handler == handler)
			{
				value.RemoveAt(i);
				break;
			}
		}
	}

	internal void Execute(T args)
	{
		if (args.IsCanceled)
		{
			return;
		}
		foreach (KeyValuePair<GameEventPriority, List<HandlerEntry>> item in _invocationListDict)
		{
			item.Deconstruct(out var _, out var value);
			foreach (HandlerEntry item2 in value)
			{
				if (item2.Filter == null || item2.Filter(args))
				{
					item2.Handler(args);
					if (args.IsCanceled)
					{
						return;
					}
				}
			}
		}
	}
}
