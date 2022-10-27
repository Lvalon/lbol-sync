using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CommonToggleWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler
{
	[SerializeField]
	private int audioIndex;

	public Toggle toggle;

	[SerializeField]
	private Transform root;

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (gameObject.activeInHierarchy)
		{
			if (toggle == null)
			{
				toggle = GetComponent<Toggle>();
			}
			if (toggle != null && toggle.interactable)
			{
				AudioManager.Button(2);
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		AudioManager.Button(audioIndex);
	}
}
