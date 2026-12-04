using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Fader : MonoBehaviour {

	Animator anim;
	bool willRoom = false;
	string rm;

	void Awake() {
		anim = GetComponent<Animator> ();
		GetComponent<UnityEngine.UI.Image> ().enabled = false;
	}

	public void FadeToRoom(string rom) {
		willRoom = true;
		rm = rom;
		GetComponent<UnityEngine.UI.Image> ().enabled = true;
		StartCoroutine(IRoomFade());
	}

	public void FadeIn() {
		GetComponent<UnityEngine.UI.Image> ().enabled = true;
		StartCoroutine(IFadeIn());
	}

	IEnumerator IFadeIn() {
		anim.Play ("FaderFadeIn");
		yield return new WaitForSeconds (20f / 60f);
		GetComponent<UnityEngine.UI.Image> ().enabled = false;
	}

	IEnumerator IRoomFade() {
		anim.Play ("FaderFadeOut");
		yield return new WaitForSeconds (20f / 60f);
		SceneManager.sceneLoaded += OnSceneLoaded;
		SceneManager.LoadScene(rm);
	}

	void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		GameObject spawn = GameObject.FindGameObjectWithTag ("Canv").transform.Find ("Fader").gameObject;

		if (spawn != null) {
			spawn.GetComponent<Fader> ().FadeIn ();
		}

		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
}
