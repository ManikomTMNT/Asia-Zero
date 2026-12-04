using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
	public Sprite[] slides;
	public Image slideImage;

	int index = 0;

	void Start()
	{
		ShowSlide();
	}

	public void NextSlide()	{
		index++;

		if (index >= slides.Length)
		{
			SceneManager.LoadScene("Menu");
			return;
		}

		ShowSlide();
	}

	void Update()
	{
		if (Input.GetButtonDown("Confirm")) {
			NextSlide();
		}
	}

	void ShowSlide()
	{
		slideImage.sprite = slides[index];
	}
}
