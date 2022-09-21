using LBoL.ConfigData;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public class MusicWidget : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private GameObject selectParticle;

	[SerializeField]
	private GameObject enterParticle;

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
			selectParticle.SetActive(_isSelect);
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
		nameText.text = config.TrackName;
		_config = config;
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
			enterParticle.SetActive(value: false);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!selectParticle.activeSelf)
		{
			enterParticle.SetActive(value: true);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (enterParticle.activeSelf)
		{
			enterParticle.SetActive(value: false);
		}
	}

	public void PlayThis()
	{
		UiManager.GetPanel<MusicRoomPanel>().PlayMusic(_config);
		IsSelect = true;
		enterParticle.SetActive(value: false);
	}
}
