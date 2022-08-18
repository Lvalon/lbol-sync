using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.Core.Battle.BattleActionRecord;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public class DebugBattleLogPanel : UiPanel
{
	[SerializeField]
	private ScrollRect actionListScrollRect;

	[SerializeField]
	private Transform actionListParent;

	[SerializeField]
	private GameObject actionTemplate;

	[SerializeField]
	private ScrollRect actionGraphScrollRect;

	[SerializeField]
	private Transform actionGraphParent;

	[SerializeField]
	private GameObject actionHeaderTemplate;

	[SerializeField]
	private TextMeshProUGUI textContent;

	[SerializeField]
	private TextMeshProUGUI infoText;

	public override PanelLayer Layer => PanelLayer.Topmost;

	private void Awake()
	{
		actionTemplate.gameObject.SetActive(value: false);
		actionHeaderTemplate.gameObject.SetActive(value: false);
	}

	public override UniTask InitializeAsync()
	{
		InputAction debugBattleLogAction = UiManager.Instance.DebugBattleLogAction;
		debugBattleLogAction.performed += OnDebugBattleLogClicked;
		infoText.text = "Battle Log (press " + debugBattleLogAction.GetBindingDisplayString() + " to close)";
		SetActionButtons(ActionRecord.ActionRecords);
		ActionRecord.ActionResolvedHandler = (Action<ActionRecord>)Delegate.Combine(ActionRecord.ActionResolvedHandler, new Action<ActionRecord>(OnActionResolved));
		return UniTask.CompletedTask;
	}

	private void OnDestroy()
	{
		UiManager.Instance.DebugBattleLogAction.performed -= OnDebugBattleLogClicked;
		ActionRecord.ActionResolvedHandler = (Action<ActionRecord>)Delegate.Remove(ActionRecord.ActionResolvedHandler, new Action<ActionRecord>(OnActionResolved));
	}

	protected override void OnEnterBattle()
	{
		SetActionButtons(Enumerable.Empty<ActionRecord>());
	}

	protected override void OnLeaveBattle()
	{
	}

	protected override void OnShowing()
	{
		actionListScrollRect.ScrollToBottom();
		if (ActionRecord.ActionRecords.Count > 0)
		{
			SetGraph(ActionRecord.ActionRecords.Last());
		}
	}

	private void SetActionButtons(IEnumerable<ActionRecord> actionRecords)
	{
		actionListParent.DestroyChildren();
		ActionRecord actionRecord = null;
		foreach (ActionRecord actionRecord2 in actionRecords)
		{
			actionRecord = actionRecord2;
			AppendActionButton(actionRecord2);
		}
		if (actionRecord != null)
		{
			SetGraph(actionRecord);
		}
		else
		{
			ClearGraph();
		}
	}

	private void OnActionResolved(ActionRecord actionRecord)
	{
		AppendActionButton(actionRecord);
		SetGraph(actionRecord);
		actionListScrollRect.ScrollToBottom();
	}

	private void AppendActionButton(ActionRecord actionRecord)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(actionTemplate, actionListParent);
		gameObject.SetActive(value: true);
		gameObject.GetComponentInChildren<TextMeshProUGUI>().text = actionRecord.Name;
		gameObject.GetComponentInChildren<Button>().onClick.AddListener(() =>
		{
			SetGraph(actionRecord);
		});
	}

	private void SetGraph(ActionRecord actionRecord)
	{
		ClearGraph();
		textContent.text = ActionRecord.Dump(actionRecord);
	}

	private void ClearGraph()
	{
		textContent.text = "";
	}

	private void OnDebugBattleLogClicked(InputAction.CallbackContext obj)
	{
		if (IsVisible)
		{
			Hide();
		}
		else
		{
			Show();
		}
	}
}
