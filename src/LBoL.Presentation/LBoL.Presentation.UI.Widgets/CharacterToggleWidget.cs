using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CharacterToggleWidget : CommonButtonWidget
{
	[SerializeField]
	private TextMeshProUGUI text;

	[SerializeField]
	private Image image;

	[FormerlySerializedAs("Bg")]
	[SerializeField]
	private Image bg;

	[SerializeField]
	private Sprite normalSprite;

	[SerializeField]
	private Sprite disableSprite;

	public void SetCharacter(string characterName, Sprite sprite, bool isSelectable)
	{
		image.sprite = sprite;
		if (isSelectable)
		{
			image.color = Color.white;
			bg.sprite = normalSprite;
			text.text = characterName;
		}
		else
		{
			image.color = Color.black;
			bg.sprite = disableSprite;
			text.text = "Museum.LockName".Localize();
		}
		GetComponent<Toggle>().interactable = isSelectable;
	}
}
