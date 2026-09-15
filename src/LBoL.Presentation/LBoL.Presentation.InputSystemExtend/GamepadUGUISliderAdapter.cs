using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadUGUISliderAdapter : MonoBehaviour
{
	private Slider slider;

	private void Awake()
	{
		slider = GetComponent<Slider>();
	}

	public void SetValueByStep(float step)
	{
		if (slider != null && slider.wholeNumbers && Mathf.Abs(step) < 1f)
		{
			step = ((step >= 0f) ? 1f : (-1f));
		}
		slider.value += step;
	}
}
