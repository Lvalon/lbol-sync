using LBoL.Base;
using LBoL.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MuseumExhibitWidget : MonoBehaviour
{
	[SerializeField]
	private ExhibitWidget exhibitWidget;

	[SerializeField]
	private Button button;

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

	public Button Button => button;

	public void Refresh()
	{
		if (lockMask != null)
		{
			lockMask.gameObject.SetActive(IsLock);
			exhibitWidget.MainImage.color = ((IsLock || !IsReveal) ? Color.black : Color.white);
		}
	}
}
