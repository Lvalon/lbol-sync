using LBoL.Base;
using LBoL.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MuseumExhibitWidget : MonoBehaviour
{
	public ExhibitWidget exhibitWidget;

	[SerializeField]
	private Image background;

	[SerializeField]
	private Image lockMask;

	[SerializeField]
	private AssociationList<Rarity, Sprite> spriteList;

	public bool IsReveal { get; set; } = true;

	public bool IsLock { get; set; }

	public Exhibit Exhibit
	{
		get
		{
			return exhibitWidget.Exhibit;
		}
		set
		{
			background.sprite = spriteList[value.Config.Rarity];
			exhibitWidget.Exhibit = value;
			Refresh();
		}
	}

	public void Refresh()
	{
		if (lockMask != null)
		{
			lockMask.gameObject.SetActive(IsLock);
			if (IsLock || !IsReveal)
			{
				exhibitWidget.MainImage.color = Color.black;
				exhibitWidget.GetComponent<TooltipSource>().enabled = false;
			}
			else
			{
				exhibitWidget.MainImage.color = Color.white;
				exhibitWidget.GetComponent<TooltipSource>().enabled = true;
			}
		}
	}

	public void OpenTooltip()
	{
		exhibitWidget.GetComponent<TooltipSource>().enabled = true;
	}

	private void Awake()
	{
		exhibitWidget.ShowCounter = false;
	}
}
