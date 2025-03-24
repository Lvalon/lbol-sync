using LBoL.Presentation.Units;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class BackgroundPanel : UiPanel<string>
{
	[SerializeField]
	private Image image;

	public override PanelLayer Layer => PanelLayer.Bottom;

	protected override void OnShowing(string bgName)
	{
		image.sprite = ResourcesHelper.LoadUiBackground(bgName);
		GameDirector.HideAll();
	}

	protected override void OnHided()
	{
		Sprite sprite = image.sprite;
		image.sprite = null;
		if ((bool)sprite)
		{
			ResourcesHelper.Release(sprite);
		}
		GameDirector.RevealAll(withStatus: true);
	}
}
