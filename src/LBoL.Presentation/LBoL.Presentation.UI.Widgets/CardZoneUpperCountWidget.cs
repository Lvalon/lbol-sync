using DG.Tweening;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class CardZoneUpperCountWidget : MonoBehaviour
{
	[SerializeField]
	private Transform bg;

	[SerializeField]
	private Transform icon;

	[SerializeField]
	private Transform text;

	[SerializeField]
	private bool isDrawZone;

	private Sequence _sequence;

	private Tween _loopTween;

	private bool _isTransitioned;

	private bool _isActive;

	public void Awake()
	{
		gameObject.SetActive(value: false);
		_isActive = false;
		_isTransitioned = false;
	}

	public void Active(bool active)
	{
		if (active)
		{
			if (!_isTransitioned)
			{
				_isTransitioned = true;
				gameObject.SetActive(value: true);
				_isActive = true;
				Animate(isOut: false);
			}
		}
		else if (_isActive)
		{
			Animate(isOut: true);
			_sequence.OnComplete(() =>
			{
				gameObject.SetActive(value: false);
				_isActive = false;
			});
		}
	}

	private void Animate(bool isOut)
	{
		_sequence.Kill();
		_loopTween.Kill();
		_sequence = DOTween.Sequence();
		if (isOut)
		{
			_sequence.Join(bg.DOScale(Vector3.zero, 0.2f).From(Vector3.one).SetEase(Ease.OutBack));
			_sequence.Join(text.DOScale(Vector3.zero, 0.2f).From(Vector3.one).SetEase(Ease.OutBack));
			_sequence.Join(icon.DOScale(Vector3.zero, 0.2f).From(Vector3.one).SetEase(Ease.OutBack));
			_isTransitioned = false;
		}
		else
		{
			_sequence.Join(bg.DOScale(Vector3.one, 0.2f).From(Vector3.zero).SetEase(Ease.OutBack));
			_sequence.Join(text.DOScale(Vector3.one, 0.2f).From(Vector3.zero).SetEase(Ease.OutBack));
			_sequence.Join(icon.DOScale(Vector3.one, 0.2f).From(Vector3.zero).SetEase(Ease.OutBack));
			icon.localScale = Vector3.one;
			icon.localRotation = Quaternion.Euler(0f, 0f, 0f);
			if (isDrawZone)
			{
				_loopTween = icon.DOScale(new Vector3(-1f, 1f, 1f), 0.9f).From(Vector3.one).SetLoops(-1, LoopType.Yoyo);
			}
			else
			{
				_loopTween = icon.DORotate(new Vector3(0f, 0f, 360f), 1.6f, RotateMode.FastBeyond360).From(new Vector3(0f, 0f, 0f)).SetEase(Ease.Linear)
					.SetLoops(-1, LoopType.Restart);
			}
		}
		_sequence.SetUpdate(isIndependentUpdate: true).SetLink(transform.gameObject).SetTarget(transform);
		_loopTween.SetUpdate(isIndependentUpdate: true).SetLink(transform.gameObject).SetTarget(transform);
	}
}
