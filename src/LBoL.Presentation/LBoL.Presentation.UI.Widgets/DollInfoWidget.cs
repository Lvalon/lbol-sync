using LBoL.Core.Units;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class DollInfoWidget : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI magicText;

	[SerializeField]
	private TextMeshProUGUI upCounterText;

	[SerializeField]
	private TextMeshProUGUI downCounterText;

	private ScenePositionTier _scenePositionTier;

	private Doll _doll;

	public Doll Doll
	{
		get
		{
			return _doll;
		}
		set
		{
			_doll = value;
			Refresh();
		}
	}

	public Transform TargetTransform
	{
		get
		{
			return _scenePositionTier.TargetTransform;
		}
		set
		{
			_scenePositionTier.TargetTransform = value;
		}
	}

	private void Awake()
	{
		_scenePositionTier = GetComponent<ScenePositionTier>() ?? gameObject.AddComponent<ScenePositionTier>();
	}

	public void Refresh()
	{
		if (_doll != null)
		{
			int? upCounter = _doll.UpCounter;
			if (upCounter.HasValue)
			{
				int valueOrDefault = upCounter.GetValueOrDefault();
				upCounterText.text = valueOrDefault.ToString();
				upCounterText.color = _doll.UpCounterColor;
			}
			else
			{
				upCounterText.text = "";
			}
			upCounter = _doll.DownCounter;
			if (upCounter.HasValue)
			{
				int valueOrDefault2 = upCounter.GetValueOrDefault();
				downCounterText.text = valueOrDefault2.ToString();
				downCounterText.color = _doll.DownCounterColor;
			}
			else
			{
				downCounterText.text = "";
			}
			if (_doll.HasMagic)
			{
				magicText.gameObject.SetActive(value: true);
				magicText.text = _doll.Magic + "/" + _doll.ActiveMagic;
			}
			else
			{
				magicText.gameObject.SetActive(value: false);
			}
		}
	}
}
