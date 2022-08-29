using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Presentation.Bullet;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LBoL.Presentation.UI;

public sealed class UiManager : MonoBehaviour
{
	private static UiManager _instance;

	[SerializeField]
	private RectTransform baseLayer;

	[SerializeField]
	private RectTransform normalLayer;

	[SerializeField]
	private RectTransform bottomLayer;

	[SerializeField]
	private RectTransform visualNovelLayer;

	[SerializeField]
	private RectTransform topLayer;

	[SerializeField]
	private RectTransform topmostLayer;

	[SerializeField]
	private RectTransform dialogLayer;

	[SerializeField]
	private RectTransform tooltipLayer;

	[SerializeField]
	private RectTransform highlightLayer;

	[SerializeField]
	private LoadingScreen loadingScreen;

	[SerializeField]
	private GameObject inputBlocker;

	[SerializeField]
	private InputActionAsset inputActions;

	private Canvas _canvas;

	private readonly Dictionary<Type, UiPanelBase> _panelTable = new Dictionary<Type, UiPanelBase>();

	private readonly Dictionary<Type, UiDialogBase> _dialogTable = new Dictionary<Type, UiDialogBase>();

	private UiDialogBase _currentDialog;

	private readonly Stack<IInputActionHandler> _actionHandlerStack = new Stack<IInputActionHandler>();

	private bool _isHidingUI;

	public static UiManager Instance
	{
		get
		{
			UiManager instance = _instance;
			if ((object)instance == null || !instance)
			{
				throw new InvalidOperationException("UiManager is not instantiated.");
			}
			return instance;
		}
	}

	public InputAction DebugMenuAction { get; private set; }

	public InputAction DebugConsoleAction { get; private set; }

	public InputAction DebugBattleLogAction { get; private set; }

	public static bool IsShowingLoading { get; private set; }

	private bool IsHidingUI
	{
		get
		{
			return _isHidingUI;
		}
		set
		{
			_isHidingUI = value;
			_canvas.enabled = !value;
		}
	}

	public static bool IsBlockingInput
	{
		get
		{
			return _instance.inputBlocker.activeSelf;
		}
		set
		{
			_instance.inputBlocker.SetActive(value);
		}
	}

	private void Awake()
	{
		_instance = this;
		_canvas = GetComponent<Canvas>();
		inputBlocker.SetActive(value: false);
		InputActionMap inputActionMap = inputActions.FindActionMap("Debug");
		DebugMenuAction = inputActionMap["DebugMenu"];
		DebugConsoleAction = inputActionMap["DebugConsole"];
		DebugBattleLogAction = inputActionMap["DebugBattleLog"];
		InputActionMap inputActionMap2 = inputActions.FindActionMap("UI");
		inputActionMap2.Enable();
		InputAction inputAction = inputActionMap2["Confirm"];
		InputAction inputAction2 = inputActionMap2["Cancel"];
		InputAction inputAction3 = inputActionMap2["Navigate"];
		InputAction inputAction4 = inputActionMap2["SkipDialog"];
		InputAction inputAction5 = inputActionMap2["ShowEnemyMoveOrder"];
		_ = inputActionMap2["SwitchHideUI"];
		inputAction.performed += (InputAction.CallbackContext _) =>
		{
			TryGetInputHandler()?.OnConfirm();
		};
		inputAction2.performed += (InputAction.CallbackContext _) =>
		{
			TryGetInputHandler()?.OnCancel();
		};
		inputAction3.performed += (InputAction.CallbackContext ctx) =>
		{
			IInputActionHandler inputActionHandler = TryGetInputHandler();
			if (inputActionHandler != null)
			{
				var (num3, num4) = ctx.ReadValue<Vector2>();
				NavigateDirection dir = ((!(Math.Abs(num3) > Math.Abs(num4))) ? ((num4 > 0f) ? NavigateDirection.Up : NavigateDirection.Down) : ((!(num3 < 0f)) ? NavigateDirection.Right : NavigateDirection.Left));
				inputActionHandler.OnNavigate(dir);
			}
		};
		inputAction4.performed += (InputAction.CallbackContext _) =>
		{
			TryGetInputHandler()?.BeginSkipDialog();
		};
		inputAction4.canceled += (InputAction.CallbackContext _) =>
		{
			TryGetInputHandler()?.EndSkipDialog();
		};
		inputAction5.performed += (InputAction.CallbackContext _) =>
		{
			TryGetInputHandler()?.BeginShowEnemyMoveOrder();
		};
		inputAction5.canceled += (InputAction.CallbackContext _) =>
		{
			TryGetInputHandler()?.EndShowEnemyMoveOrder();
		};
	}

