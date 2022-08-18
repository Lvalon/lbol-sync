using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ChangeLogPanel : UiPanel
{
	protected override void OnShown()
	{
	}

	protected override void OnHided()
	{
	}

	private void Awake()
	{
		GetComponent<Button>().onClick.AddListener(Hide);
	}
}
