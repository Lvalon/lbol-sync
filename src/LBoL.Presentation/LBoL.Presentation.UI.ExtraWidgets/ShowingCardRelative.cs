using System;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.UI.ExtraWidgets;

[RequireComponent(typeof(CardWidget))]
public class ShowingCardRelative : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	private UnityAction _clickEvent;

	public bool tiltWhenHover = true;

	private const float MaxTiltAngle = 8f;

	private const float CardRadius = 455f;

	private float _pointerX;

	private float _pointerY;

	private float _screenScale = 1f;

	private RectTransform RectTransform => (RectTransform)transform;

	private float NormalScale { get; set; }

	private float HoverScale { get; set; }

	private bool Hovering { get; set; }

	private void Awake()
	{
		SetScale(1f, 1.2f);
	}

	private void Update()
	{
		if (gameObject.activeSelf && tiltWhenHover && Hovering && Mouse.current != null)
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
			Quaternion quaternion = Quaternion.AngleAxis(Mathf.Clamp01(vector3.magnitude / (455f * HoverScale)) * 8f, new Vector3(vector3.y, 0f - vector3.x));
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
		if (tiltWhenHover)
		{
			RectTransform.DOLocalRotateQuaternion(Quaternion.identity, 0.12f).SetUpdate(isIndependentUpdate: true).SetEase(Ease.OutCubic);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		EndHover();
		_clickEvent();
	}

	public void SetScale(float normal, float hover)
	{
		NormalScale = normal;
		HoverScale = hover;
		transform.localScale = new Vector3(normal, normal, 1f);
	}

	public void AddListener(UnityAction call)
	{
		_clickEvent = call;
	}

	public void OnGamepadSelectedChanged(bool value)
	{
	}

	public void OnGamepadClickCardDetail()
	{
		OnPointerClick(null);
	}
}