	private IInputActionHandler TryGetInputHandler()
	{
		if (inputBlocker.gameObject.activeSelf)
		{
			return null;
		}
		if (!_actionHandlerStack.TryPeek(out var result))
		{
			return null;
		}
		return result;
	}

	public static void PushActionHandler(IInputActionHandler handler)
	{
		if (Instance._actionHandlerStack.TryPeek(out var result))
		{
			result.Reset();
		}
		Instance._actionHandlerStack.Push(handler);
	}

	public static void PopActionHandler(IInputActionHandler handler)
	{
		IInputActionHandler inputActionHandler = Instance._actionHandlerStack.Pop();
		if (inputActionHandler != handler)
		{
			Debug.LogError("[UiManager] ActionHandler top " + inputActionHandler.GetType().Name + " is not " + handler.GetType().Name);
		}
	}

	public static void ClearActionHandler()
	{
		Instance._actionHandlerStack.Clear();
	}

	public static void EnterGameRun(GameRunController gameRun)
	{
		foreach (UiPanelBase value in Instance._panelTable.Values)
		{
			value.EnterGameRun(gameRun);
		}
	}

	public static void LeaveGameRun()
	{
		foreach (UiPanelBase value in Instance._panelTable.Values)
		{
			value.LeaveGameRun();
		}
	}

	public static void EnterBattle(BattleController battle)
	{
		foreach (UiPanelBase value in Instance._panelTable.Values)
		{
			value.EnterBattle(battle);
		}
	}

	public static void LeaveBattle()
	{
		GunManager.ClearAll();
		foreach (UiPanelBase value in Instance._panelTable.Values)
		{
			value.LeaveBattle();
		}
	}

	private async UniTask<UiBase> InternalLoadPanelAsync(Type panelType, string parentFolder, bool show)
	{
		if (_panelTable.ContainsKey(panelType))
		{
			throw new InvalidOperationException("Already loaded panel '" + panelType.Name + "'");
		}
		UiPanelBase component = (await ResourcesHelper.LoadUiPanelAsync(parentFolder, panelType.Name)).GetComponent<UiPanelBase>();
		UiPanelBase panel = UnityEngine.Object.Instantiate(component, component.Layer switch
		{
			PanelLayer.Normal => (Transform)normalLayer, 
			PanelLayer.Base => baseLayer, 
			PanelLayer.Bottom => bottomLayer, 
			PanelLayer.VisualNovel => visualNovelLayer, 
			PanelLayer.Top => topLayer, 
			PanelLayer.Topmost => topmostLayer, 
			PanelLayer.Tooltip => tooltipLayer, 
			_ => throw new ArgumentOutOfRangeException($"Invalid panel layer {component.Layer}"), 
		}, worldPositionStays: false);
		panel.name = panelType.Name;
		await panel.InitializeAsync();
		await panel.CustomLocalizationAsync();
		if (!show)
		{
			panel.gameObject.SetActive(value: false);
		}
		_panelTable.Add(panelType, panel);
		if (panelType.TryGetGenericBaseTypeArguments(typeof(UiAdventurePanel<>), out var args))
		{
			GameMaster.RegisterExtraAdventureHandlers(args[0], (IAdventureHandler)panel);
		}
		return panel;
	}

	public static async UniTask<TPanel> LoadPanelAsync<TPanel>([MaybeNull] string parentFolder, bool show = false) where TPanel : UiPanelBase
	{
		return (TPanel)(await Instance.InternalLoadPanelAsync(typeof(TPanel), parentFolder, show));
	}

	public static async UniTask<TPanel> LoadPanelAsync<TPanel>(bool show = false) where TPanel : UiPanelBase
	{
		return (TPanel)(await Instance.InternalLoadPanelAsync(typeof(TPanel), null, show));
	}

	private void InternalUnloadPanel(Type panelType)
	{
		if (!_panelTable.TryGetValue(panelType, out var value))
		{
			throw new InvalidOperationException("Cannot unload panel '" + panelType.Name + "': no such panel found");
		}
		_panelTable.Remove(panelType);
		if (panelType.TryGetGenericBaseTypeArguments(typeof(UiAdventurePanel<>), out var args))
		{
			GameMaster.UnregisterExtraAdventureHandlers(args[0], (IAdventureHandler)value);
		}
		UnityEngine.Object.Destroy(value.gameObject);
		Resources.UnloadUnusedAssets();
	}

	public static void UnloadPanel(Type type)
	{
		Instance.InternalUnloadPanel(type);
	}

