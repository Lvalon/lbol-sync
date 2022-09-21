using DG.Tweening;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Widgets;

public class SpellDeclareWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform portraitRoot;

	public void DoAnimationIn()
	{
		portraitRoot.DOAnchorPos(new Vector2(1500f, -1000f), 1.5f).From().SetRelative()
			.SetEase(Ease.OutCubic);
		gameObject.GetOrAddComponent<CanvasGroup>().DOFade(0f, 0.4f).From(1f)
			.SetDelay(2f);
	}
}
