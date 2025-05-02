using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadNavigationManager : Singleton<GamepadNavigationManager>
{
	public const string INVALID_PANEL = "INVALID_PANEL";

	public UnityEvent OnPanelUpdate = new UnityEvent();

	private List<string> panelStack = new List<string>();

	private List<GamepadNavigationOrigin> origins = new List<GamepadNavigationOrigin>();

	private Dictionary<string, GameObject> overrideOrigins = new Dictionary<string, GameObject>();

	private void OnEnable()
	{
		Singleton<InputDeviceManager>.Instance.OnInputDeviceChanged.AddListener(OnInputDeviceChanged);
	}

	public static void AsnycSelectGameObject(GameObject go)
	{
		Singleton<GamepadNavigationManager>.Instance.StartCoroutine(Singleton<GamepadNavigationManager>.Instance.SelectGameObjectCorutine(go));
	}

	private IEnumerator SelectGameObjectCorutine(GameObject go)
	{
		yield return new WaitForEndOfFrame();
		if (go != null)
		{
			EventSystem.current.SetSelectedGameObject(go);
		}
	}

	public void SetAvailable(bool value)
	{
		if (value)
		{
			panelStack.RemoveAll((string panel) => panel == "INVALID_PANEL");
		}
		else
		{
			panelStack.Add("INVALID_PANEL");
		}
		OnPanelUpdate.Invoke();
	}

	public void AddPanel(IInteractablePanel panel)
	{
		panelStack.Add(panel.GetPanelName());
		OnPanelUpdate.Invoke();
	}

	public void RemovePanel(IInteractablePanel panel)
	{
		panelStack.RemoveAll((string p) => p == panel.GetPanelName());
		OnPanelUpdate.Invoke();
	}

	public string GetTopPanel()
	{
		if (panelStack.Count == 0)
		{
			return "INVALID_PANEL";
		}
		if (panelStack.Where((string panel) => panel == "MessageDialog").Count() > 0)
		{
			return "MessageDialog";
		}
		return panelStack[panelStack.Count - 1];
	}

	public static void AddOrigin(GamepadNavigationOrigin origin)
	{
		Singleton<GamepadNavigationManager>.Instance.origins.Add(origin);
	}

	public static void RemoveOrigin(GamepadNavigationOrigin origin)
	{
		Singleton<GamepadNavigationManager>.Instance?.origins.Remove(origin);
	}

	public static void SetOverrideOrigin(GameObject go, string panelName)
	{
		if (Singleton<GamepadNavigationManager>.Instance.overrideOrigins.ContainsKey(panelName))
		{
			Singleton<GamepadNavigationManager>.Instance.overrideOrigins[panelName] = go;
		}
		else
		{
			Singleton<GamepadNavigationManager>.Instance.overrideOrigins.Add(panelName, go);
		}
	}

	public static void RefreshSelection()
	{
		if (Singleton<GamepadNavigationManager>.Instance.origins.Count == 0 || Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.Gamepad)
		{
			return;
		}
		EventSystem.current.SetSelectedGameObject(null, null);
		string topPanel = Singleton<GamepadNavigationManager>.Instance.GetTopPanel();
		if (Singleton<GamepadNavigationManager>.Instance.overrideOrigins.ContainsKey(topPanel))
		{
			GameObject gameObject = Singleton<GamepadNavigationManager>.Instance.overrideOrigins[topPanel];
			Singleton<GamepadNavigationManager>.Instance.overrideOrigins.Remove(topPanel);
			if (gameObject != null)
			{
				AsnycSelectGameObject(gameObject);
			}
		}
		else
		{
			AsnycSelectGameObject(Singleton<GamepadNavigationManager>.Instance.origins.LastOrDefault().gameObject);
		}
	}

	private void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		if (inputDevice == InputDeviceType.Gamepad)
		{
			RefreshSelection();
		}
	}
}
