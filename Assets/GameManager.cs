using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text timerText;
    public Text resultText;
    public CharaController character;
    public GameObject onemoreButton;

    private float timeLeft = 10f;
    private bool isPlaying = true;

    public AudioSource bgmSource;
    public AudioClip bgmClip;

    void Start()
    {
        if (bgmSource == null)
        {
            bgmSource = GetComponent<AudioSource>(); // 既存の AudioSource を取得
        }

        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.volume = 0.3f;
        bgmSource.Play(); // 🔹 BGM を再生
    }

    void Update()
    {
        if (isPlaying)
        {
            timeLeft -= Time.deltaTime;
            timerText.text = timeLeft.ToString("F1");

            if (timeLeft <= 0)
            {
                EndGame();
            }
        }
    }

    void EndGame()
    {
        isPlaying = false;
        character.SetGameOver();

        // 結果表示
        resultText.text = $"{character.ClickCount}回撫でたよ\n{character.GetResultMessage()}";
        resultText.gameObject.SetActive(true);

        // onemore.png を表示
        onemoreButton.SetActive(true);
    }

    public void RestartGame()
    {
        // 初期化
        timeLeft = 10f;
        character.ResetCharacter();
        resultText.gameObject.SetActive(false);
        onemoreButton.SetActive(false);
        isPlaying = true;
    }
}
