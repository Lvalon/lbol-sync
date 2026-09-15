using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Presentation.Bullet;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

namespace LBoL.Presentation.UI;

public sealed class UiManager : MonoBehaviour
{
	private static UiManager _instance;

	[SerializeField]
	private RectTransform bottomLayer;

	[SerializeField]
	private RectTransform baseLayer;

	[SerializeField]
	private RectTransform normalLayer;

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

	private InputActionMap _shortcutsMap;

	private InputAction _confirmAction;

	private InputAction _cancelAction;

	private InputAction _submitAction;

	private InputAction _gamepadA;

	private InputAction _gamepadB;

	private InputAction _gamepadX;

	private InputAction _gamepadY;

	private InputAction[] _selectNs;

	private SortedDictionary<ManaColor, InputAction> _poolColor;

	private InputAction _useUs;

	private InputAction _endTurn;

	private InputAction _toggleBaseDeck;

	private InputAction _toggleDrawZone;

	private InputAction _toggleDiscardZone;

	private InputAction _toggleExileZone;

	private InputAction _toggleMap;

	private InputAction _toogleMinimize;

	private InputAction _skipDialogAction;

	private InputAction _showEnemyMoveOrder;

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

	public static bool IsInitialized => _instance;

	public InputAction DebugMenuAction { get; private set; }

	public InputAction DebugConsoleAction { get; private set; }

	public InputAction BattleLog { get; private set; }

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

	public static bool HoveringRightClickInteractionElements { get; set; }

	public event Action OnActionHandlerChanged;

