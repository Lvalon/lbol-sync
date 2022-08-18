using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class TriToggleWidget : CommonButtonWidget
{
	[SerializeField]
	private Image offImage;

	private void Update()
	{
		offImage.enabled = !GetComponent<Toggle>().isOn;
	}
}
