using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CharacterLifetimeWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI nameTmp;

	[SerializeField]
	private TextMeshProUGUI valueTmp;

	public PlayerUnit Chara;

	public bool isOld;

	public int Order { get; set; } = -99;

	public void SetValue(string valueText)
	{
		valueTmp.text = valueText;
	}

	public void SetTitle([CanBeNull] PlayerUnit chara, bool isOld)
	{
		Chara = chara;
		this.isOld = isOld;
		Refresh();
	}

	public void Refresh()
	{
		if (isOld)
		{
			nameTmp.text = "Lifetime.OldData".Localize();
		}
		else if (Chara != null)
		{
			nameTmp.text = Chara.Name;
		}
	}
}
