using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.Panels;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class OptionWidget : MonoBehaviour
{
	[SerializeField]
	private Button mainButton;

	[SerializeField]
	private Button tooltipButton;

	public readonly List<Card> sourceCard = new List<Card>();

	public readonly List<Exhibit> sourceExhibit = new List<Exhibit>();

	public bool IsThisSourceActive { get; set; }

	private void Awake()
	{
		tooltipButton.onClick.AddListener(UI_TooltipButtonClick);
		tooltipButton.gameObject.SetActive(value: false);
	}

	private void UI_TooltipButtonClick()
	{
		if (IsThisSourceActive)
		{
			UiManager.GetPanel<VnPanel>().ClearOptionSource();
		}
		else
		{
			UiManager.GetPanel<VnPanel>().ShowOptionSource(this);
		}
	}

	public void ClearSource()
	{
		sourceCard.Clear();
		sourceExhibit.Clear();
		tooltipButton.gameObject.SetActive(value: false);
	}

	public void AddListener(UnityAction call)
	{
		mainButton.onClick.AddListener(call);
	}

	public void SetSource(List<Card> c)
	{
		sourceCard.Clear();
		c.ForEach((Card i) =>
		{
			sourceCard.Add(i);
		});
		if (c.Count > 0)
		{
			tooltipButton.gameObject.SetActive(value: true);
		}
	}

	public void SetSource(List<Exhibit> e)
	{
		sourceExhibit.Clear();
		e.ForEach((Exhibit i) =>
		{
			sourceExhibit.Add(i);
		});
		if (e.Count > 0)
		{
			tooltipButton.gameObject.SetActive(value: true);
		}
	}

	public void Update()
	{
		tooltipButton.gameObject.SetActive(sourceCard.Count + sourceExhibit.Count != 0);
	}
}
