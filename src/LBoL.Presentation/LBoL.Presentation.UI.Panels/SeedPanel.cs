using System;
using LBoL.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SeedPanel : UiPanel<ulong?>
{
	[SerializeField]
	private TMP_InputField input;

	[SerializeField]
	private TextMeshProUGUI hint;

	[SerializeField]
	private Button cancel;

	[SerializeField]
	private Button reset;

	[SerializeField]
	private Button confirm;

	public void Awake()
	{
		hint.text = "使用特定种子开始游戏，将无法获得成就和解锁游戏内容。";
		cancel.onClick.AddListener(Hide);
		reset.onClick.AddListener(Reset);
		confirm.onClick.AddListener(Confirm);
	}

	protected override void OnShowing(ulong? payload)
	{
		input.text = ((!payload.HasValue) ? string.Empty : RandomGen.SeedToString(payload.Value));
	}

	private void Reset()
	{
		input.text = null;
	}

	private void Confirm()
	{
		if (string.IsNullOrWhiteSpace(input.text))
		{
			Hide();
			return;
		}
		try
		{
			RandomGen.ParseSeed(input.text);
			Hide();
		}
		catch (OverflowException)
		{
			Debug.LogError("Seed too large");
		}
		catch (ArgumentException)
		{
			Debug.LogError("Invalid seed format");
		}
	}
}
