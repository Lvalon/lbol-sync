using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadNavigationManager : Singleton<GamepadNavigationManager>
{
	public const string INVALID_PANEL = "INVALID_PANEL";

	public const string PLAY_BOARD_GROUP = "PLAY_BOARD_GROUP";

	public const string PLAY_BOARD_TEMP_LOCK = "PLAY_BOARD_TEMP_LOCK";

	public UnityEvent OnPanelUpdate = new UnityEvent();

	private List<string> panelStack = new List<string>();

	private List<GamepadNavigationOrigin> origins = new List<GamepadNavigationOrigin>();

	private Dictionary<string, GameObject> overrideOrigins = new Dictionary<string, GameObject>();

	private Coroutine selectionCoroutine;

	private void OnEnable()
	{
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
	}

	public static void AsnycSelectGameObject(GameObject go, bool forceAsnyc = false)
	{
		if (Singleton<GamepadNavigationManager>.Instance.selectionCoroutine != null)
		{
			if (!forceAsnyc)
			{
				return;
			}
			Singleton<GamepadNavigationManager>.Instance.StopCoroutine(Singleton<GamepadNavigationManager>.Instance.selectionCoroutine);
			Singleton<GamepadNavigationManager>.Instance.selectionCoroutine = null;
		}
		Singleton<GamepadNavigationManager>.Instance.selectionCoroutine = Singleton<GamepadNavigationManager>.Instance.StartCoroutine(Singleton<GamepadNavigationManager>.Instance.SelectGameObjectCorutine(go));
	}

	private IEnumerator SelectGameObjectCorutine(GameObject go)
	{
		yield return new WaitForEndOfFrame();
		EventSystem.current.SetSelectedGameObject(go);
		Singleton<GamepadNavigationManager>.Instance.selectionCoroutine = null;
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
		string panelName = panel.GetPanelName();
		if (panel.GetGameObject().TryGetComponent<GamepadCanvasPlayBoardBinder>(out var _))
		{
			SetPlayBoardGroupActive(active: true);
			return;
		}
		if (panelName == "BackgroundPanel")
		{
			OnPanelUpdate.Invoke();
			return;
		}
		panelStack.Add(panel.GetPanelName());
		OnPanelUpdate.Invoke();
	}

	public void AddPanel(string panelName)
	{
		panelStack.Add(panelName);
		OnPanelUpdate.Invoke();
	}

	public void RemovePanel(IInteractablePanel panel)
	{
		panelStack.RemoveAll((string p) => p == panel.GetPanelName());
		OnPanelUpdate.Invoke();
	}

	public void RemovePanel(string panelName)
	{
		panelStack.RemoveAll((string p) => p == panelName);
		OnPanelUpdate.Invoke();
	}

	public void SetPlayBoardGroupActive(bool active)
	{
		if (active)
		{
			if (!panelStack.Contains("PLAY_BOARD_GROUP"))
			{
				panelStack.Add("PLAY_BOARD_GROUP");
			}
		}
		else
		{
			panelStack.RemoveAll((string panel) => panel == "PLAY_BOARD_GROUP");
		}
		OnPanelUpdate.Invoke();
	}

	public void SetPlayBoardTempLockActive(bool active)
	{
		if (active)
		{
			if (!panelStack.Contains("PLAY_BOARD_TEMP_LOCK"))
			{
				panelStack.Add("PLAY_BOARD_TEMP_LOCK");
			}
		}
		else
		{
			panelStack.RemoveAll((string panel) => panel == "PLAY_BOARD_TEMP_LOCK");
		}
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
		if (panelStack.Where((string panel) => panel == "SettingPanel").Count() > 0)
		{
			return "SettingPanel";
		}
		return panelStack[panelStack.Count - 1];
	}

	public static void AddOrigin(GamepadNavigationOrigin origin)
	{
		if (origin.gameObject.name == "NextButton")
		{
			Singleton<GamepadNavigationManager>.Instance.origins.Insert(0, origin);
		}
		else
		{
			Singleton<GamepadNavigationManager>.Instance.origins.Add(origin);
		}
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
			return;
		}
		for (int num = Singleton<GamepadNavigationManager>.Instance.origins.Count - 1; num >= 0; num--)
		{
			GamepadNavigationOrigin gamepadNavigationOrigin = Singleton<GamepadNavigationManager>.Instance.origins[num];
			if (gamepadNavigationOrigin != null && gamepadNavigationOrigin.gameObject != null && gamepadNavigationOrigin.gameObject.activeInHierarchy)
			{
				AsnycSelectGameObject(gamepadNavigationOrigin.gameObject);
				break;
			}
		}
	}

	private void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		if (inputDevice == InputDeviceType.Gamepad)
		{
			RefreshSelection();
			return;
		}
		EventSystem.current.SetSelectedGameObject(null, null);
		AsnycSelectGameObject(null, forceAsnyc: true);
	}

	private void OnInputTrigger(object obj, InputActionChange change)
	{
		if (EventSystem.current.currentSelectedGameObject == null && GetTopPanel() != "INVALID_PANEL")
		{
			RefreshSelection();
		}
	}
}
