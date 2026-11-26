using UnityEngine;

// 接到錢幣時飄出來的 "+1000" 文字
public class FloatingText : MonoBehaviour
{
    public float riseSpeed = 1.8f;
    public float lifeTime = 0.8f;

    TextMesh textMesh;
    Color color;
    float t;

    public static void Create(string text, Vector3 position, Color color)
    {
        var go = new GameObject("FloatingText");
        go.transform.position = position;
        var tm = go.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tm.font = font;
        tm.text = text;
        tm.fontSize = 64;
        tm.characterSize = 0.06f;
        tm.fontStyle = FontStyle.Bold;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = color;
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        var ft = go.AddComponent<FloatingText>();
        ft.textMesh = tm;
        ft.color = color;
    }

    void Update()
    {
        this.t += Time.deltaTime;
        transform.Translate(0, this.riseSpeed * Time.deltaTime, 0);
        Color c = this.color;
        c.a = 1 - this.t / this.lifeTime;
        this.textMesh.color = c;
        if (this.t >= this.lifeTime) Destroy(gameObject);
    }
}