	public static void UnloadPanel<TPanel>() where TPanel : UiPanelBase
	{
		Instance.InternalUnloadPanel(typeof(TPanel));
	}

	private async UniTask<UiDialogBase> InternalLoadDialogAsync(Type dialogType, [MaybeNull] string parentFolder)
	{
		if (_dialogTable.ContainsKey(dialogType))
		{
			throw new InvalidOperationException("Already loaded dialog '" + dialogType.Name + "'");
		}
		UiDialogBase component = (await ResourcesHelper.LoadUiDialogAsync(parentFolder, dialogType.Name)).GetComponent<UiDialogBase>();
		UiDialogBase dialog = UnityEngine.Object.Instantiate(component, dialogLayer, worldPositionStays: false);
		dialog.name = dialogType.Name;
		await dialog.InitializeAsync();
		await dialog.CustomLocalizationAsync();
		dialog.gameObject.SetActive(value: false);
		_dialogTable.Add(dialogType, dialog);
		return dialog;
	}

	public static async UniTask<TDialog> LoadDialogAsync<TDialog>(string parentFolder = null) where TDialog : UiDialogBase
	{
		return (TDialog)(await Instance.InternalLoadDialogAsync(typeof(TDialog), parentFolder));
	}

	private UiPanelBase InternalGetPanel(Type panelType)
	{
		if (!_panelTable.TryGetValue(panelType, out var value))
		{
			throw new InvalidOperationException("Cannot get panel '" + panelType.Name + "', not loaded yet.");
		}
		return value;
	}

	public static TPanel GetPanel<TPanel>() where TPanel : UiPanelBase
	{
		return (TPanel)Instance.InternalGetPanel(typeof(TPanel));
	}

	public static void Show<TPanel>() where TPanel : UiPanel
	{
		GetPanel<TPanel>().Show();
	}

	public static void Hide<TPanel>(bool transition = true) where TPanel : UiPanelBase
	{
		GetPanel<TPanel>().Hide(transition);
	}

	private UiDialogBase InternalGetDialog(Type dialogType)
	{
		if (!_dialogTable.TryGetValue(dialogType, out var value))
		{
			throw new InvalidOperationException("Cannot get dialog '" + dialogType.Name + "', not loaded yet.");
		}
		return value;
	}

	public static TDialog GetDialog<TDialog>() where TDialog : UiDialogBase
	{
		return (TDialog)Instance.InternalGetDialog(typeof(TDialog));
	}

	internal static void ShowDialogCheck(UiDialogBase dialog)
	{
		UiManager instance = Instance;
		if ((object)instance._currentDialog != null)
		{
			throw new InvalidOperationException("Cannot show '" + dialog.GetType().Name + "' while showing '" + instance._currentDialog.GetType().Name + "'");
		}
		instance._currentDialog = dialog;
	}

	internal static void HideDialogCheck(UiDialogBase dialog)
	{
		UiManager instance = Instance;
		if ((object)instance._currentDialog != dialog)
		{
			Debug.LogWarning($"Hiding dialog '{dialog.GetType().Name}' while current dialog == '{instance._currentDialog.GetType()}'");
		}
		instance._currentDialog = null;
	}

	internal static IEnumerable<UiBase> EnumerateAll()
	{
		if ((object)_instance == null)
		{
			yield break;
		}
		foreach (KeyValuePair<Type, UiPanelBase> item in _instance._panelTable)
		{
			yield return item.Value;
		}
		foreach (KeyValuePair<Type, UiDialogBase> item2 in _instance._dialogTable)
		{
			yield return item2.Value;
		}
	}

	public static async UniTask ShowLoading(float duration = 0.5f)
	{
		if (!IsShowingLoading)
		{
			IsShowingLoading = true;
			UiManager instance = Instance;
			instance.inputBlocker.SetActive(value: true);
			await instance.loadingScreen.Show(duration);
		}
	}

	public static async UniTask HideLoading(float duration = 0.5f)
	{
		if (IsShowingLoading)
		{
			IsShowingLoading = false;
			UiManager instance = Instance;
			await Instance.loadingScreen.Hide(duration);
			instance.inputBlocker.SetActive(value: false);
			IsShowingLoading = false;
		}
	}

	public static RawImage CreateHighlightRawImage(string name)
	{
		GameObject gameObject = Utils.CreateGameObject(Instance.highlightLayer, name);
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		RawImage rawImage = gameObject.AddComponent<RawImage>();
		rawImage.raycastTarget = false;
		return rawImage;
	}
}
