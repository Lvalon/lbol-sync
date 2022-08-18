using DG.Tweening;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class SideTipWidget : MonoBehaviour
{
	private TextMeshProUGUI _text;

	private const float MaxFade = 0.9f;

	private const float MinFade = 0.1f;

	private const float MaxPauseTime = 1f;

	private const float FadeToMinTime = 0.7f;

	private const float FadeToMaxTime = 0.7f;

	private void Awake()
	{
		_text = GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		_text.DOKill();
		_text.alpha = 0.9f;
		DOTween.Sequence().AppendInterval(1f).Append(_text.DOFade(0.1f, 0.7f).SetEase(Ease.OutSine))
			.Append(_text.DOFade(0.9f, 0.7f).SetEase(Ease.InSine))
			.SetUpdate(isIndependentUpdate: true)
			.SetLoops(-1, LoopType.Restart)
			.SetLink(gameObject);
	}
}
