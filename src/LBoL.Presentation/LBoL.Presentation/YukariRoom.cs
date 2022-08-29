using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace LBoL.Presentation;

public class YukariRoom : MonoBehaviour
{
	[Serializable]
	public class OutdoorBuilding
	{
		public Transform transform;

		public float period;

		public float maxZ;

		public Vector3 movementRange;

		public float rotationOffset;

		public float xyOffset;

		private Vector3 originPos;

		public void UpdateTransform(float t, float transition)
		{
			transform.rotation = Quaternion.Euler(0f, 0f, Sine(t + rotationOffset, period, maxZ) * transition);
			transform.position = originPos + new Vector3(Sine(t, period, movementRange.x), Cosine(t + xyOffset, period, movementRange.y), 0f) * transition;
		}

		private float Sine(float timer, float period, float length)
		{
			return Mathf.Sin(timer % period / period * 2f * (float)Math.PI) * length;
		}

		private float Cosine(float timer, float period, float length)
		{
			return Mathf.Cos(timer % period / period * 2f * (float)Math.PI) * length;
		}

		public void RegisterPosition()
		{
			originPos = transform.position;
		}
	}

	[Header("组件引用")]
	[SerializeField]
	private Transform outDoorGroup;

	[SerializeField]
	private Transform inDoorGroup;

	[SerializeField]
	private Transform hand;

	[SerializeField]
	private SpriteRenderer eye;

	[SerializeField]
	[Header("资源引用")]
	private List<Sprite> eyeList;

	[SerializeField]
	[Header("参数")]
	private Vector3 defaultOutDoorGroupPos = new Vector3(-10.22f, 5.64f, 0f);

	[SerializeField]
	private float transitionDuration = 1f;

	[FormerlySerializedAs("OutdoorBuildings")]
	[Header("表现")]
	public OutdoorBuilding[] outdoorBuildings;

	public VolumeProfile yukariBloom;

	private Camera _overlayCam;

	private Volume _volume;

	private Coroutine _winkCoroutine;

	private bool _hasEntered;

	private float _floatingTimer;

	private float _floatingTransition;

	private float[] _floatingOffsets;

	private CancellationTokenSource _winkCts;

	public void Enter()
	{
		_hasEntered = true;
		_volume = new GameObject("YukariBloom").AddComponent<Volume>();
		_volume.profile = yukariBloom;
		_volume.weight = 1f;
		CameraController.MainVolume.weight = 0f;
		Camera mainCamera = CameraController.MainCamera;
		mainCamera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
		int cullingMask = mainCamera.cullingMask;
		cullingMask &= ~LayerMask.GetMask("Background");
		_overlayCam = CameraController.SplitSceneCameraByLayer("Yukari Camera", cullingMask);
		_floatingTimer = 0f;
		_floatingOffsets = new float[outdoorBuildings.Length];
		for (int i = 0; i < outdoorBuildings.Length; i++)
		{
			_floatingOffsets[i] = UnityEngine.Random.Range(-100, 100);
			outdoorBuildings[i].RegisterPosition();
		}
		inDoorGroup.DOScale(1f, transitionDuration).From(3f).SetAutoKill(autoKillOnCompletion: true);
		outDoorGroup.DOScale(1f, transitionDuration).From(3f).SetAutoKill(autoKillOnCompletion: true);
		outDoorGroup.DORotate(Vector3.zero, transitionDuration).From(new Vector3(0f, 0f, 45f)).SetAutoKill(autoKillOnCompletion: true);
		outDoorGroup.DOLocalMoveX(defaultOutDoorGroupPos.x, transitionDuration).From(-20f).SetRelative()
			.SetAutoKill(autoKillOnCompletion: true);
		DOTween.To(() => 0f, (float t) =>
		{
			_floatingTransition = t;
		}, 1f, transitionDuration).SetAutoKill(autoKillOnCompletion: true);
		SpriteRenderer[] componentsInChildren = inDoorGroup.GetComponentsInChildren<SpriteRenderer>();
		for (int num = 0; num < componentsInChildren.Length; num++)
		{
			componentsInChildren[num].DOColor(Color.white, transitionDuration).From(Color.black);
		}
		componentsInChildren = outDoorGroup.GetComponentsInChildren<SpriteRenderer>();
		for (int num = 0; num < componentsInChildren.Length; num++)
		{
			componentsInChildren[num].DOColor(Color.white, transitionDuration).From(Color.black);
		}
		hand.DORotate(Vector3.zero, transitionDuration).From(new Vector3(0f, 0f, -65f));
		_winkCts = new CancellationTokenSource();
		WinkAsync(transitionDuration, 0.2f, _winkCts.Token).Forget();
	}

	private async UniTask WinkAsync(float delay, float duration, CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			for (int i = 0; i < eyeList.Count; i++)
			{
				if (i == 0)
				{
					await UniTask.Delay(TimeSpan.FromSeconds(delay), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				}
				else
				{
					await UniTask.Delay(TimeSpan.FromSeconds(duration / (float)(eyeList.Count - 1)), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				}
				eye.sprite = eyeList[i];
			}
			for (int i = eyeList.Count - 1; i >= 0; i--)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(duration / (float)(eyeList.Count - 1)), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
				eye.sprite = eyeList[i];
			}
			delay = UnityEngine.Random.Range(4, 7);
		}
	}

	public void Leave()
	{
		_hasEntered = false;
		_floatingTransition = 0f;
		CameraController.DestroySceneSubCamera(_overlayCam);
		_overlayCam = null;
		CameraController.MainCamera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
		CameraController.MainVolume.weight = 1f;
		_volume.weight = 0f;
		UnityEngine.Object.Destroy(_volume.gameObject);
		if (_winkCts != null)
		{
			_winkCts.Cancel();
			_winkCts = null;
		}
		eye.sprite = eyeList[0];
	}

	private void Update()
	{
		if (_hasEntered)
		{
			_floatingTimer += Time.deltaTime;
			for (int i = 0; i < 5; i++)
			{
				outdoorBuildings[i].UpdateTransform(_floatingTimer + _floatingOffsets[i], _floatingTransition);
			}
		}
	}

	private void OnDestroy()
	{
		if (_winkCts != null)
		{
			_winkCts.Cancel();
			_winkCts.Dispose();
		}
	}
}
