using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Error : MonoBehaviour {

	public GameObject ErrorFeedback;
	private void OnTriggerEnter(Collider other)
	{
		Ball ball = other.GetComponent<Ball>();
		if(ball != null && LevelController.instance.scoreInRow<=1)
		{
			LevelController.instance.GameOver();
		
			ball.transform.position = new Vector3(ball.transform.position.x, transform.position.y + 0.5f, ball.transform.position.z);
			AudioController.Instance.PlaySFXAudio("Die");
			ball.GameOver();
			ErrorFeedback.transform.position = ball.transform.position;
			ball.gameObject.SetActive(false);
			ErrorFeedback.SetActive(true);
        }
        else if(ball != null && LevelController.instance.scoreInRow > 1)
        {
			print(transform.parent.parent.name);
			Ball.Instance.PlataformDestroyEvent(transform.parent.parent);
        }

	}
}
