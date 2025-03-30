using System;
using LBoL.Base;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.ExtraWidgets;

public class SelectBaseManaWidget : CommonButtonWidget
{
	[FormerlySerializedAs("selectParticle")]
	[SerializeField]
	private GameObject particleRoot;

	[SerializeField]
	private ParticleSystem particle;

	[SerializeField]
	private Image image;

	public ManaColor Color { get; set; }

	public bool IsSelected { get; private set; }

	public event EventHandler SelectedChanged;

	private void Awake()
	{
		particleRoot.SetActive(value: false);
	}

	public void SetSprite(Sprite sprite, ParticleSystem.MinMaxGradient color)
	{
		image.sprite = sprite;
		ParticleSystem.MainModule main = particle.main;
		main.startColor = color;
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			SetSelected(!IsSelected);
			AudioManager.Button();
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		AudioManager.Button(2);
	}

	public void SetSelected(bool isSelect)
	{
		IsSelected = isSelect;
		if (IsSelected)
		{
			image.transform.localScale = Vector3.one * 1.1f;
		}
		else
		{
			image.transform.localScale = Vector3.one;
		}
		particleRoot.SetActive(IsSelected);
		SelectedChanged?.Invoke(this, EventArgs.Empty);
	}
}
