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
		slider.value += step;
	}
}
