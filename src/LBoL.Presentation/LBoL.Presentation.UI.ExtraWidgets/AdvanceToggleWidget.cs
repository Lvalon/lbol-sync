using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class AdvanceToggleWidget : MonoBehaviour
{
	[SerializeField]
	private Toggle toggle;

	[SerializeField]
	private Image lockImage;

	private bool _isLock;

	public bool IsLock
	{
		get
		{
			return _isLock;
		}
		set
		{
			_isLock = value;
			lockImage.gameObject.SetActive(value);
			toggle.interactable = !value;
		}
	}

	public Toggle Toggle => toggle;
}
