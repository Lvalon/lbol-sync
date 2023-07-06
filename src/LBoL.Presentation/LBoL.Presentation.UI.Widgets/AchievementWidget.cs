using DG.Tweening;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.UI.ExtraWidgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class AchievementWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private Image image;

	[SerializeField]
	private Image lockImage;

	public void SetAchievement(AchievementConfig config, bool unlock, bool rowEnd = false)
	{
		name = config.Id + "(Achievement)";
		Sprite sprite = ResourcesHelper.TryGetAchievementSprite(config.Id);
		if (sprite != null)
		{
			image.sprite = sprite;
		}
		lockImage.gameObject.SetActive(!unlock);
		if (config.Hidden && !unlock)
		{
			lockImage.color = Color.white;
			SimpleTooltipSource.CreateWithGeneralKey(root.gameObject, "Museum.Hidden", "Museum.HiddenDescription").WithPosition((!rowEnd) ? TooltipDirection.Right : TooltipDirection.Left, TooltipAlignment.Max);
		}
		else
		{
			IDisplayWord achievementDisplayWord = Achievements.GetAchievementDisplayWord(config.Id);
			SimpleTooltipSource.CreateDirect(root.gameObject, achievementDisplayWord.Name, achievementDisplayWord.Description).WithPosition((!rowEnd) ? TooltipDirection.Right : TooltipDirection.Left, TooltipAlignment.Max);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		root.DOKill(complete: true);
		root.DOScale(1.2f, 0.2f).SetUpdate(isIndependentUpdate: true);
		AudioManager.Button(2);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		root.DOKill(complete: true);
		root.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
	}
}
