using LBoL.ConfigData;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public class MusicWidget : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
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
}
