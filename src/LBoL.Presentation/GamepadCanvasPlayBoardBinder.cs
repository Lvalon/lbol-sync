using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class GamepadCanvasPlayBoardBinder : MonoBehaviour
{
	[SerializeField]
	private bool ignorePlayBoardTempLock;

	[SerializeField]
	private bool activeInComicView;

	private CanvasGroup canvasGroup;

	public bool IsIgnorePlayBoardTempLock => ignorePlayBoardTempLock;

	private void Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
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
			canvasGroup.interactable = flag;
		}
		else
		{
			canvasGroup.interactable = true;
		}
	}
}
