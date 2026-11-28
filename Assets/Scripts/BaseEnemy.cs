using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class BaseEnemy : MonoBehaviour {

	float hp = 5;

	//float bullet_delay  = 0;

	//[SerializeField] GameObject bullet_prefab;

	SpriteRenderer sprite;
	Color original_color;

	void Start() {
		sprite = GetComponent<SpriteRenderer>();
		original_color = sprite.color;
	}

	public void Damage(float _hp) {
		hp -= _hp;

		StartCoroutine(Flash());

		if (hp <= 0) {
			Destroy(gameObject);
		}
	}

	IEnumerator Flash() {
		sprite.color = Color.gray;

		yield return new WaitForSeconds(0.1f);

		sprite.color = original_color;
	}
}
