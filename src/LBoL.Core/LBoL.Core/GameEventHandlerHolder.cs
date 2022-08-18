using System;
using System.Collections.Generic;

namespace LBoL.Core;

public class GameEventHandlerHolder
{
	private readonly List<Action> _removeHandlerFunctions = new List<Action>();

	public void HandleEvent<T>(GameEvent<T> e, GameEventHandler<T> action, GameEventPriority priority) where T : GameEventArgs
	{
		e.AddHandler(action, priority);
		_removeHandlerFunctions.Add(() =>
		{
			e.RemoveHandler(action, priority);
		});
	}

	public void ClearEventHandlers()
	{
		foreach (Action removeHandlerFunction in _removeHandlerFunctions)
		{
			removeHandlerFunction();
		}
	}
}
