using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class DropDownWidget : CommonButtonWidget
{
	[SerializeField]
	private Image cursor;

	[SerializeField]
	private TMP_Dropdown dropdown;

	private bool isOn;

	private bool IsOn
	{
		get
		{
			return isOn;
		}
		set
		{
			isOn = value;
			OnValueChanged();
		}
	}

	private void OnValueChanged()
	{
		cursor.rectTransform.DORotate(new Vector3(0f, 0f, (!IsOn) ? 180 : 0), 0f);
	}

	public void Update()
	{
		if (IsOn != dropdown.IsExpanded)
		{
			IsOn = dropdown.IsExpanded;
		}
	}
}
