using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class AchievementHintWidget : MonoBehaviour
{
	[SerializeField]
	private RectTransform root;

	[SerializeField]
	private Image image;

	[SerializeField]
	private TextMeshProUGUI title;

	[SerializeField]
	private TextMeshProUGUI description;

	public void SetAchievementHint(string key)
	{
		IDisplayWord achievementDisplayWord = Achievements.GetAchievementDisplayWord(key);
		title.text = achievementDisplayWord.Name;
		description.text = achievementDisplayWord.Description;
		Sprite sprite = ResourcesHelper.TryGetAchievementSprite(key);
		if (sprite != null)
		{
			image.sprite = sprite;
		}
	}
}
