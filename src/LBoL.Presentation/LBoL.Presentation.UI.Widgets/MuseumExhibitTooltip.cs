using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Helpers;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class MuseumExhibitTooltip : MonoBehaviour
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private RectTransform mainTemplate;

	[SerializeField]
	private RectTransform flavorTemplate;

	[SerializeField]
	private RectTransform dwTemplate;

	private void Awake()
	{
		if (mainTemplate != null)
		{
			mainTemplate.gameObject.SetActive(value: false);
		}
		if (dwTemplate != null)
		{
			dwTemplate.gameObject.SetActive(value: false);
		}
		if (flavorTemplate != null)
		{
			flavorTemplate.gameObject.SetActive(value: false);
		}
	}

	private void SetContent(string mainText, IEnumerable<IDisplayWord> displayWords, [CanBeNull] string flvText = null)
	{
		root.DestroyChildren();
		RectTransform rectTransform = Object.Instantiate(mainTemplate, root);
		TextMeshProUGUI componentInChildren = rectTransform.GetComponentInChildren<TextMeshProUGUI>();
		rectTransform.gameObject.SetActive(value: true);
		componentInChildren.text = mainText;
		rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, UiUtils.GetPreferredSize(componentInChildren, rectTransform.sizeDelta.x, float.MaxValue).y);
		if (flvText != null)
		{
			RectTransform rectTransform2 = Object.Instantiate(flavorTemplate, root);
			rectTransform2.gameObject.SetActive(value: true);
			TextMeshProUGUI componentInChildren2 = rectTransform2.GetComponentInChildren<TextMeshProUGUI>();
			componentInChildren2.text = flvText;
			rectTransform2.sizeDelta = new Vector2(rectTransform2.sizeDelta.x, UiUtils.GetPreferredSize(componentInChildren2, rectTransform2.sizeDelta.x, float.MaxValue).y);
		}
		foreach (IDisplayWord displayWord in displayWords)
		{
			RectTransform rectTransform3 = Object.Instantiate(dwTemplate, root);
			rectTransform3.gameObject.SetActive(value: true);
			TextMeshProUGUI textMeshProUGUI = rectTransform3.GetComponentsInChildren<TextMeshProUGUI>()[0];
			TextMeshProUGUI textMeshProUGUI2 = rectTransform3.GetComponentsInChildren<TextMeshProUGUI>()[1];
			textMeshProUGUI.text = displayWord.Name;
			textMeshProUGUI2.text = displayWord.Description;
			rectTransform3.sizeDelta = new Vector2(rectTransform3.sizeDelta.x, UiUtils.GetPreferredSize(textMeshProUGUI, rectTransform3.sizeDelta.x, float.MaxValue).y + UiUtils.GetPreferredSize(textMeshProUGUI2, rectTransform3.sizeDelta.x, float.MaxValue).y);
		}
	}

	public void SetExhibit(Exhibit exhibit)
	{
		SetContent(exhibit.Description, exhibit.EnumerateDisplayWords(GameMaster.ShowVerboseKeywords), exhibit.FlavorText);
	}
}
