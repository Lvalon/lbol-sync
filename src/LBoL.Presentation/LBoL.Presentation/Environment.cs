using System;
using System.Collections;
using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core.SaveData;
using LBoL.Presentation.Units;
using Spine;
using UnityEngine;

namespace LBoL.Presentation;

public class Environment : MonoBehaviour
{
	[SerializeField]
	private Transform spineRoot;

	[SerializeField]
	private Transform spriteRoot;

	[SerializeField]
	private GameObject gapRoot;

	[SerializeField]
	private YukariRoom yukariRoom;

	[SerializeField]
	private GameObject yukariRoomSimple;

	[SerializeField]
	private List<EnvironmentObject> templates;

	[SerializeField]
	private List<Transform> simpleTemplates;

	private static bool _inGapRoom;

	public static Environment Instance { get; private set; }

	private static string StageName { get; set; }

	private static int StationLevel { get; set; }

	private static string CurrentEnvironmentName { get; set; }

	public static EnvironmentObject CurrentEnvironment { get; set; }

	private static bool TryToSetAnimation { get; set; }

	private static Spine.AnimationState State => CurrentEnvironment.skeletonAnimation.state;

	private void Awake()
	{
		Instance = this;
		spineRoot.gameObject.SetActive(value: true);
		gapRoot.SetActive(value: false);
		yukariRoom.gameObject.SetActive(value: false);
		yukariRoomSimple.SetActive(value: false);
	}

	private void Update()
	{
		if (TryToSetAnimation && State != null)
		{
			State.SetAnimation(0, "idle", loop: true).TimeScale = 1f;
			TryToSetAnimation = false;
		}
	}

	private void OnEnable()
	{
		GameMaster.SettingsChanged += OnSettingsChanged;
	}

	private void OnDisable()
	{
		GameMaster.SettingsChanged -= OnSettingsChanged;
	}

	private void OnSettingsChanged(GameSettingsSaveData saveData)
	{
		Debug.Log("AnimatingEnvironment setting changed: " + GameMaster.IsAnimatingEnvironmentEnabled);
	}

	public IEnumerator LoadEnvironment(string stageId, int stationLevel)
	{
		_ = GameMaster.IsAnimatingEnvironmentEnabled;
		StageName = stageId;
		StationLevel = stationLevel;
		StageConfig stageConfig = StageConfig.FromId(StageName);
		if (stageConfig == null)
		{
			throw new InvalidOperationException("有一个Stage的表格没配：" + StageName);
		}
		string text;
		if (!stageConfig.Obj4.IsNullOrEmpty() && StationLevel >= stageConfig.Level4)
		{
			text = stageConfig.Obj4;
		}
		else if (!stageConfig.Obj3.IsNullOrEmpty() && StationLevel >= stageConfig.Level3)
		{
			text = stageConfig.Obj3;
		}
		else if (!stageConfig.Obj2.IsNullOrEmpty() && StationLevel >= stageConfig.Level2)
		{
			text = stageConfig.Obj2;
		}
		else
		{
			text = ((stageConfig.Obj1.IsNullOrEmpty() || StationLevel < stageConfig.Level1) ? stageConfig.Obj0 : stageConfig.Obj1);
		}
		if (text == CurrentEnvironmentName && CurrentEnvironment != null)
		{
			spineRoot.gameObject.SetActive(value: true);
			yield break;
		}
		EnvironmentObject original = templates[0];
		foreach (EnvironmentObject template in templates)
		{
			if (template.name == text)
			{
				original = template;
				break;
			}
		}
		if (CurrentEnvironment != null)
		{
			ClearEnvironment();
		}
		CurrentEnvironmentName = text;
		CurrentEnvironment = UnityEngine.Object.Instantiate(original, spineRoot);
		if (CurrentEnvironment.skeletonAnimation != null)
		{
			TryToSetAnimation = true;
		}
		spineRoot.gameObject.SetActive(value: true);
	}

	public void ClearEnvironment()
	{
		spineRoot.gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(CurrentEnvironment.gameObject);
		StageName = null;
		CurrentEnvironment = null;
		if (_inGapRoom)
		{
			LeaveGapRoom();
		}
	}

	public static void EnterGapRoom()
	{
		if (_inGapRoom)
		{
			Debug.LogError("[Environment] Reenter gap room");
			return;
		}
		_inGapRoom = true;
		Instance.spineRoot.gameObject.SetActive(value: false);
		Instance.gapRoot.SetActive(value: true);
		GameDirector.HideAll();
		if (GameMaster.IsAnimatingEnvironmentEnabled)
		{
			Instance.yukariRoom.Enter();
		}
		Instance.yukariRoom.gameObject.SetActive(GameMaster.IsAnimatingEnvironmentEnabled);
		Instance.yukariRoomSimple.SetActive(!GameMaster.IsAnimatingEnvironmentEnabled);
	}

	public static void LeaveGapRoom()
	{
		if (!_inGapRoom)
		{
			Debug.LogError("[Environment] LeaveGapRoom while not in gap room");
			return;
		}
		_inGapRoom = false;
		Instance.spineRoot.gameObject.SetActive(value: true);
		Instance.gapRoot.SetActive(value: false);
		GameDirector.RevealAll();
		if (GameMaster.IsAnimatingEnvironmentEnabled)
		{
			Instance.yukariRoom.Leave();
		}
	}
}
