using DG.Tweening;
using LBoL.Presentation.UI.Panels;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public class EndTurnButtonWidget : CommonButtonWidget
{
	private void Awake()
	{
		if (button != null)
		{
			button.onClick.AddListener(() =>
			{
				AudioManager.Button(audioIndex);
			});
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		UiManager.GetPanel<PlayBoard>().CardUi.StartCardsEndNotify();
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		if (hoverScale > 1f)
		{
			root.DOKill();
			root.DOScale(1f, 0.1f).SetAutoKill();
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
	}
}
