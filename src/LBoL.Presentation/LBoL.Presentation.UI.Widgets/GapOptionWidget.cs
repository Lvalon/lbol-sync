using DG.Tweening;
using LBoL.Core.GapOptions;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class GapOptionWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private Transform root;

	[SerializeField]
	private Image image;

	[SerializeField]
	private TextMeshProUGUI optionName;

	[SerializeField]
	private Transform optionTip;

	[SerializeField]
	private TextMeshProUGUI optionTipText;

	private GapOption _option;

	public GapOptionsPanel Parent { get; set; }

	public bool Active { get; set; } = true;

	private void Awake()
	{
		optionTip.gameObject.SetActive(value: false);
	}

	public void OnLocalizeChanged()
	{
		if (_option != null)
		{
			optionName.SetText(_option.Name);
			optionTipText.SetText(_option.Description);
		}
	}

	public void SetOption(GapOption option, Sprite sprite)
	{
		_option = option;
		optionName.text = option.Name;
		image.sprite = sprite;
		optionTipText.text = option.Description;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (Active)
		{
			Parent.OptionClicked(_option);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		root.DOScale(1.1f, 0.2f).SetLink(gameObject);
		Parent.StartHoverOption(_option);
		optionTip.gameObject.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		root.DOScale(1f, 0.2f).SetLink(gameObject);
		Parent.EndHoverOption();
		optionTip.gameObject.SetActive(value: false);
	}

	public void OnDisable()
	{
		optionTip.gameObject.SetActive(value: false);
	}

	public void OnGamepadClick()
	{
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			button = PointerEventData.InputButton.Left
		};
		OnPointerClick(eventData);
		if (!Active)
		{
			OnPointerExit(null);
		}
	}

	public void OnGamepadSelectedChanged(bool value)
	{
		if (!(Parent == null))
		{
			if (value)
			{
				OnPointerEnter(null);
			}
			else
			{
				OnPointerExit(null);
			}
		}
	}
}
