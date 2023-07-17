using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class LifetimeWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI nameTmp;

	[SerializeField]
	private TextMeshProUGUI valueTmp;

	public void SetValue(int intValue)
	{
		valueTmp.text = intValue.ToString();
	}

	public void SetValue(string valueText)
	{
		valueTmp.text = valueText;
	}

	public void SetValue(string nameText, string valueText)
	{
		nameTmp.text = nameText;
		valueTmp.text = valueText;
	}
}
