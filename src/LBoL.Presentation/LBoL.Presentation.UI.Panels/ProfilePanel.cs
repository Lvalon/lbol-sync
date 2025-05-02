using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base;
using LBoL.Core;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class ProfilePanel : UiPanel, IInputActionHandler
{
	[SerializeField]
	private ProfileWidget widget0;

	[SerializeField]
	private ProfileWidget widget1;

	[SerializeField]
	private ProfileWidget widget2;

	[SerializeField]
	private GameObject deleteConfirmPanel;

	[SerializeField]
	private GameObject nameInputRoot;

	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	private Button confirm;

	[SerializeField]
	private Button cancel;

	[SerializeField]
	private Button deleteConfirm;

	[SerializeField]
	private Button deleteCancel;

	[SerializeField]
	private AssociationList<string, Sprite> headPicList;

	private int? _clickedIndex;

	private ProfileWidget _clickedWidget;

	private bool _isCreate;

	private CanvasGroup _canvasGroup;

	public void Awake()
	{
		widget0.GetComponent<Button>().onClick.AddListener(() =>
		{
			OnProfileClicked(0, widget0);
		});
		widget1.GetComponent<Button>().onClick.AddListener(() =>
		{
			OnProfileClicked(1, widget1);
		});
		widget2.GetComponent<Button>().onClick.AddListener(() =>
		{
			OnProfileClicked(2, widget2);
		});
		widget0.Init(() =>
		{
			OnProfileDeleteActive(0, widget0);
		}, () =>
		{
			OnProfileEditActive(0, widget0);
		});
		widget1.Init(() =>
		{
			OnProfileDeleteActive(1, widget1);
		}, () =>
		{
			OnProfileEditActive(1, widget1);
		});
		widget2.Init(() =>
		{
			OnProfileDeleteActive(2, widget2);
		}, () =>
		{
			OnProfileEditActive(2, widget2);
		});
		confirm.onClick.AddListener(ConfirmInput);
		cancel.onClick.AddListener(CancelInput);
		deleteCancel.onClick.AddListener(OnProfileDeleteCancel);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void RefreshSaveDatas()
	{
		_clickedIndex = null;
		_clickedWidget = null;
		nameInputRoot.SetActive(value: false);
		SetSaveData(widget0, 0);
		SetSaveData(widget1, 1);
		SetSaveData(widget2, 2);
		widget0.gameObject.GetComponent<Button>().interactable = true;
		widget1.gameObject.GetComponent<Button>().interactable = true;
		widget2.gameObject.GetComponent<Button>().interactable = true;
	}

	protected override void OnShowing()
	{
		RefreshSaveDatas();
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		EntryPanel panel = UiManager.GetPanel<EntryPanel>();
		MainMenuPanel panel2 = UiManager.GetPanel<MainMenuPanel>();
		if (Singleton<GameMaster>.Instance.CurrentSaveIndex.HasValue)
		{
			panel2.ChangeToMain(1f);
			if (panel.IsVisible)
			{
				panel.Hide();
			}
		}
		else
		{
			panel2.ChangeToLogo();
			if (!panel.IsVisible)
			{
				panel.Show();
			}
		}
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	public void OnProfileClicked(int index, ProfileWidget widget)
	{
		if (!nameInputRoot.activeSelf)
		{
			if (widget.Profile == null)
			{
				_clickedIndex = index;
				_clickedWidget = widget;
				inputField.text = "";
				nameInputRoot.gameObject.SetActive(value: true);
				_isCreate = true;
				nameInputRoot.GetComponent<CanvasGroup>().interactable = true;
				nameInputRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.3f).From(0f);
			}
			else
			{
				widget0.gameObject.GetComponent<Button>().interactable = false;
				widget1.gameObject.GetComponent<Button>().interactable = false;
				widget2.gameObject.GetComponent<Button>().interactable = false;
				GameMaster.SelectProfile(index);
				UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
				Hide();
			}
		}
	}

	private void ConfirmInput()
	{
		if (!_clickedIndex.HasValue)
		{
			throw new InvalidOperationException("Confirm input while selected index is null");
		}
		if (string.IsNullOrWhiteSpace(inputField.text))
		{
			UiManager.GetDialog<MessageDialog>().Show(new MessageContent
			{
				TextKey = "GamepadUnfinishedText",
				Buttons = DialogButtons.Confirm
			});
			return;
		}
		if (_isCreate)
		{
			GameMaster.CreateAndSelectProfile(_clickedIndex.Value, inputField.text);
		}
		else
		{
			GameMaster.SetProfileName(_clickedIndex.Value, inputField.text);
		}
		SetSaveData(_clickedWidget, _clickedIndex.Value);
		UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
		_clickedIndex = null;
		_clickedWidget = null;
		nameInputRoot.GetComponent<CanvasGroup>().interactable = false;
		TweenerCore<float, float, FloatOptions> tweenerCore = nameInputRoot.GetComponent<CanvasGroup>().DOFade(0f, 0.3f).From(1f);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
		{
			nameInputRoot.gameObject.SetActive(value: false);
		}));
	}

	private void CancelInput()
	{
		_clickedIndex = null;
		_clickedWidget = null;
		inputField.text = "";
		nameInputRoot.GetComponent<CanvasGroup>().interactable = false;
		TweenerCore<float, float, FloatOptions> tweenerCore = nameInputRoot.GetComponent<CanvasGroup>().DOFade(0f, 0.3f).From(1f);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
		{
			nameInputRoot.gameObject.SetActive(value: false);
		}));
	}

	private void SetSaveData(ProfileWidget widget, int index)
	{
		if (GameMaster.TryLoadProfileSaveData(index, out var saveData))
		{
			if (GameMaster.TryLoadGameRunSaveData(index, out var saveData2) == GameMaster.GameRunSaveDataLoadResult.Success)
			{
				widget.SetSaveData(saveData, saveData2);
			}
			else
			{
				widget.SetSaveData(saveData, null);
			}
		}
		else
		{
			widget.SetSaveData(null, null);
		}
	}

	private void OnProfileDeleteActive(int index, ProfileWidget widget)
	{
		_clickedIndex = index;
		_clickedWidget = widget;
		deleteConfirmPanel.GetComponent<CanvasGroup>().alpha = 0f;
		deleteConfirmPanel.SetActive(value: true);
		deleteConfirmPanel.GetComponent<CanvasGroup>().interactable = true;
		deleteConfirmPanel.GetComponent<CanvasGroup>().DOFade(1f, 0.5f).From(0f);
		deleteConfirm.onClick.RemoveAllListeners();
		deleteConfirm.onClick.AddListener(OnProfileDeleteConfirm);
	}

	private void OnProfileDeleteConfirm()
	{
		_ = _clickedWidget.Profile;
		int? clickedIndex = _clickedIndex;
		if (clickedIndex.HasValue)
		{
			int valueOrDefault = clickedIndex.GetValueOrDefault();
			GameMaster.DeleteProfile(valueOrDefault);
		}
		OnProfileDeleteCancel();
		RefreshSaveDatas();
	}

	private void OnProfileDeleteCancel()
	{
		_clickedIndex = null;
		_clickedWidget = null;
		deleteConfirmPanel.GetComponent<CanvasGroup>().interactable = false;
		TweenerCore<float, float, FloatOptions> tweenerCore = deleteConfirmPanel.GetComponent<CanvasGroup>().DOFade(0f, 0.5f).From(1f);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
		{
			deleteConfirmPanel.SetActive(value: false);
		}));
	}

	private void OnProfileEditActive(int index, ProfileWidget widget)
	{
		_clickedIndex = index;
		_clickedWidget = widget;
		inputField.text = "";
		nameInputRoot.gameObject.SetActive(value: true);
		nameInputRoot.GetComponent<CanvasGroup>().interactable = true;
		nameInputRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.3f).From(0f);
	}

	public Sprite GetHeadSprite(string spriteName)
	{
		if (!headPicList.TryGetValue(spriteName, out var value))
		{
			return headPicList["null"];
		}
		return value;
	}

	void IInputActionHandler.OnConfirm()
	{
		if (nameInputRoot.activeSelf)
		{
			ConfirmInput();
		}
		else if (deleteConfirmPanel.activeSelf)
		{
			OnProfileDeleteConfirm();
		}
	}

	void IInputActionHandler.OnCancel()
	{
		if (nameInputRoot.activeSelf)
		{
			CancelInput();
		}
		else if (deleteConfirmPanel.activeSelf)
		{
			OnProfileDeleteCancel();
		}
		else
		{
			Hide();
		}
	}
}
