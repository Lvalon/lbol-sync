using LBoL.Core;
using LBoL.Core.SaveData;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

[RequireComponent(typeof(TextMeshProUGUI))]
[ExecuteAlways]
public class GamepadKeySprite : MonoBehaviour
{
	[SerializeField]
	private GamepadButtonKey key;

	[SerializeField]
	private bool applyButtonMapping = true;

	private TextMeshProUGUI text;

	private void Awake()
	{
		Refresh();
	}

	private void OnEnable()
	{
		Refresh();
		if (Application.isPlaying)
		{
			GameMaster.SettingsChanged += OnSettingsChanged;
		}
	}

	private void OnDisable()
	{
		if (Application.isPlaying)
		{
			GameMaster.SettingsChanged -= OnSettingsChanged;
		}
	}

	private void OnValidate()
	{
		Refresh();
	}

	private void OnSettingsChanged(GameSettingsSaveData _)
	{
		Refresh();
	}

	private void Refresh()
	{
		text = ((text != null) ? text : GetComponent<TextMeshProUGUI>());
		if (!(text == null))
		{
			text.alignment = TextAlignmentOptions.Center;
			GamepadInputFormatter.SetFormattedText(text, GamepadInputFormatter.FormatSpriteTag(key, GamepadInputStyle.Xbox, GamepadFaceButtonBindings.CreateDefault(), applyButtonMapping), applyButtonMapping);
		}
	}
}
