using DG.Tweening;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class SideTipWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI _text;

	[SerializeField]
	private TextMeshProUGUI _gamepadText;

	private Sequence _sequence;

	private Sequence _gamepadSequence;

	private const float MaxFade = 0.8f;

	private const float MinFade = 0.1f;

	private const float MaxPauseTime = 1f;

	private const float FadeToMinTime = 1f;

	private const float FadeToMaxTime = 1f;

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
		if ((bool)_gamepadText)
		{
			_gamepadText.alpha = 0.8f;
			_gamepadSequence = DOTween.Sequence().AppendInterval(1f).Append(_gamepadText.DOFade(0.1f, 1f).SetEase(Ease.OutSine))
				.Append(_gamepadText.DOFade(0.8f, 1f).SetEase(Ease.InSine))
				.SetUpdate(isIndependentUpdate: true)
				.SetLoops(-1, LoopType.Restart);
		}
	}

	private void OnDisable()
	{
		_sequence?.Kill();
		_gamepadSequence?.Kill();
	}
}
