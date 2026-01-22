using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ScoreTrigger : MonoBehaviour {
	public static ScoreTrigger Instance;
	public Collider[] colliders;

	public GameObject FeedbackCollider;

    public void Start()
    {
		Instance = this;
    }
    private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			//score
			LevelController.instance.SetScore();
			SetColliders(false);
			GameObject gameObject = 
				Instantiate(FeedbackCollider, colliders[0].transform.position, Quaternion.Euler(90,90,0), colliders[0].transform);
			Destroy(gameObject, 5f);
			AudioController.Instance.PlaySFXAudio("Score");
			colliders[0].transform.DOPunchScale(new Vector3(colliders[0].transform.localScale.x * 1.02f,
				colliders[0].transform.localScale.y * 1.02f,
				colliders[0].transform.localScale.z * 1.02f), 2f);
			AudioController.Instance.PlaySFXAudio("Impact");
		}
	}

	public void SetColliders(bool state)
	{
		for (int i = 0; i < colliders.Length; i++)
		{
			colliders[i].enabled = state;
		}
	}
}
