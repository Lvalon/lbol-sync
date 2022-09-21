using DG.Tweening;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class CubicBezierMoving : MonoBehaviour
{
	private Vector3 _startPoint;

	private Vector3 _cubicPoint;

	private Transform _targetTransform;

	private bool _init;

	private bool _needSToP;

	private float _curTime;

	private float _totalDuration;

	private Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		if (_needSToP)
		{
			p2 = CameraController.ScenePositionToWorldPositionInUI(p2);
		}
		float num = 1f - t;
		float num2 = t * t;
		return num * num * p0 + 2f * num * t * p1 + num2 * p2;
	}

	public void Init(float totalTime, Vector3 cubic, Transform target, bool stp)
	{
		_totalDuration = totalTime;
		_startPoint = gameObject.transform.position;
		_targetTransform = target;
		_cubicPoint = cubic;
		_init = true;
		_needSToP = stp;
	}

	private void Update()
	{
		if (_init)
		{
			float t = _curTime / _totalDuration;
			Vector3 position = CalculateCubicBezierPoint(t, _startPoint, _cubicPoint, _targetTransform.position);
			gameObject.transform.position = position;
			_curTime += Time.deltaTime;
			if (_curTime > _totalDuration * 0.97f)
			{
				DestroySelf();
			}
		}
	}

	private void DestroySelf()
	{
		GetComponent<CanvasGroup>().DOFade(0f, 0.5f).From(1f).SetUpdate(isIndependentUpdate: true);
		Object.Destroy(gameObject, 2f);
		_init = false;
	}
}
