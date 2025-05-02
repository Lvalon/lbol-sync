using DG.Tweening;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class SideTipWidget : MonoBehaviour
{
	private TextMeshProUGUI _text;

	private Sequence _sequence;

	private const float MaxFade = 0.8f;

	private const float MinFade = 0.1f;

	private const float MaxPauseTime = 1f;

	private const float FadeToMinTime = 1f;

	private const float FadeToMaxTime = 1f;

	private void Awake()
	{
		_text = GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		if ((bool)_text)
		{
			_text.alpha = 0.8f;
			_sequence = DOTween.Sequence().AppendInterval(1f).Append(_text.DOFade(0.1f, 1f).SetEase(Ease.OutSine))
				.Append(_text.DOFade(0.8f, 1f).SetEase(Ease.InSine))
				.SetUpdate(isIndependentUpdate: true)
				.SetLoops(-1, LoopType.Restart);
		}
	}

	private void OnDisable()
	{
		_sequence?.Kill();
	}
}
