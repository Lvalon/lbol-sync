using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;

namespace LBoL.Presentation.UI;

public abstract class UiPanel : UiPanelBase
{
	public void Show()
	{
		if (IsVisible)
		{
			Debug.LogError("Cannot reshow " + GetType().Name);
			return;
		}
		if (!enableGamepadInputInTransitionIn)
		{
			Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: false);
		}
		else
		{
			Singleton<GamepadNavigationManager>.Instance.AddPanel(this);
		}
		KillTransitionOut();
		gameObject.SetActive(value: true);
		OnShowing();
		IsVisible = true;
		DoTransitionIn();
	}

	protected virtual void OnShowing()
	{
	}
}
public abstract class UiPanel<TPayload> : UiPanelBase
{
	public void Show(TPayload payload)
	{
		if (IsVisible)
		{
			Debug.LogError("Cannot reshow " + GetType().Name);
			return;
		}
		if (!enableGamepadInputInTransitionIn)
		{
			Singleton<GamepadNavigationManager>.Instance.SetAvailable(value: false);
		}
		else
		{
			Singleton<GamepadNavigationManager>.Instance.AddPanel(this);
		}
		KillTransitionOut();
		gameObject.SetActive(value: true);
		OnShowing(payload);
		IsVisible = true;
		DoTransitionIn();
	}

	protected virtual void OnShowing(TPayload payload)
	{
	}
}
