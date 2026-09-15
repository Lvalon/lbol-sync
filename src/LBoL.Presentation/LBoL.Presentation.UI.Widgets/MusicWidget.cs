using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public class MusicWidget : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
	[SerializeField]
	private CanvasGroup selectParticle;

	[SerializeField]
	private CanvasGroup enterParticle;

	[SerializeField]
	private GameObject selectIcon;

	[SerializeField]
	private TextMeshProUGUI numberText;

	[SerializeField]
	private TextMeshProUGUI nameText;

	private BgmConfig _config;

	private bool _isSelect;

	public BgmConfig Config => _config;

	public bool Interactable { get; set; } = true;

	public bool IsSelect
	{
		get
		{
			return _isSelect;
		}
		set
		{
			_isSelect = value;
			selectParticle.alpha = (_isSelect ? 1 : 0);
			selectIcon.SetActive(_isSelect);
		}
	}

	private void Awake()
	{
		IsSelect = false;
	}

	public void SetMusic(BgmConfig config, int number)
	{
		numberText.text = $"No.{number}";
		nameText.text = (config.ID + ".TrackName").Localize();
		_config = config;
	}

	public void RefreshLocalization()
	{
		if (_config != null)
		{
			nameText.text = (_config.ID + ".TrackName").Localize();
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (Interactable)
		{
			MusicRoomPanel panel = UiManager.GetPanel<MusicRoomPanel>();
			if (!_isSelect)
			{
				panel.PlayMusic(_config);
			}
			else
			{
				panel.StopMusic();
			}
			IsSelect = !_isSelect;
			enterParticle.alpha = 0f;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		enterParticle.alpha = 1f;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		enterParticle.alpha = 0f;
	}

	public void PlayThis()
	{
		UiManager.GetPanel<MusicRoomPanel>().PlayMusic(_config);
		IsSelect = true;
		enterParticle.alpha = 0f;
	}

	public virtual void OnSelect(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			OnPointerEnter(null);
		}
	}

	public virtual void OnDeselect(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			OnPointerExit(null);
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			pointerEventData.button = PointerEventData.InputButton.Left;
			OnPointerClick(pointerEventData);
		}
	}
}