	private void Awake()
	{
		_instance = this;
		_canvas = GetComponent<Canvas>();
		inputBlocker.SetActive(value: false);
		InputActionMap inputActionMap = inputActions.FindActionMap("Debug");
		DebugMenuAction = inputActionMap["DebugMenu"];
		DebugConsoleAction = inputActionMap["DebugConsole"];
		_ = inputActionMap["DebugSwitchHideUI"];
		InputActionMap inputActionMap2 = inputActions.FindActionMap("UI");
		inputActionMap2.Enable();
		_confirmAction = inputActionMap2["Confirm"];
		_cancelAction = inputActionMap2["Cancel"];
		_submitAction = inputActionMap2["Submit"];
		_gamepadA = inputActionMap2["GamepadA"];
		_gamepadB = inputActionMap2["GamepadB"];
		_gamepadX = inputActionMap2["GamepadX"];
		_gamepadY = inputActionMap2["GamepadY"];
		InputAction inputAction = inputActionMap2["Navigate"];
		InputAction inputAction2 = inputActionMap2["RightClick"];
		_confirmAction.performed += (InputAction.CallbackContext ctx) =>
		{
			if (!IsGamepadControl(ctx))
			{
				TryGetInputHandler(ctx)?.OnConfirm();
			}
		};
		_cancelAction.performed += (InputAction.CallbackContext ctx) =>
		{
			if (!IsGamepadControl(ctx))
			{
				TryGetInputHandler(ctx)?.OnCancel();
			}
		};
		_gamepadA.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx)?.OnConfirm();
		};
		_gamepadB.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx)?.OnCancel();
		};
		inputAction2.canceled += (InputAction.CallbackContext ctx) =>
		{
			RightClicked();
		};
		inputAction.performed += (InputAction.CallbackContext ctx) =>
		{
			IInputActionHandler inputActionHandler = TryGetInputHandler(ctx);
			if (inputActionHandler != null)
			{
				var (num3, num4) = ctx.ReadValue<Vector2>();
				NavigateDirection dir = ((!(Math.Abs(num3) > Math.Abs(num4))) ? ((num4 > 0f) ? NavigateDirection.Up : NavigateDirection.Down) : ((!(num3 < 0f)) ? NavigateDirection.Right : NavigateDirection.Left));
				inputActionHandler.OnNavigate(dir);
			}
		};
		_shortcutsMap = inputActions.FindActionMap("Shortcuts");
		_shortcutsMap.Enable();
		_selectNs = (from num in Enumerable.Range(1, 12)
			select _shortcutsMap["Select" + num]).ToArray();
		_poolColor = new SortedDictionary<ManaColor, InputAction>();
		foreach (ManaColor item in ManaColors.WUBRGCP)
		{
			_poolColor.Add(item, _shortcutsMap["Pool" + item.ToShortName()]);
		}
		_useUs = _shortcutsMap["UseUs"];
		_endTurn = _shortcutsMap["EndTurn"];
		_toggleBaseDeck = _shortcutsMap["ToggleBaseDeck"];
		_toggleDrawZone = _shortcutsMap["ToggleDrawZone"];
		_toggleDiscardZone = _shortcutsMap["ToggleDiscardZone"];
		_toggleExileZone = _shortcutsMap["ToggleExileZone"];
		_toggleMap = _shortcutsMap["ToggleMap"];
		_toogleMinimize = _shortcutsMap["ToggleMinimize"];
		_skipDialogAction = _shortcutsMap["SkipDialog"];
		_showEnemyMoveOrder = _shortcutsMap["ShowEnemyMoveOrder"];
		BattleLog = _shortcutsMap["BattleLog"];
		_skipDialogAction.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.BeginSkipDialog();
		};
		_skipDialogAction.canceled += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.EndSkipDialog();
		};
		_showEnemyMoveOrder.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.BeginShowEnemyMoveOrder();
		};
		_showEnemyMoveOrder.canceled += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.EndShowEnemyMoveOrder();
		};
		foreach (var item2 in _selectNs.WithIndices())
		{
			var (i, _) = item2;
			item2.elem.performed += (InputAction.CallbackContext ctx) =>
			{
				TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnSelect(i);
			};
		}
		foreach (KeyValuePair<ManaColor, InputAction> item3 in _poolColor)
		{
			var (c, inputAction4) = item3;
			inputAction4.performed += (InputAction.CallbackContext ctx) =>
			{
				TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnPoolMana(c);
			};
		}
		_useUs.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnUseUs();
		};
		_endTurn.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnEndTurn();
		};
		_toggleBaseDeck.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnToggleBaseDeck();
		};
		_toggleDrawZone.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnToggleDrawZone();
		};
		_toggleDiscardZone.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnToggleDiscardZone();
		};
		_toggleExileZone.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnToggleExileZone();
		};
		_toggleMap.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnToggleMap();
		};
		_toogleMinimize.performed += (InputAction.CallbackContext ctx) =>
		{
			TryGetInputHandler(ctx, disableIfKeyboardDisabled: true)?.OnToggleMinimize();
		};
		LoadGamepadButtonBindings(GamepadFaceButtonBindings.CreateDefaultSaveData());
	}

	public static string GetHandShortcutDisplayString(int index)
	{
		InputAction inputAction = Instance._selectNs.TryGetValue(index);
		if (inputAction == null)
		{
			return "Null";
		}
		return inputAction.GetBindingDisplayString();
	}

	public static string GetSkipString()
	{
		return Instance._skipDialogAction.GetBindingDisplayString();
	}

	public static InputAction FindInputAction(string actionName)
	{
		if (string.IsNullOrEmpty(actionName))
		{
			return null;
		}
		if (_instance != null && _instance.inputActions != null)
		{
			return _instance.inputActions.FindAction(actionName);
		}
		return InputSystem.actions?.FindAction(actionName);
	}

	public static IEnumerable<ActionMapping> EnumerateRebindableActions()
	{
		UiManager instance = Instance;
		foreach (var (num, inputAction) in instance._selectNs.WithIndices())
		{
			yield return new ActionMapping
			{
				Id = "Select" + (num + 1),
				InputAction = inputAction
			};
		}
		foreach (var (color, inputAction3) in instance._poolColor)
		{
			yield return new ActionMapping
			{
				Id = "Pool" + color.ToShortName(),
				InputAction = inputAction3
			};
		}
		yield return new ActionMapping
		{
			Id = "UseUs",
			InputAction = instance._useUs
		};
		yield return new ActionMapping
		{
			Id = "EndTurn",
			InputAction = instance._endTurn
		};
		yield return new ActionMapping
		{
			Id = "ToggleBaseDeck",
			InputAction = instance._toggleBaseDeck
		};
		yield return new ActionMapping
		{
			Id = "ToggleDrawZone",
			InputAction = instance._toggleDrawZone
		};
		yield return new ActionMapping
		{
			Id = "ToggleDiscardZone",
			InputAction = instance._toggleDiscardZone
		};
		yield return new ActionMapping
		{
			Id = "ToggleExileZone",
			InputAction = instance._toggleExileZone
		};
		yield return new ActionMapping
		{
			Id = "ToggleMap",
			InputAction = instance._toggleMap
		};
		yield return new ActionMapping
		{
			Id = "SkipDialog",
			InputAction = instance._skipDialogAction
		};
		yield return new ActionMapping
		{
			Id = "ShowEnemyMoveOrder",
			InputAction = instance._showEnemyMoveOrder
		};
	}

	public static void LoadKeyboardBindings(IReadOnlyDictionary<string, string> keybindings)
	{
		foreach (ActionMapping item in EnumerateRebindableActions())
		{
			InputAction inputAction = item.InputAction;
			int bindingIndex = inputAction.GetBindingIndex("Keyboard&Mouse");
			string value;
			if (bindingIndex < 0)
			{
				Debug.LogError("Cannot get keyboard binding for " + inputAction.name);
			}
			else if (keybindings.TryGetValue(item.Id, out value) && value != null)
			{
				inputAction.ApplyBindingOverride(bindingIndex, value);
			}
			else
			{
				inputAction.RemoveBindingOverride(bindingIndex);
			}
		}
	}

	public static void LoadGamepadButtonBindings(IReadOnlyDictionary<string, string> gamepadBindings)
	{
		if (IsInitialized)
		{
			UiManager instance = Instance;
			Dictionary<GamepadFaceButton, GamepadFaceButton> dictionary = GamepadFaceButtonBindings.Normalize(gamepadBindings);
			string standardGamepadPath = GetStandardGamepadPath(dictionary[GamepadFaceButton.A]);
			string standardGamepadPath2 = GetStandardGamepadPath(dictionary[GamepadFaceButton.B]);
			ApplyFaceButtonBindingOverride(instance._gamepadA, standardGamepadPath);
			ApplyFaceButtonBindingOverride(instance._gamepadB, standardGamepadPath2);
			ApplyFaceButtonBindingOverride(instance._gamepadX, GetStandardGamepadPath(dictionary[GamepadFaceButton.X]));
			ApplyFaceButtonBindingOverride(instance._gamepadY, GetStandardGamepadPath(dictionary[GamepadFaceButton.Y]));
			ApplyFaceButtonBindingOverride(instance._confirmAction, standardGamepadPath);
			ApplyFaceButtonBindingOverride(instance._cancelAction, standardGamepadPath2);
			ApplyFaceButtonBindingOverride(instance._submitAction, standardGamepadPath);
		}
	}

	private static bool IsGamepadControl(InputAction.CallbackContext context)
	{
		InputDevice inputDevice = context.control?.device;
		if (!(inputDevice is Gamepad))
		{
			string text = inputDevice?.layout;
			return text == "NPad" || text == "SwitchProControllerHID";
		}
		return true;
	}

	private static string GetStandardGamepadPath(GamepadFaceButton button)
	{
		return button switch
		{
			GamepadFaceButton.A => "<Gamepad>/buttonSouth", 
			GamepadFaceButton.B => "<Gamepad>/buttonEast", 
			GamepadFaceButton.X => "<Gamepad>/buttonWest", 
			GamepadFaceButton.Y => "<Gamepad>/buttonNorth", 
			_ => throw new ArgumentOutOfRangeException("button", button, null), 
		};
	}

	private static void ApplyFaceButtonBindingOverride(InputAction action, string path)
	{
		if (action == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < action.bindings.Count; i++)
		{
			if (IsFaceButtonBinding(action.bindings[i]))
			{
				action.ApplyBindingOverride(i, (!flag) ? path : string.Empty);
				flag = true;
			}
		}
	}

	private static void ClearFaceButtonBindingOverride(InputAction action)
	{
		if (action == null)
		{
			return;
		}
		for (int i = 0; i < action.bindings.Count; i++)
		{
			if (IsFaceButtonBinding(action.bindings[i]))
			{
				action.RemoveBindingOverride(i);
			}
		}
	}

	private static bool IsFaceButtonBinding(InputBinding binding)
	{
		return IsFaceButtonPath(binding.path);
	}

	private static bool IsFaceButtonPath(string path)
	{
		if (path != null)
		{
			if (!path.StartsWith("<Gamepad>/button") && !path.StartsWith("<NPad>/button"))
			{
				return path.StartsWith("<SwitchProControllerHID>/button");
			}
			return true;
		}
		return false;
	}

	private IInputActionHandler TryGetInputHandler(InputAction.CallbackContext context, bool disableIfKeyboardDisabled = false)
	{
		if (disableIfKeyboardDisabled && context.control is KeyControl && !GameMaster.EnableKeyboard)
		{
			return null;
		}
		if (inputBlocker.gameObject.activeSelf || SteamDeckKeyboardHandler.IsInputBlocked)
		{
			return null;
		}
		if (!_actionHandlerStack.TryPeek(out var result))
		{
			return null;
		}
		return result;
	}

	public IInputActionHandler TryGetInputHandler()
	{
		if (inputBlocker.gameObject.activeSelf || SteamDeckKeyboardHandler.IsInputBlocked)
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
		Instance.OnActionHandlerChanged?.Invoke();
	}

	public static void PopActionHandler(IInputActionHandler handler)
	{
		IInputActionHandler inputActionHandler = Instance._actionHandlerStack.Pop();
		if (inputActionHandler != handler)
		{
			Debug.LogError("[UiManager] ActionHandler top " + inputActionHandler.GetType().Name + " is not " + handler.GetType().Name);
		}
		Instance.OnActionHandlerChanged?.Invoke();
	}

	public static void ClearActionHandler()
	{
		Instance._actionHandlerStack.Clear();
		Instance.OnActionHandlerChanged?.Invoke();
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
		RectTransform parent = component.Layer switch
		{
			PanelLayer.Normal => normalLayer, 
			PanelLayer.Base => baseLayer, 
			PanelLayer.Bottom => bottomLayer, 
			PanelLayer.VisualNovel => visualNovelLayer, 
			PanelLayer.Top => topLayer, 
			PanelLayer.Topmost => topmostLayer, 
			PanelLayer.Tooltip => tooltipLayer, 
			_ => throw new ArgumentOutOfRangeException($"Invalid panel layer {component.Layer}"), 
		};
		UiPanelBase panel = (await UnityEngine.Object.InstantiateAsync(component, new InstantiateParameters
		{
			worldSpace = false,
			parent = parent
		})).First();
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
		if (_panelTable.TryGetValue(panelType, out var value))
		{
			_panelTable.Remove(panelType);
			if (panelType.TryGetGenericBaseTypeArguments(typeof(UiAdventurePanel<>), out var args))
			{
				GameMaster.UnregisterExtraAdventureHandlers(args[0], (IAdventureHandler)value);
			}
			UnityEngine.Object.Destroy(value.gameObject);
		}
	}

	public static void UnloadUnusedAssets()
	{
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

	private bool InternalHasPanel(Type panelType)
	{
		if (_panelTable.TryGetValue(panelType, out var value))
		{
			return value;
		}
		return false;
	}

	public static bool HasPanel<TPanel>() where TPanel : UiPanelBase
	{
		return Instance.InternalHasPanel(typeof(TPanel));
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
			if (EventSystem.current != null)
			{
				EventSystem.current.sendNavigationEvents = false;
			}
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
			if (EventSystem.current != null)
			{
				EventSystem.current.sendNavigationEvents = true;
			}
			Instance.OnActionHandlerChanged?.Invoke();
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

	private void RightClicked()
	{
		if (!HoveringRightClickInteractionElements)
		{
			TryGetInputHandler()?.OnRightClickCancel();
		}
	}
}
