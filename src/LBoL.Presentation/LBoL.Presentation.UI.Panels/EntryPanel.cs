using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.UI.Panels;

public class EntryPanel : UiPanel
{
	[SerializeField]
	private CanvasGroup info;

	protected override void OnShown()
	{
	}

	private void Update()
	{
		info.alpha = Mathf.Abs(Mathf.Sin(Time.time));
	}

	public void UI_StartGame()
	{
		if (Singleton<GameMaster>.Instance.CurrentSaveIndex.HasValue)
		{
			UiManager.GetPanel<MainMenuPanel>().Show();
		}
		else
		{
			UiManager.Show<ProfilePanel>();
		}
	}
}
