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

	[SerializeField]
	public Image icon;

	[SerializeField]
	public Image bg;

	private JadeBox _jadeBox;

	public bool IsOn => toggle.isOn;

	public Toggle Toggle => toggle;

	public JadeBox JadeBox
	{
		get
		{
			return _jadeBox;
		}
		set
		{
			if (_jadeBox != value)
			{
				_jadeBox = value;
				Refresh();
			}
		}
	}

	public void Refresh()
	{
		if (_jadeBox == null)
		{
			gameObject.SetActive(value: false);
			return;
		}
		title.text = _jadeBox.Name;
		description.text = _jadeBox.Description;
	}
}
