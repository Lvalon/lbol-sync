using DG.Tweening;
using LBoL.ConfigData;
using LBoL.Core;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class BgmHint : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Transform actor;

	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private TextMeshProUGUI subText;

	[SerializeField]
	private float distance = 900f;

	private void Awake()
	{
		canvasGroup.alpha = 0f;
	}

	public void ShowHint(BgmConfig config)
	{
		this.DOKill();
		text.text = (config.ID + ".TrackName").Localize();
		subText.text = "TopInfo.Original".Localize() + (config.ID + ".Original").Localize();
		canvasGroup.alpha = 1f;
		actor.localPosition = new Vector3(distance, 0f, 0f);
		DOTween.Sequence().Append(actor.DOLocalMoveX(0f, 0.5f).SetEase(Ease.OutCubic)).AppendInterval(3f)
			.Append(canvasGroup.DOFade(0f, 0.5f))
			.SetLink(gameObject)
			.SetUpdate(isIndependentUpdate: true)
			.SetTarget(this);
	}
}
