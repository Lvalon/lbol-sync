using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class ScrollBarWidget : MonoBehaviour
{
	[SerializeField]
	private Button buttonUp;

	[SerializeField]
	private Button buttonDown;

	private void Awake()
	{
		Scrollbar scrollbar = GetComponent<Scrollbar>();
		buttonUp.onClick.AddListener(() =>
		{
			scrollbar.value += 0.1f;
			if (scrollbar.value > 1f)
			{
				scrollbar.value = 1f;
			}
		});
		buttonDown.onClick.AddListener(() =>
		{
			scrollbar.value -= 0.1f;
			if (scrollbar.value < 0f)
			{
				scrollbar.value = 0f;
			}
		});
	}
}
