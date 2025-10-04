using Cysharp.Threading.Tasks;
using LBoL.Core;
using LBoL.Core.Helpers;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class LicensesPanel : UiPanel, IInputActionHandler
{
	private const string Header = "\n\n * * * Software used by this game * * *\n";

	[SerializeField]
	private TextMeshProUGUI contentText;

	[SerializeField]
	private Button returnArea;

	[SerializeField]
	private Button returnButton;

	private CanvasGroup _canvasGroup;

	private void Awake()
	{
		returnArea.onClick.AddListener(Hide);
		returnButton.onClick.AddListener(Hide);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override async UniTask InitializeAsync()
	{
		TextMeshProUGUI textMeshProUGUI = contentText;
		textMeshProUGUI.text = await StreamingAssetsHelper.ReadAllTextAsync("Licenses");
	}

	protected override void OnShowing()
	{
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		Hide();
	}
}
