namespace LBoL.Presentation.UI;

public interface IInputActionHandler
{
	void OnConfirm()
	{
	}

	void OnCancel()
	{
	}

	void OnNavigate(NavigateDirection dir)
	{
	}

	void BeginSkipDialog()
	{
	}

	void EndSkipDialog()
	{
	}

	void BeginShowEnemyMoveOrder()
	{
	}

	void EndShowEnemyMoveOrder()
	{
	}

	void OnSelect(int i)
	{
	}

	void OnUseUs()
	{
	}

	void OnEndTurn()
	{
	}

	void OnToggleBaseDeck()
	{
	}

	void OnToggleDrawZone()
	{
	}

	void OnToggleDiscardZone()
	{
	}

	void OnToggleExileZone()
	{
	}

	void OnToggleMap()
	{
	}

	void Reset()
	{
	}
}
