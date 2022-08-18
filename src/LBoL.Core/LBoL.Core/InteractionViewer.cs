using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Battle;

namespace LBoL.Core;

public delegate IEnumerator InteractionViewer<in TInteraction>(TInteraction interaction) where TInteraction : Interaction;
public class InteractionViewer
{
	private readonly Dictionary<Type, List<Delegate>> _viewerDict = new Dictionary<Type, List<Delegate>>();

	public void Register<T>(InteractionViewer<T> viewer) where T : Interaction
	{
		if (!_viewerDict.TryGetValue(typeof(T), out var value))
		{
			value = new List<Delegate>();
			_viewerDict.Add(typeof(T), value);
		}
		value.Add(viewer);
	}

	public void Unregister<T>(InteractionViewer<T> viewer) where T : Interaction
	{
		if (_viewerDict.TryGetValue(typeof(T), out var value))
		{
			value.Remove(viewer);
		}
	}

	public IEnumerator View(Interaction interaction)
	{
		if (!_viewerDict.TryGetValue(interaction.GetType(), out var value))
		{
			return null;
		}
		return value.Select((Delegate viewer) => (IEnumerator)viewer.Method.Invoke(viewer.Target, new object[1] { interaction })).FirstOrDefault((IEnumerator i) => i != null);
	}
}
