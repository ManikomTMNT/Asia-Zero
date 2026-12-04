using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AntithisCutsceneE : MonoBehaviour {

	// parent should be some npc
	[SerializeField] GameObject TNPC;
	// Use this for initialization
	void Start () {

	}

	// Update is called once per frame
	void Update () {

	}

	public void OutroCutscene() {
		StartCoroutine (IOutroCutscene ());
	}

	IEnumerator IOutroCutscene() {
		GameObject.FindGameObjectWithTag ("Player").GetComponent<PlayerMovement> ().can_move = false;

		yield return new WaitForSeconds (1f);

		yield return StartCoroutine(TNPC.GetComponent<NPC> ().IAction ());
		GameObject.FindGameObjectWithTag("Canv").transform.Find("Fader").GetComponent<Fader>().FadeToRoom("Ending");
	}
}
