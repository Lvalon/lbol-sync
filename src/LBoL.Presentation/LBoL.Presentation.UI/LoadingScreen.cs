using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace LBoL.Presentation.UI;

public class LoadingScreen : MonoBehaviour
{
	[SerializeField]
	private CanvasGroup root;

	[SerializeField]
	private RectTransform wave;

	[SerializeField]
	private Transform logoGroup;

	public async UniTask Show(float duration = 0.5f)
	{
		root.gameObject.SetActive(value: true);
		if (duration >= 0.5f)
		{
			logoGroup.gameObject.SetActive(value: true);
			wave.gameObject.SetActive(value: true);
			wave.DOAnchorPos(new Vector2(-3840f, 0f), 24f).From(Vector2.zero).SetLoops(-1, LoopType.Restart)
				.SetEase(Ease.Linear);
		}
		else
		{
			logoGroup.gameObject.SetActive(value: false);
			wave.gameObject.SetActive(value: false);
		}
		await (Tween)root.DOFade(1f, duration).From(0f);
	}

	public async UniTask Hide(float duration = 0.5f)
	{
		await (Tween)root.DOFade(0f, duration).From(1f);
		wave.DOKill();
		root.gameObject.SetActive(value: false);
	}
}
