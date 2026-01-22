using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;
public class LevelController : MonoBehaviour {

	public static LevelController instance;

	public GameObject PlayerPanel;
	public Color GameOverColor;
	public GameObject RestartButton, ScoreText, BestScoreText;
	public TextMeshProUGUI scoreText;
	public TextMeshProUGUI scoreTextGameOver;
	public TextMeshProUGUI BestScore;

	public GameObject gameOverPanel;
	public bool gameOver;

	private int score;

	public int scoreInRow;
	private int bestScore;
	private void Awake()
	{
		Screen.orientation = ScreenOrientation.Portrait;
		Screen.autorotateToLandscapeLeft = false;
		Screen.autorotateToLandscapeRight = false;
		Screen.autorotateToPortraitUpsideDown = false;
		Screen.autorotateToPortrait = true;
		bestScore = PlayerPrefs.GetInt("Score", 0);
		instance = this;
	}
	

	public void SetScore()
	{
		scoreInRow++;
		score++;
		if(scoreText != null)
			scoreText.text = score.ToString();
	}

	public void GameOver()
	{
		if (PlayerPanel != null)
			PlayerPanel.SetActive(false);
		if(gameOverPanel != null)
			gameOverPanel.SetActive(true);
		if (score > bestScore)
        {
			bestScore = score;
			PlayerPrefs.SetInt("Score", bestScore);
		}

		BestScore.text = bestScore.ToString();
		scoreTextGameOver.text = score.ToString();

		gameOver = true;
		TweenEffect();
	}
	public void TweenEffect()
    {
		gameOverPanel.GetComponent<Image>().DOColor(GameOverColor, 0.5f).OnComplete(() =>
		{
			BestScoreText.transform.DOLocalMoveX(150, 0.5f).OnComplete(() =>
			{
				BestScoreText.transform.DOPunchScale(new Vector3(BestScoreText.transform.localScale.x * 0.2f,
					BestScoreText.transform.localScale.y * 0.2f,
					BestScoreText.transform.localScale.x * 0.2f), 0.5f);
				ScoreText.transform.DOLocalMoveX(150, 0.5f).OnComplete(() =>
				{
					ScoreText.transform.DOPunchScale(new Vector3(ScoreText.transform.localScale.x * 0.2f,
					ScoreText.transform.localScale.y * 0.2f,
					ScoreText.transform.localScale.x * 0.2f), 0.5f);
					RestartButton.transform.DOLocalMoveX(0, 0.5f).OnComplete(() =>
					{
						RestartButton.transform.DOPunchScale(new Vector3(RestartButton.transform.localScale.x * 0.2f,
							RestartButton.transform.localScale.y * 0.2f,
							RestartButton.transform.localScale.x * 0.2f), 0.5f);
					});
				});
			});
		});

	}
	public void ReloadScene()
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}
}
