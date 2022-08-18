using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace LBoL.Presentation.UI.Widgets;

public class SwitchWidget : CommonButtonWidget
{
	[SerializeField]
	private TextMeshProUGUI textOn;

	[SerializeField]
	private TextMeshProUGUI textOff;

	[SerializeField]
	private RectTransform switchIcon;

	[SerializeField]
	private RectTransform switchFill;

	[SerializeField]
	private float animTime = 0.2f;

	[SerializeField]
	private UnityEvent<bool> onToggleChanged;

	private bool _isOn;

	private bool _lock;

	public bool IsOn
	{
		get
		{
			return _isOn;
		}
		set
		{
			_isOn = value;
			ValueChangedAnim();
			onToggleChanged.Invoke(IsOn);
		}
	}

	public bool Lock
	{
		get
		{
			return _lock;
		}
		set
		{
			_lock = value;
		}
	}

	public void SetValueWithoutNotifier(bool value, bool instant = true)
	{
		_isOn = value;
		ValueChangedAnim(instant);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (gameObject.activeInHierarchy && !_lock)
		{
			AudioManager.Button(2);
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (!_lock)
		{
			base.OnPointerClick(eventData);
			IsOn = !IsOn;
			AudioManager.Button((!_isOn) ? 1 : 0);
		}
	}

	private void ValueChangedAnim(bool instant = false)
	{
		textOn.DOKill();
		textOff.DOKill();
		switchIcon.DOKill();
		switchFill.DOKill();
		if (instant)
		{
			textOn.alpha = (_isOn ? 1 : 0);
			textOff.alpha = ((!_isOn) ? 1 : 0);
			switchIcon.anchoredPosition = (_isOn ? new Vector2(switchIcon.parent.GetComponent<RectTransform>().rect.width, 0f) : Vector2.zero);
			switchFill.localScale = (_isOn ? Vector3.one : Vector3.zero);
		}
		else if (_isOn)
		{
			textOn.DOFade(1f, animTime).From(0f);
			textOff.DOFade(0f, animTime).From(1f);
			switchIcon.DOAnchorPos(new Vector2(switchIcon.parent.GetComponent<RectTransform>().rect.width, 0f), animTime).From(Vector2.zero);
			switchFill.DOScale(1f, animTime).From(0f);
		}
		else
		{
			textOn.DOFade(0f, animTime).From(1f);
			textOff.DOFade(1f, animTime).From(0f);
			switchIcon.DOAnchorPos(Vector2.zero, animTime).From(new Vector2(switchIcon.parent.GetComponent<RectTransform>().rect.width, 0f));
			switchFill.DOScale(0f, animTime).From(1f);
		}
	}

	public void AddListener(UnityAction<bool> action)
	{
		onToggleChanged.AddListener(action);
	}
}
