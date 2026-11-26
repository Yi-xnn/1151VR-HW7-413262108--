using UnityEngine;

// 產生器 (Factory)：每隔一定時間，在畫面上方的隨機位置 (左→右) 產生錢幣
public class CoinFactory : MonoBehaviour
{
    [Header("錢幣 Prefab")]
    public GameObject goldPrefab;    // 金幣 1000 元
    public GameObject silverPrefab;  // 銀幣 100 元
    public GameObject copperPrefab;  // 銅幣 10 元

    [Header("可調整參數")]
    public float interval = 0.8f;    // Interval：產生間隔 (秒)
    public float speed = 3f;         // Speed：掉落速度 (每秒)
    [Range(0, 1)] public float goldRate = 0.1f;    // Rate：金幣機率
    [Range(0, 1)] public float silverRate = 0.3f;  // Rate：銀幣機率 (其餘為銅幣)

    [Header("難度漸增")]
    public float speedUpPerSecond = 0.03f; // 每秒增加的掉落速度
    public float maxSpeed = 6f;

    [Header("產生位置")]
    public float spawnY = 10.5f;
    public float minX = -8f;
    public float maxX = 8f;

    float delta = 0;
    float currentSpeed;

    void Start()
    {
        this.currentSpeed = this.speed;
    }

    public void SetParameter(float interval, float speed, float goldRate, float silverRate)
    {
        this.interval = interval;
        this.speed = this.currentSpeed = speed;
        this.goldRate = goldRate;
        this.silverRate = silverRate;
    }

    void Update()
    {
        this.currentSpeed = Mathf.Min(this.maxSpeed, this.currentSpeed + this.speedUpPerSecond * Time.deltaTime);

        this.delta += Time.deltaTime;
        if (this.delta > this.interval)
        {
            this.delta = 0;

            // 依機率決定要產生哪一種錢幣
            float dice = Random.value;
            GameObject prefab;
            if (dice < this.goldRate) prefab = this.goldPrefab;
            else if (dice < this.goldRate + this.silverRate) prefab = this.silverPrefab;
            else prefab = this.copperPrefab;

            float x = Random.Range(this.minX, this.maxX); // 畫面由左至右隨機位置
            GameObject coin = Instantiate(prefab, new Vector3(x, this.spawnY, 0), prefab.transform.rotation);
            coin.GetComponent<CoinController>().dropSpeed = this.currentSpeed;
        }
    }
}
