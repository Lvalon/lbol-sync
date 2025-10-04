using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class DropdownWidget : CommonButtonWidget
{
	[SerializeField]
	private Image cursor;

	public TMP_Dropdown dropdown;

	private bool _isExpanded;

	public static DropdownWidget CurrentActiveDropdown { get; private set; }

	private bool IsExpanded
	{
		get
		{
			return _isExpanded;
		}
		set
		{
			if (value)
			{
				CurrentActiveDropdown = this;
			}
			else if (CurrentActiveDropdown == this)
			{
				CurrentActiveDropdown = null;
			}
			_isExpanded = value;
			OnOpenOrClose(value);
		}
	}

	private void OnOpenOrClose(bool isOpen)
	{
		cursor.rectTransform.localRotation = Quaternion.Euler(0f, 0f, (!IsExpanded) ? 180 : 0);
		switch (buttonWeight)
		{
		case ButtonWeight.Normal:
			AudioManager.Button((!isOpen) ? 1 : 0);
			break;
		case ButtonWeight.Light:
			AudioManager.Button(isOpen ? 3 : 4);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	public void Update()
	{
		if (IsExpanded != dropdown.IsExpanded)
		{
			IsExpanded = dropdown.IsExpanded;
		}
	}
}
