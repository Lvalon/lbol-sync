using DG.Tweening;
using LBoL.Base.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class SwitchWidget : CommonButtonWidget
{
	[SerializeField]
	private TextMeshProUGUI textOn;

	[SerializeField]
	private TextMeshProUGUI textOff;

	[SerializeField]
	private Image leftImage;

	[SerializeField]
	private Image rightImage;

	[SerializeField]
	private float animTime = 0.2f;

	[SerializeField]
	private UnityEvent<bool> onToggleChanged;

	private bool _isOn;

	private Sequence _tween;

	private float _distance = 100f;

	private float _x;

	private float _y;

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

	public bool Lock { get; set; }

	private static Color ActiveColor => Color.white;

	private static Color InactiveColor => new Color(0.2f, 0.2f, 0.2f);

	public void SetValueWithoutNotifier(bool value, bool instant = true)
	{
		_isOn = value;
		ValueChangedAnim(instant);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (gameObject.activeInHierarchy && !Lock)
		{
			AudioManager.Button(5);
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		if (!Lock && eventData.button == PointerEventData.InputButton.Left)
		{
			IsOn = !IsOn;
			AudioManager.Button(_isOn ? 3 : 4);
		}
	}

	private void Awake()
	{
		RectTransform component = GetComponent<RectTransform>();
		float? num = (((object)component != null) ? new float?(component.sizeDelta.x / 4f) : ((float?)null));
		float? num2 = num;
		float x = _distance;
		if (num2 > x)
		{
			_distance = num.Value;
		}
		textOn.rectTransform.localPosition.Deconstruct(out x, out var y, out var _);
		_x = x;
		_y = y;
	}

	private void ValueChangedAnim(bool instant = false)
	{
		_tween?.Kill();
		_tween = null;
		if (instant)
		{
			textOn.alpha = (_isOn ? 1 : 0);
			textOff.alpha = ((!_isOn) ? 1 : 0);
			textOn.rectTransform.localPosition = new Vector3(_x, _y, 0f);
			textOff.rectTransform.localPosition = new Vector3(_x, _y, 0f);
			leftImage.color = (_isOn ? ActiveColor : InactiveColor);
			rightImage.color = (_isOn ? InactiveColor : ActiveColor);
		}
		else if (_isOn)
		{
			_tween = DOTween.Sequence().Join(textOn.DOFade(1f, animTime).From(0f)).Join(textOff.DOFade(0f, animTime).From(1f))
				.Join(textOn.rectTransform.DOLocalMoveX(_x, animTime).From(_x + _distance))
				.Join(textOff.rectTransform.DOLocalMoveX(_x - _distance, animTime).From(_x))
				.Join(leftImage.DOColor(ActiveColor, animTime).From(InactiveColor))
				.Join(rightImage.DOColor(InactiveColor, animTime).From(ActiveColor))
				.SetUpdate(isIndependentUpdate: true);
		}
		else
		{
			_tween = DOTween.Sequence().Join(textOn.DOFade(0f, animTime).From(1f)).Join(textOff.DOFade(1f, animTime).From(0f))
				.Join(textOn.rectTransform.DOLocalMoveX(_x + _distance, animTime).From(_x))
				.Join(textOff.rectTransform.DOLocalMoveX(_x, animTime).From(_x - _distance))
				.Join(leftImage.DOColor(InactiveColor, animTime).From(ActiveColor))
				.Join(rightImage.DOColor(ActiveColor, animTime).From(InactiveColor))
				.SetUpdate(isIndependentUpdate: true);
		}
	}

	public void AddListener(UnityAction<bool> action)
	{
		onToggleChanged.AddListener(action);
	}
}
