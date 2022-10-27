using DG.Tweening;
using LBoL.Core;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class ShopExhibit : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private Transform root;

	[SerializeField]
	private Image bg;

	[SerializeField]
	private ExhibitWidget exhibit;

	[SerializeField]
	private TextMeshProUGUI price;

	private bool _active;

	private bool _canAfford;

	private bool _canBuy;

	public ShopPanel ShopPanel { get; set; }

	public int Index { get; set; }

	public Exhibit Exhibit => exhibit.Exhibit;

	public void SetExhibit(Exhibit exhibitContent, int exhibitPrice, bool canAfford)
	{
		exhibit.Exhibit = exhibitContent;
		SetPrice(exhibitPrice, canAfford);
		_active = true;
		_canBuy = !exhibitContent.Config.IsSentinel;
		root.gameObject.SetActive(value: true);
		bg.gameObject.SetActive(value: false);
		price.gameObject.SetActive(_canBuy);
		exhibit.ShowCounter = false;
	}

	public void SetPrice(int exhibitPrice, bool canAfford)
	{
		price.text = exhibitPrice.ToString();
		_canAfford = canAfford;
		price.color = (_canAfford ? ShopPanel.EnoughColor : ShopPanel.NotEnoughColor);
	}

	public void Close()
	{
		_active = false;
		root.gameObject.SetActive(value: false);
		bg.gameObject.SetActive(value: true);
		bg.DOFade(1f, 0.4f).From(0f);
		bg.transform.DOScale(1f, 0.4f).From(1.2f);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (_active)
		{
			root.DOScale(1.25f, 0.1f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (_active)
		{
			root.DOScale(1f, 0.3f);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (_active && !ShopPanel.LockedByInteractionMinimized && eventData.button == PointerEventData.InputButton.Left)
		{
			if (_canAfford && _canBuy)
			{
				ShopPanel.BuyExhibit(Index);
				AudioManager.PlayUi("Bought");
			}
			else
			{
				ShopPanel.QuoteCantAfford();
				AudioManager.PlayUi("NoMoney");
			}
		}
	}
}
