using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CommonToggleWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public Toggle toggle;

	[SerializeField]
	private Image backImage;

	[SerializeField]
	private Sprite lockSprite;

	[SerializeField]
	private Sprite originalSprite;

	[SerializeField]
	private bool lockInteractable = true;

	[SerializeField]
	private bool hideBackImage;

	private void Awake()
	{
		Initialize();
	}

	private void Initialize()
	{
		if (originalSprite == null && backImage != null)
		{
			originalSprite = backImage.sprite;
		}
		if (toggle == null)
		{
			toggle = GetComponent<Toggle>();
		}
		if (hideBackImage && toggle != null && backImage != null)
		{
			backImage.gameObject.SetActive(!toggle.isOn);
			toggle.onValueChanged.AddListener((bool on) =>
			{
				backImage.gameObject.SetActive(!on);
			});
		}
	}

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

	public void OnPointerExit(PointerEventData eventData)
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (lockInteractable && eventData.button == PointerEventData.InputButton.Left)
		{
			AudioManager.Button((!toggle.isOn) ? 1 : 0);
		}
	}

	public void SetLock(bool interactable)
	{
		lockInteractable = interactable;
		backImage.sprite = (interactable ? originalSprite : lockSprite);
	}
}
