using TMPro;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

[RequireComponent(typeof(TextMeshProUGUI))]
[ExecuteAlways]
public class GamepadKeySprite : MonoBehaviour
{
	[SerializeField]
	private GamepadButtonKey key;

	private TextMeshProUGUI text;

	private void Awake()
	{
		text = GetComponent<TextMeshProUGUI>();
	}

	private void Update()
	{
		if (!(text.text == $"<sprite=\"XboxInput\" name=\"{key}\">") && text != null)
		{
			text.alignment = TextAlignmentOptions.Center;
			text.text = $"<sprite=\"XboxInput\" name=\"{key}\">";
		}
	}
}
