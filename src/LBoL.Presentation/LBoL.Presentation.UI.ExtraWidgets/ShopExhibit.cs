using DG.Tweening;
using LBoL.Core;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class ShopExhibit : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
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

	private Transform _goldIcon;

	private ExhibitTooltipSource _tooltipSource;

	public ShopPanel ShopPanel { get; set; }

	public int Index { get; set; }

	public Exhibit Exhibit => exhibit.Exhibit;

	private void Awake()
	{
		_goldIcon = root.Find("GoldIcon");
		_tooltipSource = exhibit.GetComponent<ExhibitTooltipSource>();
		exhibit.ExhibitClicked += () =>
		{
			if (_active && ShopPanel.CanPurchase && !ShopPanel.LockedByInteractionMinimized)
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
		};
	}

	public void SetExhibit(Exhibit exhibitContent, int exhibitPrice, bool canAfford)
	{
		exhibit.HideTooltip();
		exhibit.Exhibit = exhibitContent;
		SetPrice(exhibitPrice, canAfford);
		_active = true;
		_canBuy = !exhibitContent.Config.IsSentinel;
		root.gameObject.SetActive(value: true);
		SetExhibitContentVisible(visible: true);
		bg.gameObject.SetActive(value: false);
		price.gameObject.SetActive(_canBuy);
		if (_goldIcon != null)
		{
			_goldIcon.gameObject.SetActive(value: true);
		}
		if (_tooltipSource != null)
		{
			_tooltipSource.enabled = true;
		}
		exhibit.ShowCounter = false;
		ExhibitTooltipSource component = exhibit.GetComponent<ExhibitTooltipSource>();
		if (component != null)
		{
			component.Refresh();
		}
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
		exhibit.HideTooltip();
		if (_tooltipSource != null)
		{
			_tooltipSource.enabled = false;
		}
		root.DOKill();
		root.localScale = Vector3.one;
		root.gameObject.SetActive(value: true);
		SetExhibitContentVisible(visible: false);
		price.gameObject.SetActive(value: false);
		if (_goldIcon != null)
		{
			_goldIcon.gameObject.SetActive(value: false);
		}
		bg.gameObject.SetActive(value: true);
		bg.DOFade(1f, 0.4f).From(0f);
		bg.transform.DOScale(1f, 0.4f).From(1.2f);
	}

	private void SetExhibitContentVisible(bool visible)
	{
		Transform parent = exhibit.MainImage.transform.parent;
		if (parent != null)
		{
			parent.gameObject.SetActive(visible);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (_active)
		{
			root.DOScale(1.2f, 0.1f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (_active)
		{
			root.DOScale(1f, 0.3f);
		}
	}
}
