using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SelectBaseManaPanel : UiPanel<SelectBaseManaPayload>
{
	[SerializeField]
	private Transform manaParent;

	[SerializeField]
	private SelectBaseManaWidget manaTemplate;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button cancelButton;

	[SerializeField]
	[FormerlySerializedAs("displaytext")]
	private TextMeshProUGUI displayText;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> colorSpriteTable;

	[SerializeField]
	private AssociationList<ManaColor, ParticleSystem.MinMaxGradient> colorParticleTable;

	[SerializeField]
	private Button checkButton;

	[SerializeField]
	private Image checkIcon;

	[SerializeField]
	private GameObject checkText;

	[SerializeField]
	private Sprite onSprite;

	[SerializeField]
	private Sprite offSprite;

	[SerializeField]
	private CanvasGroup minimizedRoot;

	private readonly List<SelectBaseManaWidget> _baseManaWidgets = new List<SelectBaseManaWidget>();

	private readonly List<int> _selectIndexOrder = new List<int>();

	private bool _isMinimized;

	public override PanelLayer Layer => PanelLayer.Top;

	public int Min { get; private set; }

	public int Max { get; private set; }

	public ManaGroup SelectedMana { get; private set; }

	public bool IsCanceled { get; private set; }

	public void Awake()
	{
		confirmButton.onClick.AddListener(Confirm);
		cancelButton.onClick.AddListener(Cancel);
		manaTemplate.gameObject.SetActive(value: false);
		checkButton.onClick.AddListener(() =>
		{
			if (_isMinimized)
			{
				minimizedRoot.alpha = 1f;
				minimizedRoot.blocksRaycasts = true;
				checkText.SetActive(value: false);
				checkIcon.sprite = onSprite;
				UiManager.GetPanel<PlayBoard>().IsTempLocked = false;
				UiManager.GetPanel<VnPanel>().IsTempLocked = false;
			}
			else
			{
				minimizedRoot.alpha = 0f;
				minimizedRoot.blocksRaycasts = false;
				checkText.SetActive(value: true);
				checkIcon.sprite = offSprite;
				UiManager.GetPanel<PlayBoard>().IsTempLocked = true;
				UiManager.GetPanel<VnPanel>().IsTempLocked = true;
			}
			_isMinimized = !_isMinimized;
		});
	}

	protected override void OnEnterGameRun()
	{
		GameRun.InteractionViewer.Register<SelectBaseManaInteraction>(ViewSelectBaseMana);
	}

	protected override void OnLeaveGameRun()
	{
		GameRun.InteractionViewer.Unregister<SelectBaseManaInteraction>(ViewSelectBaseMana);
	}

	protected override void OnShowing(SelectBaseManaPayload payload)
	{
		_isMinimized = false;
		checkText.SetActive(value: false);
		checkIcon.sprite = onSprite;
		cancelButton.gameObject.SetActive(payload.CanCancel);
		Min = payload.Min;
		Max = payload.Max;
		confirmButton.interactable = 0 >= Min;
		SelectedMana = ManaGroup.Empty;
		IsCanceled = false;
		foreach (ManaColor item in payload.BaseMana.EnumerateColors())
		{
			int num = Math.Min(payload.BaseMana.GetValue(item), Max);
			for (int i = 0; i < num; i++)
			{
				SelectBaseManaWidget selectBaseManaWidget = UnityEngine.Object.Instantiate(manaTemplate, manaParent);
				selectBaseManaWidget.gameObject.SetActive(value: true);
				selectBaseManaWidget.Color = item;
				selectBaseManaWidget.SetSprite(colorSpriteTable.TryGetValue(item, out var value) ? value : null, colorParticleTable.TryGetValue(item, out var value2) ? value2 : ((ParticleSystem.MinMaxGradient)null));
				selectBaseManaWidget.SelectedChanged += (object sender, EventArgs args) =>
				{
					SelectBaseManaWidget widget = sender as SelectBaseManaWidget;
					if ((object)widget != null)
					{
						if (widget.IsSelected && !_selectIndexOrder.Exists((int t) => t == _baseManaWidgets.IndexOf(widget)))
						{
							_selectIndexOrder.Add(_baseManaWidgets.IndexOf(widget));
						}
						if (!widget.IsSelected)
						{
							_selectIndexOrder.Remove(_baseManaWidgets.IndexOf(widget));
						}
					}
					int num2 = _baseManaWidgets.Count((SelectBaseManaWidget w) => w.IsSelected);
					if (num2 > Max)
					{
						_baseManaWidgets[_selectIndexOrder[0]].SetSelected(isSelect: false);
					}
					num2 = _baseManaWidgets.Count((SelectBaseManaWidget w) => w.IsSelected);
					confirmButton.interactable = num2 >= Min && num2 <= Max;
				};
				_baseManaWidgets.Add(selectBaseManaWidget);
			}
		}
	}

	protected override void OnHided()
	{
		foreach (SelectBaseManaWidget baseManaWidget in _baseManaWidgets)
		{
			UnityEngine.Object.Destroy(baseManaWidget.gameObject);
		}
		_baseManaWidgets.Clear();
	}

	private void Confirm()
	{
		foreach (SelectBaseManaWidget baseManaWidget in _baseManaWidgets)
		{
			if (baseManaWidget.IsSelected)
			{
				SelectedMana += ManaGroup.Single(baseManaWidget.Color);
			}
		}
		IsCanceled = false;
		Hide();
	}

	private void Cancel()
	{
		IsCanceled = true;
		Hide();
	}

	public IEnumerator ShowAsync(SelectBaseManaPayload payload)
	{
		Show(payload);
		yield return new WaitWhile(() => IsVisible);
	}

	private IEnumerator ViewSelectBaseMana(SelectBaseManaInteraction interaction)
	{
		if (interaction.Description != null)
		{
			displayText.text = interaction.Description;
		}
		else
		{
			GameEntity source = interaction.Source;
			if (source != null)
			{
				displayText.text = source.Name + ": " + source.Description;
			}
		}
		yield return ShowAsync(new SelectBaseManaPayload
		{
			BaseMana = interaction.PendingMana,
			Min = interaction.Min,
			Max = interaction.Max,
			CanCancel = interaction.CanCancel
		});
		if (IsCanceled)
		{
			interaction.Cancel();
		}
		else
		{
			interaction.SelectedMana = SelectedMana;
		}
	}
}
