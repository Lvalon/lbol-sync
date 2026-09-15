using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class GamepadCanvasPlayBoardBinder : MonoBehaviour
{
	[SerializeField]
	private bool ignorePlayBoardTempLock;

	[SerializeField]
	private bool activeInComicView;

	private CanvasGroup canvasGroup;

	private bool _wasInteractable;

	public bool IsIgnorePlayBoardTempLock => ignorePlayBoardTempLock;

	private void Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		_wasInteractable = canvasGroup.interactable;
	}

	private void Update()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			string topPanel = Singleton<GamepadNavigationManager>.Instance.GetTopPanel();
			bool flag = topPanel == "PLAY_BOARD_GROUP";
			if (ignorePlayBoardTempLock)
			{
				flag = flag || topPanel == "PLAY_BOARD_TEMP_LOCK";
			}
			if (activeInComicView)
			{
				flag = flag || topPanel == "Comic";
			}
			if (!flag && _wasInteractable)
			{
				GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
				if (gameObject != null && gameObject.transform.IsChildOf(transform))
				{
					EventSystem.current.SetSelectedGameObject(null);
					GamepadNavigationManager.RefreshSelection();
				}
			}
			canvasGroup.interactable = flag;
			_wasInteractable = flag;
		}
		else
		{
			canvasGroup.interactable = true;
			_wasInteractable = true;
		}
	}
}
