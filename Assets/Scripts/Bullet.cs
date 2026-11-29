using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
	public float speed = 2f;
	public float lifeTime = 3f;
	public int damage = 1;
	public Vector2 dir = new Vector2(1, 0);
	public float acc = 0f;
	public float rotato = 0f;
	public bool flipY = false;
	public float angulo = 0f;
	float angle = 0;

	Rigidbody2D rb;

	void Start()
	{
		rb = GetComponent<Rigidbody2D>();
		rb.velocity = dir * speed;

		angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
		transform.rotation = Quaternion.Euler(0, 0, angle-90);

		Destroy(gameObject, lifeTime);

		GetComponent<SpriteRenderer> ().flipY = flipY;
	}

	void Update() {
		speed += acc;

		if (angulo != 0f) {
			angle += angulo;

			float radian = angle * Mathf.Deg2Rad;

			dir = new Vector2(
				Mathf.Cos(radian),
				Mathf.Sin(radian)
			);
		}

		rb.velocity = dir * speed;

		transform.rotation = Quaternion.Euler(0, 0, angle - 90);

		if (rotato != 0f) {
			transform.Rotate(0, 0, rotato);
		}
	}

	void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("PlayerBullBox")) {
			other.GetComponentInParent<PlayerMovement>().GetHit(damage);
			Destroy(gameObject);
		}
	}
}
