using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGoToYOnHit : MonoBehaviour {
	public float y_goto;
	private void OnTriggerEnter2D(Collider2D other)	{
		if (other.CompareTag("Player"))
		{
			GameObject.FindGameObjectWithTag ("Player").transform.position = new Vector2 (GameObject.FindGameObjectWithTag ("Player").transform.position.x, y_goto);
			GameObject.FindGameObjectWithTag ("Player").GetComponent<Rigidbody2D> ().velocity = new Vector2 (GameObject.FindGameObjectWithTag ("Player").GetComponent<Rigidbody2D> ().velocity.x, 0);
		}
	}
}
