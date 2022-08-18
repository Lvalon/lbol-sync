using UnityEngine;

namespace LBoL.Presentation.Bullet;

public class ParticalRotator : MonoBehaviour
{
	public bool isXy = true;

	public float speed = 500f;

	public float speedIncre;

	private void Update()
	{
		speed += speedIncre;
		if (isXy)
		{
			transform.Rotate(new Vector3(0f, 0f, speed) * Time.deltaTime);
		}
		else
		{
			transform.Rotate(new Vector3(speed, 0f, 0f) * Time.deltaTime);
		}
	}
}
