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

	void Reset()
	{
	}
}
