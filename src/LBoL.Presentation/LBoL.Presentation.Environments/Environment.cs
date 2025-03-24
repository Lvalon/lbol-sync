using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Presentation.Units;
using Spine;
using UnityEngine;

namespace LBoL.Presentation.Environments;

public class Environment : MonoBehaviour
{
	[SerializeField]
	private Transform stageRoot;

	[SerializeField]
	private GameObject gapRoot;

	[SerializeField]
	private YukariRoom yukariRoom;

	[SerializeField]
	private GameObject yukariRoomSimple;

	[SerializeField]
	private IntoFinalEffect intoFinalEffect;

	[SerializeField]
	private List<EnvironmentObject> templates;

	[SerializeField]
	private List<EnvironmentObject> simpleTemplates;

	private static bool _inGapRoom;

	public static Environment Instance { get; private set; }

	private static string StageName { get; set; }

	private static int StationLevel { get; set; }

	private static string CurrentEnvironmentName { get; set; }

	public static EnvironmentObject CurrentEnvironment { get; set; }

	private static Spine.AnimationState State => CurrentEnvironment.skeletonAnimation.state;

	private void Awake()
	{
		Instance = this;
		stageRoot.gameObject.SetActive(value: true);
		gapRoot.SetActive(value: false);
		yukariRoom.gameObject.SetActive(value: false);
		yukariRoomSimple.SetActive(value: false);
	}

	public IEnumerator LoadEnvironment(string stageId, int stationLevel)
	{
		StageName = stageId;
		StationLevel = stationLevel;
		StageConfig stageConfig = StageConfig.FromId(StageName);
		if (stageConfig == null)
		{
			throw new InvalidOperationException("有一个Stage的表格没配：" + StageName);
		}
		string environmentId;
		if (!stageConfig.Obj4.IsNullOrEmpty() && StationLevel >= stageConfig.Level4)
		{
			environmentId = stageConfig.Obj4;
		}
		else if (!stageConfig.Obj3.IsNullOrEmpty() && StationLevel >= stageConfig.Level3)
		{
			environmentId = stageConfig.Obj3;
		}
		else if (!stageConfig.Obj2.IsNullOrEmpty() && StationLevel >= stageConfig.Level2)
		{
			environmentId = stageConfig.Obj2;
		}
		else
		{
			environmentId = ((stageConfig.Obj1.IsNullOrEmpty() || StationLevel < stageConfig.Level1) ? stageConfig.Obj0 : stageConfig.Obj1);
		}
		yield return LoadEnvironment(environmentId);
	}

	public IEnumerator LoadEnvironment(string environmentId)
	{
		if (environmentId == CurrentEnvironmentName && (bool)CurrentEnvironment)
		{
			stageRoot.gameObject.SetActive(value: true);
			yield break;
		}
		EnvironmentObject environmentObject = (GameMaster.IsAnimatingEnvironmentEnabled ? templates.FirstOrDefault((EnvironmentObject eo) => eo.name == environmentId) : simpleTemplates.FirstOrDefault((EnvironmentObject eo) => eo.name == environmentId));
		if ((bool)environmentObject)
		{
			if ((bool)CurrentEnvironment)
			{
				ClearEnvironment();
			}
			CurrentEnvironmentName = environmentId;
			CurrentEnvironment = UnityEngine.Object.Instantiate(environmentObject, stageRoot);
			if ((bool)CurrentEnvironment.skeletonAnimation)
			{
				SetSpineAnimationTask().Forget();
			}
			stageRoot.gameObject.SetActive(value: true);
		}
	}

	private static async UniTask SetSpineAnimationTask()
	{
		bool setting = true;
		while (setting)
		{
			if (State != null)
			{
				ExposedList<Spine.Animation> animations = State.Data.SkeletonData.Animations;
				int num = 0;
				foreach (Spine.Animation item in animations.Where((Spine.Animation anime) => anime.Name.Contains("idle")))
				{
					State.SetAnimation(num, item, loop: true);
					num++;
				}
				setting = false;
			}
			await UniTask.NextFrame();
		}
	}

	public void ClearEnvironment()
	{
		stageRoot.gameObject.SetActive(value: false);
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
		Instance.stageRoot.gameObject.SetActive(value: false);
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
		Instance.stageRoot.gameObject.SetActive(value: true);
		Instance.gapRoot.SetActive(value: false);
		GameDirector.RevealAll(withStatus: true);
		if (GameMaster.IsAnimatingEnvironmentEnabled)
		{
			Instance.yukariRoom.Leave();
		}
	}

	public static void PlayFinalStageEffect()
	{
		_ = CurrentEnvironment != null;
	}

	public async UniTask IntoFinalTask()
	{
		IntoFinalEffect effect = UnityEngine.Object.Instantiate(intoFinalEffect);
		await effect.PlayTask();
		UnityEngine.Object.Destroy(effect.gameObject, 5f);
	}
}
