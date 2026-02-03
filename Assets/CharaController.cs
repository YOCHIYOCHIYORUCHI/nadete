using UnityEngine;
using UnityEngine.UI;

public class CharaController : MonoBehaviour
{
    public SpriteRenderer characterImage;
    public Sprite chara1;
    public Sprite chara2;
    public Sprite chara3;
    public Sprite chara4;
    public Sprite chara5;

    public Text clickCountText;
    private int clickCount = 0;
    private bool isGameOver = false;

    public AudioSource audioSource;
    public AudioClip nadeSound;

    void Start()
    {
        UpdateCharacterImage();
        UpdateClickCountUI();
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        if (isGameOver) return;

        clickCount++;
        UpdateClickCountUI();
        UpdateCharacterImage();

        audioSource.PlayOneShot(nadeSound, 0.3f);
    }

    void UpdateClickCountUI()
    {
        clickCountText.text = clickCount + "なでなで";
    }

    void UpdateCharacterImage()
    {
        if (clickCount < 20) characterImage.sprite = chara1;
        else if (clickCount < 40) characterImage.sprite = chara2;
        else if (clickCount < 60) characterImage.sprite = chara3;
        else if (clickCount < 80) characterImage.sprite = chara4;
        else characterImage.sprite = chara5;
    }

    public void SetGameOver()
    {
        isGameOver = true;
    }

    public int ClickCount
    {
        get { return clickCount; }
    }

    public string GetResultMessage()
    {
        if (clickCount < 20) return "かなしいよ…";
        else if (clickCount < 40) return "たりない…";
        else if (clickCount < 60) return "へへ…";
        else if (clickCount < 80) return "うれしい…";
        else return "だいすき…";
    }

    public void ResetCharacter()
    {
        clickCount = 0; // クリック回数をリセット
        isGameOver = false; // ゲーム終了フラグを解除
        UpdateClickCountUI(); // UI を更新
        UpdateCharacterImage(); // 画像を初期化
    }


}
