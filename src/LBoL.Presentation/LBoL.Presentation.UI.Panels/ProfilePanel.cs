using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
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
	private CanvasGroup nameInputRoot;

	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	private TextMeshProUGUI placeholder;

	[SerializeField]
	private CommonButtonWidget randomGenerateButton;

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

	private List<string> RandomNameList { get; set; }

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
		randomGenerateButton.button.onClick.AddListener(RandomGenerateName);
		confirm.onClick.AddListener(ConfirmInput);
		cancel.onClick.AddListener(CancelInput);
		deleteCancel.onClick.AddListener(OnProfileDeleteCancel);
		SteamDeckKeyboardHandler.Attach(inputField, confirm.gameObject);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void RefreshSaveDatas()
	{
		_clickedIndex = null;
		_clickedWidget = null;
		nameInputRoot.gameObject.SetActive(value: false);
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
		RandomNameList = "MainMenu.RandomNames".LocalizeStrings().ToList();
		if (RandomNameList.Count < 3)
		{
			RandomNameList.Add("Fantasy Wanderer");
			RandomNameList.Add("Scarlet Moon");
			RandomNameList.Add("Luna Watcher");
		}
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
		if (!nameInputRoot.gameObject.activeSelf)
		{
			if (widget.Profile == null)
			{
				_clickedIndex = index;
				_clickedWidget = widget;
				ShowNameInput(isCreate: true);
				return;
			}
			widget0.gameObject.GetComponent<Button>().interactable = false;
			widget1.gameObject.GetComponent<Button>().interactable = false;
			widget2.gameObject.GetComponent<Button>().interactable = false;
			GameMaster.SelectProfile(index);
			UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
			Hide();
		}
	}

	private void ShowNameInput(bool isCreate)
	{
		inputField.text = "";
		placeholder.text = RandomNameList[UnityEngine.Random.Range(0, RandomNameList.Count - 1)];
		nameInputRoot.gameObject.SetActive(value: true);
		_isCreate = isCreate;
		nameInputRoot.interactable = true;
		nameInputRoot.DOFade(1f, 0.3f).From(0f);
		GamepadNavigationManager.RefreshSelection();
	}

	private void HideNameInput()
	{
		nameInputRoot.interactable = false;
		TweenerCore<float, float, FloatOptions> tweenerCore = nameInputRoot.DOFade(0f, 0.3f).From(1f);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
		{
			nameInputRoot.gameObject.SetActive(value: false);
			GamepadNavigationManager.RefreshSelection();
		}));
	}

	private void RandomGenerateName()
	{
		List<string> list = RandomNameList.ToList();
		string text = inputField.text;
		if (!text.IsNullOrEmpty() && list.Contains(text))
		{
			list.Remove(text);
		}
		text = placeholder.text;
		if (!text.IsNullOrEmpty() && list.Contains(text))
		{
			list.Remove(text);
		}
		int index = UnityEngine.Random.Range(0, list.Count - 1);
		inputField.text = list[index];
	}

	private void ConfirmInput()
	{
		if (!_clickedIndex.HasValue)
		{
			throw new InvalidOperationException("Confirm input while selected index is null");
		}
		string text = placeholder.text;
		if (!string.IsNullOrWhiteSpace(inputField.text))
		{
			text = inputField.text;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			UiManager.GetDialog<MessageDialog>().Show(new MessageContent
			{
				TextKey = "InvalidProfileName",
				Buttons = DialogButtons.Confirm
			});
			return;
		}
		if (_isCreate)
		{
			GameMaster.CreateAndSelectProfile(_clickedIndex.Value, text);
		}
		else
		{
			GameMaster.SetProfileName(_clickedIndex.Value, text);
		}
		SetSaveData(_clickedWidget, _clickedIndex.Value);
		UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
		_clickedIndex = null;
		_clickedWidget = null;
		HideNameInput();
	}

	private void CancelInput()
	{
		_clickedIndex = null;
		_clickedWidget = null;
		inputField.text = "";
		HideNameInput();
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
		GamepadNavigationManager.RefreshSelection();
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
			GamepadNavigationManager.RefreshSelection();
		}));
	}

	private void OnProfileEditActive(int index, ProfileWidget widget)
	{
		_clickedIndex = index;
		_clickedWidget = widget;
		ShowNameInput(isCreate: false);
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
		if (nameInputRoot.gameObject.activeSelf)
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				if (EventSystem.current.currentSelectedGameObject == inputField.gameObject)
				{
					GamepadNavigationManager.RefreshSelection();
				}
			}
			else
			{
				ConfirmInput();
			}
		}
		else if (deleteConfirmPanel.activeSelf)
		{
			OnProfileDeleteConfirm();
		}
	}

	void IInputActionHandler.OnCancel()
	{
		if (nameInputRoot.gameObject.activeSelf)
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				if (EventSystem.current.currentSelectedGameObject == inputField.gameObject)
				{
					GamepadNavigationManager.RefreshSelection();
				}
			}
			else
			{
				CancelInput();
			}
		}
		else if (deleteConfirmPanel.activeSelf)
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				AudioManager.Button(1);
			}
			OnProfileDeleteCancel();
		}
		else
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				AudioManager.Button(1);
			}
			Hide();
		}
	}
}
