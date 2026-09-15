using System;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(CardWidget))]
[DisallowMultipleComponent]
public sealed class ShowingCard : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	public bool leftToDetail;

	public bool canDetail = true;

	public bool tiltWhenHover = true;

	private const float MaxTiltAngle = 5f;

	private const float CardRadius = 455f;

	private const float LeaveRadius = 600f;

	private float _pointerX;

	private float _pointerY;

	private float _screenScale = 1f;

	private RectTransform RectTransform => (RectTransform)transform;

	private float NormalScale { get; set; }

	private float HoverScale { get; set; }

	private CardWidget CardWidget { get; set; }

	private bool Hovering { get; set; }

	private void Awake()
	{
		CardWidget = GetComponent<CardWidget>();
		if (!canDetail && TryGetComponent<GamepadCardController>(out var component))
		{
			component.SetGamepadButtonEnabled(GamepadButtonKey.X, enabled: false);
		}
	}

	private void Update()
	{
		if (gameObject.activeSelf && tiltWhenHover && Hovering && Mouse.current != null && Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.Gamepad)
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
			if (vector3.magnitude > 600f)
			{
				EndHover();
				return;
			}
			Quaternion quaternion = Quaternion.AngleAxis(Mathf.Clamp01(vector3.magnitude / (455f * HoverScale)) * 5f, new Vector3(vector3.y, 0f - vector3.x));
			RectTransform.localRotation = quaternion * Quaternion.identity;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		StartHover();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		EndHover();
	}

	private void StartHover()
	{
		Hovering = true;
		UiManager.HoveringRightClickInteractionElements = true;
		if (Math.Abs(NormalScale - HoverScale) > 0.01f)
		{
			transform.DOScale(HoverScale, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
		}
		CardWidget.ShowTooltip();
		AudioManager.Card();
	}

	private void EndHover()
	{
		Hovering = false;
		UiManager.HoveringRightClickInteractionElements = false;
		if (Math.Abs(NormalScale - HoverScale) > 0.01f)
		{
			transform.DOScale(NormalScale, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
		}
		CardWidget.HideTooltip();
		if (tiltWhenHover)
		{
			RectTransform.DOLocalRotateQuaternion(Quaternion.identity, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (canDetail)
		{
			string topPanel = Singleton<GamepadNavigationManager>.Instance.GetTopPanel();
			if (eventData.button == PointerEventData.InputButton.Right || leftToDetail)
			{
				AudioManager.Card(3);
				GameObject currentSelectedGameObject = EventSystem.current.currentSelectedGameObject;
				UiManager.GetPanel<CardDetailPanel>().Show(new CardDetailPayload(GetComponent<RectTransform>(), CardWidget.Card));
				GamepadNavigationManager.SetOverrideOrigin(currentSelectedGameObject, topPanel);
			}
		}
	}

	public void SetScale(float normal)
	{
		SetScale(normal, normal * 1.15f);
	}

	public void SetScale(float normal, float hover)
	{
		NormalScale = normal;
		HoverScale = hover;
		transform.localScale = new Vector3(normal, normal, 1f);
		tiltWhenHover = hover > normal * 1.1f;
	}

	public void OnGamepadSelectedChanged(bool value)
	{
		if ((bool)CardWidget)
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

	public void OnGamepadClickCardDetail()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.button = PointerEventData.InputButton.Right;
		OnPointerClick(pointerEventData);
	}
}
