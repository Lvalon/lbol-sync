using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class ScoreWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI titleText;

	[SerializeField]
	private TextMeshProUGUI scoreText;

	public void SetContent(string title, int num, int score)
	{
		if (num == 0)
		{
			titleText.text = title;
			scoreText.text = score.ToString();
		}
		else
		{
			titleText.text = title + $"({num})";
			scoreText.text = score.ToString();
		}
	}
}
