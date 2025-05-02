using DG.Tweening;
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
	private RectMask2D mask2D;

	[SerializeField]
	private float animTime = 0.2f;

	[SerializeField]
	private UnityEvent<bool> onToggleChanged;

	private bool _isOn;

	private float _distance = 100f;

	private const float FillRatio = 0.2f;

	private float _sizeX;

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

	public bool IsLocked { get; set; }

	private static Color ActiveColor => Color.white;

	private static Color InactiveColor => new Color(0.2f, 0.2f, 0.2f);

	public void SetValueWithoutNotifier(bool value, bool instant = true)
	{
		_isOn = value;
		ValueChangedAnim(instant);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		if (gameObject.activeInHierarchy && !IsLocked)
		{
			AudioManager.Button(5);
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		if (!IsLocked && eventData.button == PointerEventData.InputButton.Left)
		{
			IsOn = !IsOn;
			AudioManager.Button(_isOn ? 3 : 4);
		}
	}

	private void Awake()
	{
		_sizeX = GetComponent<RectTransform>().sizeDelta.x;
		_distance = Mathf.Max(_sizeX / 4f, _distance);
	}

	private void ValueChangedAnim(bool instant = false)
	{
		this.DOKill();
		if (_sizeX == 0f)
		{
			_sizeX = GetComponent<RectTransform>().sizeDelta.x;
			_distance = Mathf.Max(_sizeX / 4f, _distance);
		}
		if (instant)
		{
			textOn.alpha = (_isOn ? 1 : 0);
			textOff.alpha = ((!_isOn) ? 1 : 0);
			textOn.rectTransform.localPosition = Vector3.zero;
			textOff.rectTransform.localPosition = Vector3.zero;
			mask2D.padding = (_isOn ? new Vector4(0f, 0f, 0f, 0f) : new Vector4(0f, 0f, _sizeX, 0f));
		}
		else if (_isOn)
		{
			DOTween.To(() => textOn.alpha, SetTween, 1f, animTime).SetUpdate(isIndependentUpdate: true).SetTarget(this);
		}
		else
		{
			DOTween.To(() => textOn.alpha, SetTween, 0f, animTime).SetUpdate(isIndependentUpdate: true).SetTarget(this);
		}
	}

	private void SetTween(float x)
	{
		textOn.alpha = x;
		textOff.alpha = 1f - x;
		textOn.rectTransform.localPosition = new Vector3((1f - x) * _distance, 0f, 0f);
		textOff.rectTransform.localPosition = new Vector3((0f - x) * _distance, 0f, 0f);
		mask2D.padding = new Vector4(0f, 0f, _sizeX * (1f - x), 0f);
	}

	public void AddListener(UnityAction<bool> action)
	{
		onToggleChanged.AddListener(action);
	}
}
