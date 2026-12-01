using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntermissionAliceCutscene : MonoBehaviour {
	public GameObject doorico;

	// parent should be some npc

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}

	public void IntroCutscene() {
		StartCoroutine (IIntroCutscene ());
	}

	IEnumerator IIntroCutscene() {
		GameObject.FindGameObjectWithTag ("Player").GetComponent<PlayerMovement> ().can_move = false;
		doorico.SetActive (true);

		yield return new WaitForSeconds (1f);

		yield return StartCoroutine(GetComponentInParent<NPC> ().IAction ());

		GameObject.FindGameObjectWithTag ("Player").GetComponent<PlayerMovement> ().can_move = true;
	}
}
