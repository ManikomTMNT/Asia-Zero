using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OneShotAnim : MonoBehaviour {

	Animator anim;
	public string an;

	void Start()
	{
		anim = GetComponent<Animator>();
		anim.Play(an);
	}
}
