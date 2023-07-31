using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CommonButtonWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	protected int audioIndex;

	[SerializeField]
	public Button button;

	[SerializeField]
	[Range(1f, 1.2f)]
	protected float hoverScale = 1f;

	[SerializeField]
	protected Transform root;

	private void Awake()
	{
		if (button != null && audioIndex >= 0)
		{
			button.onClick.AddListener(() =>
			{
				AudioManager.Button(audioIndex);
			});
		}
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		if (gameObject.activeInHierarchy)
		{
			if (button == null)
			{
				button = GetComponent<Button>();
			}
			if (button != null && button.interactable)
			{
				AudioManager.Button(2);
			}
		}
		if (hoverScale > 1f)
		{
			root.DOKill();
			root.DOScale(hoverScale, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
		if (hoverScale > 1f)
		{
			root.DOKill();
			root.DOScale(1f, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
	}
}
