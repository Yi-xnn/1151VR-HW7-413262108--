using UnityEngine;
using UnityEngine.InputSystem; // 新版 Input System

// 3D 角色 (小雞)：用鍵盤 ← → 或 A D 左右移動
// 接住錢幣時：播放音效、特效、跳一下，並通知導演加分
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    public float moveSpeed = 9f;       // 最高速度
    public float acceleration = 45f;   // 加速度 (讓移動比較滑順)
    public float limitX = 8.5f;        // 左右移動範圍

    [Header("碰撞")]
    public float catchRadius = 0.85f;                    // 角色的碰撞半徑 (r2)
    public Vector3 catchOffset = new Vector3(0, 0.9f, 0); // 碰撞中心 (身體中間)

    [Header("外觀 / 效果")]
    public Transform model;              // 要做動畫的模型 (子物件)
    public GameObject catchEffectPrefab; // 接到錢幣的粒子特效

    [Header("音效")]
    public AudioClip coinSE;  // 銀幣、銅幣
    public AudioClip goldSE;  // 金幣

    GameDirector director;
    AudioSource aud;
    float velocity;
    float bobTime;
    float hopTimer;
    int result; // 0 = 遊戲中, 1 = 成功, -1 = 失敗
    Vector3 modelPos, modelScale;

    const float HopDuration = 0.25f;

    public Vector3 CatchCenter => transform.position + catchOffset;

    void Awake()
    {
        this.aud = GetComponent<AudioSource>();
        this.director = FindAnyObjectByType<GameDirector>();
        if (this.model != null)
        {
            this.modelPos = this.model.localPosition;
            this.modelScale = this.model.localScale;
        }
    }

    void Update()
    {
        float input = 0;
        if (!this.director.IsGameOver && Keyboard.current != null)
        {
            var kb = Keyboard.current;
            if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) input -= 1;
            if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) input += 1;
        }

        // 平滑加速 / 減速
        this.velocity = Mathf.MoveTowards(this.velocity, input * this.moveSpeed, this.acceleration * Time.deltaTime);

        Vector3 p = transform.position;
        p.x += this.velocity * Time.deltaTime;
        if (Mathf.Abs(p.x) > this.limitX)
        {
            p.x = Mathf.Clamp(p.x, -this.limitX, this.limitX);
            this.velocity = 0;
        }
        transform.position = p;

        Animate();
    }

    // 可愛的小動畫：走路彈跳、左右傾斜、接到錢幣跳一下
    void Animate()
    {
        if (this.model == null) return;

        float speed01 = Mathf.Abs(this.velocity) / this.moveSpeed;
        this.bobTime += Time.deltaTime * Mathf.Lerp(4f, 14f, speed01);
        float bob = Mathf.Abs(Mathf.Sin(this.bobTime)) * Mathf.Lerp(0.04f, 0.15f, speed01);

        this.hopTimer = Mathf.Max(0, this.hopTimer - Time.deltaTime);
        float hop = Mathf.Sin(this.hopTimer / HopDuration * Mathf.PI) * 0.35f;

        float squash = Mathf.Sin(this.bobTime * 2f) * 0.04f;
        if (this.result == 1) // 成功：一直開心地跳
        {
            hop = Mathf.Abs(Mathf.Sin(Time.time * 8f)) * 0.5f;
        }
        else if (this.result == -1) // 失敗：垂頭喪氣
        {
            squash = 0.12f;
            bob = 0;
        }

        this.model.localPosition = this.modelPos + Vector3.up * (bob + hop);
        this.model.localScale = new Vector3(
            this.modelScale.x * (1 + squash),
            this.modelScale.y * (1 - squash),
            this.modelScale.z * (1 + squash));
        float t = this.velocity / this.moveSpeed;
        this.model.localRotation = Quaternion.Euler(0, -t * 25f, -t * 10f);
    }

    // 被錢幣呼叫：角色接住錢幣 → 播放音效 / 特效 → 通知導演更新分數
    public void CatchCoin(CoinController coin)
    {
        this.aud.PlayOneShot(coin.value >= 1000 ? this.goldSE : this.coinSE);
        this.hopTimer = HopDuration;

        Vector3 pos = coin.transform.position;
        if (this.catchEffectPrefab != null)
        {
            GameObject fx = Instantiate(this.catchEffectPrefab, pos, Quaternion.identity);
            var main = fx.GetComponent<ParticleSystem>().main;
            main.startColor = coin.effectColor;
            Destroy(fx, 1.5f);
        }
        FloatingText.Create("+" + coin.value, pos + new Vector3(0, 0.5f, -0.5f), coin.effectColor);

        this.director.AddMoney(coin.value);
    }

    // 導演在遊戲結束時呼叫
    public void ShowResult(bool success)
    {
        this.result = success ? 1 : -1;
    }
}
