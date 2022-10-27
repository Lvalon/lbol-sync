using System.Linq;
using LBoL.Core;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class JadeBoxWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI description;

	[SerializeField]
	private GameObject hint;

	public void SetJadeBox(JadeBox jadeBox)
	{
		if (jadeBox == null)
		{
			title.text = "System.NoJadeBox.Title".Localize();
			description.text = "System.NoJadeBox.Description".Localize();
			hint.gameObject.SetActive(value: false);
			return;
		}
		title.text = jadeBox.Name;
		description.text = jadeBox.Description;
		if (jadeBox.EnumerateRelativeCards().Any())
		{
			hint.AddComponent<MultipleCardTooltip>().Cards = jadeBox.EnumerateRelativeCards();
			hint.SetActive(value: true);
		}
		else
		{
			hint.SetActive(value: false);
		}
	}
}
