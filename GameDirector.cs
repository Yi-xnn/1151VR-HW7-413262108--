using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 導演：更新 UI、接收角色通知更新分數、判斷成功 / 失敗、時間結束後停止遊戲
[RequireComponent(typeof(AudioSource))]
public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public Text moneyText;      // 持有金錢 Money
    public Text timerText;      // 倒數時間 Timer
    public Text goalText;       // 目標金額
    public Image goalFill;      // 目標進度條
    public GameObject resultPanel;
    public Text resultText;     // SUCCESS / FAILED
    public Text resultDetail;

    [Header("遊戲設定")]
    public float timeLimit = 60f;    // 遊戲時間 (秒)
    public int targetMoney = 5000;   // 成功條件：達到這個金額就成功

    [Header("音效")]
    public AudioClip winSE;
    public AudioClip loseSE;

    public bool IsGameOver { get; private set; }

    int money = 0;
    float time;
    float moneyPunch;
    CoinFactory factory;
    PlayerController player;
    AudioSource aud;

    void Start()
    {
        this.time = this.timeLimit;
        this.factory = FindAnyObjectByType<CoinFactory>();
        this.player = FindAnyObjectByType<PlayerController>();
        this.aud = GetComponent<AudioSource>();
        if (this.resultPanel != null) this.resultPanel.SetActive(false);
        UpdateUI();
    }

    // 角色接住錢幣時呼叫
    public void AddMoney(int value)
    {
        if (IsGameOver) return;
        this.money += value;
        this.moneyPunch = 1;
        if (this.money >= this.targetMoney)
        {
            EndGame(true); // 達到目標 → 成功
        }
        UpdateUI();
    }

    void Update()
    {
        if (IsGameOver)
        {
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) Restart();
            return;
        }

        this.time -= Time.deltaTime;
        if (this.time <= 0)
        {
            this.time = 0;
            EndGame(this.money >= this.targetMoney); // 時間到還沒達到 → 失敗
        }
        UpdateUI();

        // 加分時金錢文字彈一下
        if (this.moneyText != null)
        {
            this.moneyPunch = Mathf.MoveTowards(this.moneyPunch, 0, Time.deltaTime * 4f);
            this.moneyText.transform.localScale = Vector3.one * (1 + 0.25f * this.moneyPunch);
        }
    }

    void EndGame(bool success)
    {
        if (IsGameOver) return;
        IsGameOver = true;

        // 停止產生錢幣並清除畫面上的錢幣
        if (this.factory != null) this.factory.enabled = false;
        foreach (CoinController c in FindObjectsByType<CoinController>())
        {
            Destroy(c.gameObject);
        }

        if (this.player != null) this.player.ShowResult(success);
        this.aud.PlayOneShot(success ? this.winSE : this.loseSE);

        if (this.resultPanel != null)
        {
            this.resultPanel.SetActive(true);
            this.resultText.text = success ? "SUCCESS!" : "FAILED...";
            this.resultText.color = success ? new Color(1f, 0.78f, 0.1f) : new Color(0.55f, 0.6f, 0.75f);
            this.resultDetail.text = "Money  $" + this.money + "  /  Goal  $" + this.targetMoney +
                                     "\nPress R or click Restart";
        }
    }

    // 重新開始 (Restart 按鈕也會呼叫)
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void UpdateUI()
    {
        if (this.moneyText != null) this.moneyText.text = "$ " + this.money;
        if (this.timerText != null)
        {
            this.timerText.text = "Time  " + this.time.ToString("F1");
            this.timerText.color = this.time <= 10 ? new Color(1f, 0.35f, 0.3f) : Color.white;
        }
        if (this.goalText != null) this.goalText.text = "Goal  $" + this.targetMoney;
        if (this.goalFill != null) this.goalFill.fillAmount = Mathf.Clamp01((float)this.money / this.targetMoney);
    }
}
