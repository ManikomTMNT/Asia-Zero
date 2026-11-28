using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialBulletEnemy : BaseEnemy {


	float bullet_delay  = 0;
	[SerializeField] GameObject bullet_prefab;	

	void Update() {
		bullet_delay--;
		if (bullet_delay <= 0) {
			bullet_delay = 5;
			GameObject bull = Instantiate (bullet_prefab);
			bull.transform.position = transform.position;

			bull.GetComponent<Bullet> ().dir = new Vector2 ((Random.value*2)-1, (Random.value*2)-1);
		}
	}
}
