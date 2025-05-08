using DG.Tweening;
using LBoL.ConfigData;
using LBoL.Core;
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

	public string Id { get; private set; }

	public AchievementConfig Config { get; private set; }

	public bool Unlock { get; private set; }

	public bool Reveal { get; private set; }

	public bool Hidden
	{
		get
		{
			if (Config.Hidden && !Unlock)
			{
				return !Reveal;
			}
			return false;
		}
	}

	public IDisplayWord DisplayWord => Achievements.GetAchievementDisplayWord(Id);

	public void SetAchievement(AchievementConfig config, bool unlock, bool reveal = false)
	{
		Id = config.Id;
		Unlock = unlock;
		Config = config;
		Reveal = reveal;
		name = Id + "(Achievement)";
		Sprite sprite = ResourcesHelper.TryGetAchievementSprite(Id);
		if ((bool)sprite)
		{
			image.sprite = sprite;
		}
		lockImage.gameObject.SetActive(!Unlock);
		if (Hidden)
		{
			lockImage.color = Color.white;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		transform.DOKill(complete: true);
		transform.DOScale(1.2f, 0.2f).SetUpdate(isIndependentUpdate: true);
		AudioManager.Button(2);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		transform.DOKill(complete: true);
		transform.DOScale(1f, 0.2f).SetUpdate(isIndependentUpdate: true);
	}
}
