using System;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;

namespace LBoL.Presentation.UI;

public abstract class UiDialogBase : UiBase, IInteractablePanel
{
	public string GetPanelName()
	{
		string text = gameObject.name;
		if (!text.Contains("(clone)", StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}
		return text.Replace("(clone)", "", StringComparison.OrdinalIgnoreCase).Trim();
	}

	public GameObject GetGameObject()
	{
		return gameObject;
	}

	protected sealed override void OnTransitionInFinished()
	{
		base.OnTransitionInFinished();
		if (!enableGamepadInputInTransitionIn)
		{
			Singleton<GamepadNavigationManager>.Instance.AddPanel(this);
			Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: true);
		}
		GamepadNavigationManager.RefreshSelection();
	}

	protected sealed override void OnTransitionOutFinished()
	{
		base.OnTransitionOutFinished();
		Singleton<GamepadNavigationManager>.Instance.RemovePanel(this);
		Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: true);
		GamepadNavigationManager.RefreshSelection();
	}
}
