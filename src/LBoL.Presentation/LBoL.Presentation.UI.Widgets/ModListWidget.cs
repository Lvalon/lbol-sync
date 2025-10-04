using System.Collections.Generic;
using LBoL.Base.Extensions;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class ModListWidget : MonoBehaviour
{
	[SerializeField]
	private Transform left;

	[SerializeField]
	private Transform right;

	[SerializeField]
	private TextMeshProUGUI template;

	public void SetText(IEnumerable<ModInfo> mods)
	{
		left.DestroyChildren();
		right.DestroyChildren();
		foreach (ModInfo mod in mods)
		{
			TextMeshProUGUI textMeshProUGUI = Object.Instantiate(template, left);
			textMeshProUGUI.SetText(mod.Name);
			textMeshProUGUI.gameObject.SetActive(value: true);
			TextMeshProUGUI textMeshProUGUI2 = Object.Instantiate(template, right);
			textMeshProUGUI2.SetText(mod.Version);
			textMeshProUGUI2.gameObject.SetActive(value: true);
		}
	}
}
