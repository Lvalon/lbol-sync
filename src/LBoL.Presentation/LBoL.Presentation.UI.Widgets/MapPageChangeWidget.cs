using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class MapPageChangeWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private Image signal;

	[SerializeField]
	private Image border;

	[SerializeField]
	public Button button;

	[SerializeField]
	private bool isActive;

	[SerializeField]
	private bool isEnter;

	private void Awake()
	{
		signal.transform.localScale = Vector3.zero;
	}

	public void Animate(bool active)
	{
		OnPointerExit(null);
		if (active && !isActive)
		{
			signal.transform.DOScale(1f, 0.2f).From(0f);
		}
		if (!active && isActive)
		{
			signal.transform.DOScale(0f, 0.2f).From(1f);
		}
		isActive = active;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!isActive)
		{
			isEnter = true;
			signal.transform.DOScale(0.6f, 0.1f).From(0f);
			signal.DOFade(0.5f, 0f);
			border.transform.DOScale(1.2f, 0.1f).From(1f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (isEnter && !isActive)
		{
			isEnter = false;
			signal.transform.DOScale(0f, 0.1f).From(0.6f);
			signal.DOFade(1f, 0f);
			border.transform.DOScale(1f, 0.1f).From(1.2f);
		}
	}
}
