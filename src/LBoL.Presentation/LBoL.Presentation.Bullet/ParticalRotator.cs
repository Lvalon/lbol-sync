using UnityEngine;

namespace LBoL.Presentation.Bullet;

public class ParticalRotator : MonoBehaviour
{
	public float speed = 500f;

	public float speedIncre;

	public float speedByMove;

	private Vector3 _lastLocate;

	private void Awake()
	{
		_lastLocate = transform.position;
	}

	private void Update()
	{
		speed += speedIncre;
		if (speedByMove == 0f)
		{
			transform.Rotate(new Vector3(0f, 0f, speed * Time.deltaTime));
			return;
		}
		Vector3 position = transform.position;
		float num = Vector3.Distance(position, _lastLocate);
		_lastLocate = position;
		transform.Rotate(new Vector3(0f, 0f, speed * Time.deltaTime + num * speedByMove));
	}
}
