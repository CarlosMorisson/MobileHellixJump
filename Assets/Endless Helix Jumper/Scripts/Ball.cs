using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Ball : MonoBehaviour {
	public static Ball Instance;
	[Header("Layer Mask")]
	public LayerMask ground;

	[Header("Impactos")]
	public GameObject FeedbackImpact;
	public GameObject DestroyPlataformImpact;

	[Header("Transform Parent")]
	public Transform Parent;

	private const float jumpForce = 10;

	private Rigidbody rb;

	private void Awake()
	{
		Instance = this;
		rb = GetComponent<Rigidbody>();
	}

	

	private void OnTriggerEnter(Collider other)
	{
		if (LevelController.instance.gameOver)
			return;

		if (((1 << other.gameObject.layer) & ground) == 0)
		{
			return;
		}
		int random = Random.Range(0, 3);
		AudioController.Instance.PlaySFXAudio("Bounce"+random);

		rb.linearVelocity = Vector3.zero;
		rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
		MeshTrailEmitter.Instance.SetMaxValue();

		GameObject Feedback = Instantiate(FeedbackImpact, transform.position,transform.rotation, other.transform);
		Destroy(Feedback, 2f);
		if (LevelController.instance.scoreInRow > 1)
        {
			PlataformDestroyEvent(other.transform.parent);
		}
		LevelController.instance.scoreInRow = 0;
	}
	public void PlataformDestroyEvent(Transform transformEvent)
    {
	
		GameObject DestroyFeedback = Instantiate(DestroyPlataformImpact, transform.position, transform.rotation, transformEvent.transform);
		Destroy(DestroyFeedback, 2f);    
		Vector3 transformVector = transformEvent.localScale;
		AudioController.Instance.PlaySFXAudio("Break");
		transformEvent.transform.DOPunchScale(new Vector3(transformEvent.transform.localScale.x * 1.02f,
			transformEvent.transform.localScale.y * 1.02f,
			transformEvent.transform.localScale.z * 1.02f), 0.1f).OnComplete(()=>{
				transformEvent.transform.DOScale(Vector3.zero, 0.2f).OnComplete(() =>
				{
					GameObject gameObject =
						Instantiate(ScoreTrigger.Instance.FeedbackCollider, transformEvent.transform.position, Quaternion.Euler(90, 90, 0), transformEvent.transform); ;
					Destroy(gameObject, 5f);
					transformEvent.transform.DOScale(transformVector, 2f);
					AudioController.Instance.PlaySFXAudio("Impact");
				});
			});
	}
	public void GameOver()
	{
		rb.linearVelocity = Vector3.zero;
		rb.useGravity = false;
	}

}
