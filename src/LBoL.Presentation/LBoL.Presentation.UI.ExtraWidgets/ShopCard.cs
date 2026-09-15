using System;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class ShopCard : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Transform content;

	[SerializeField]
	private Image soldOut;

	[SerializeField]
	private Image discount;

	[SerializeField]
	private CardWidget cardWidget;

	[SerializeField]
	private TextMeshProUGUI price;

	private const float NormalScale = 1f;

	private const float HoverScale = 1.2f;

	public bool tiltWhenHover = true;

	private const float MaxTiltAngle = 5f;

	private const float CardRadius = 455f;

	private float _pointerX;

	private float _pointerY;

	private float _screenScale = 1f;

	public ShopPanel ShopPanel { get; set; }

	public int Index { get; set; }

	public Card Card => cardWidget.Card;

	public bool IsActive => Active;

	public GameObject GamepadTarget
	{
		get
		{
			if (!Active)
			{
				return null;
			}
			return gameObject;
		}
	}

	private bool Active { get; set; }

	private bool CanAfford { get; set; }

	private bool Hovering { get; set; }

	private RectTransform RectTransform => (RectTransform)transform;

	public RectTransform CardRectTransform => (RectTransform)cardWidget.transform;

	public void SetCard(Card cardContent, int cardPrice, bool canAfford, bool isDiscounted = false)
	{
		cardWidget.HideTooltip();
		cardWidget.Card = cardContent;
		SetPrice(cardPrice, canAfford, isDiscounted);
		Active = true;
		discount.gameObject.SetActive(isDiscounted);
		content.gameObject.SetActive(value: true);
		content.localScale = new Vector3(1f, 1f, 1f);
		soldOut.gameObject.SetActive(value: false);
		if (Hovering)
		{
			cardWidget.ShowTooltip();
		}
	}

	public void SetPrice(int cardPrice, bool canAfford, bool isDiscounted = false)
	{
		price.text = cardPrice.ToString();
		CanAfford = canAfford;
		if (canAfford & isDiscounted)
		{
			price.color = ShopPanel.Discount;
		}
		else
		{
			price.color = (CanAfford ? ShopPanel.EnoughColor : ShopPanel.NotEnoughColor);
		}
	}

	public void ViewBought()
	{
		Active = false;
		content.gameObject.SetActive(value: false);
		soldOut.gameObject.SetActive(value: true);
	}

	private void Update()
	{
		if (tiltWhenHover && Hovering && Mouse.current != null && Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.Gamepad)
		{
			var (num3, num4) = Mouse.current.position.ReadValue();
			int width = Screen.width;
			if (Math.Abs(width - 3840) > 1)
			{
				_screenScale = 3840f / (float)width;
			}
			else
			{
				_screenScale = 1f;
			}
			_pointerX = num3 * _screenScale;
			_pointerY = num4 * _screenScale;
			Vector3 vector2 = CameraController.UiCamera.WorldToScreenPoint(RectTransform.position) * _screenScale;
			Vector2 vector3 = new Vector2(_pointerX - vector2.x, _pointerY - vector2.y);
			Quaternion quaternion = Quaternion.AngleAxis(Mathf.Clamp01(vector3.magnitude / 546f) * 5f, new Vector3(vector3.y, 0f - vector3.x));
			CardRectTransform.localRotation = quaternion * Quaternion.identity;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Active)
		{
			Hovering = true;
			transform.DOScale(1.2f, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
			cardWidget.ShowTooltip();
			AudioManager.Card();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Hovering = false;
		transform.DOScale(1f, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
		cardWidget.HideTooltip();
		if (tiltWhenHover)
		{
			CardRectTransform.DOLocalRotateQuaternion(Quaternion.identity, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!Active || !ShopPanel.CanPurchase || ShopPanel.LockedByInteractionMinimized)
		{
			return;
		}
		switch (eventData.button)
		{
		case PointerEventData.InputButton.Right:
			AudioManager.Card(3);
			UiManager.GetPanel<CardDetailPanel>().Show(new CardDetailPayload(cardWidget.GetComponent<RectTransform>(), cardWidget.Card));
			break;
		case PointerEventData.InputButton.Left:
			if (CanAfford)
			{
				ShopPanel.BuyCard(Index);
				AudioManager.PlayUi("Bought");
			}
			else
			{
				ShopPanel.QuoteCantAfford();
				AudioManager.PlayUi("NoMoney");
			}
			break;
		}
	}

	public CardWidget CloneCardWidget(Transform parent = null)
	{
		CardWidget cardWidget = UnityEngine.Object.Instantiate(this.cardWidget, transform);
		cardWidget.Card = Card;
		if (parent != null)
		{
			cardWidget.transform.SetParent(parent);
		}
		return cardWidget;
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

	public void OnGamepadSubClick()
	{
		PointerEventData eventData = new PointerEventData(EventSystem.current)
		{
			button = PointerEventData.InputButton.Right
		};
		OnPointerClick(eventData);
	}

	public void OnGamepadSelectedChanged(bool value)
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
