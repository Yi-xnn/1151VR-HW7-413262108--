using UnityEngine;

// 背景的雲慢慢往右飄，飄出畫面後從左邊回來
public class CloudMover : MonoBehaviour
{
    public float speed = 0.5f;
    public float minX = -36f;
    public float maxX = 36f;

    void Update()
    {
        transform.Translate(this.speed * Time.deltaTime, 0, 0, Space.World);
        if (transform.position.x > this.maxX)
        {
            Vector3 p = transform.position;
            p.x = this.minX;
            transform.position = p;
        }
    }
}
