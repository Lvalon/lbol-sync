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

	private PlayerUnit _chara;

	private bool _isOld;

	public int Order { get; set; } = -99;

	public void SetValue(string valueText)
	{
		valueTmp.text = valueText;
	}

	public void SetTitle([CanBeNull] PlayerUnit chara, bool isOld)
	{
		_chara = chara;
		_isOld = isOld;
		Refresh();
	}

	public void Refresh()
	{
		if (_isOld)
		{
			nameTmp.text = "Lifetime.OldData".Localize();
		}
		else if (_chara != null)
		{
			nameTmp.text = _chara.Name;
		}
	}
}
