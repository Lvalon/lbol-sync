using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CharacterButtonWidget : CommonButtonWidget
{
	[SerializeField]
	private Transform outer;

	[SerializeField]
	private Material grayMaterial;

	private bool _interactable = true;

	public bool Interactable
	{
		get
		{
			return _interactable;
		}
		set
		{
			_interactable = value;
			GetComponent<Button>().interactable = value;
			GetComponent<Image>().material = (value ? null : grayMaterial);
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (_interactable)
		{
			outer.gameObject.SetActive(value: true);
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (_interactable)
		{
			outer.gameObject.SetActive(value: false);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		outer.gameObject.SetActive(value: false);
	}
}
