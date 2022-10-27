using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class JadeBoxToggle : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	private Toggle toggle;

	public bool IsOn => toggle.isOn;

	public Toggle Toggle => toggle;

	public void SetJadeBox(JadeBox jadeBox)
	{
		if (jadeBox == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		title.text = jadeBox.Name;
		description.text = jadeBox.Description;
	}
}
