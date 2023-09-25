using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CharacterLifetimeWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI nameTmp;

	[SerializeField]
	private TextMeshProUGUI valueTmp;

	public int Order { get; set; } = -99;

	public void SetValue(string valueText)
	{
		valueTmp.text = valueText;
	}

	public void SetName(string nameText)
	{
		nameTmp.text = nameText;
	}
}
