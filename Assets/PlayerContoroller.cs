using UnityEngine;

public class PlayerContoroller : MonoBehaviour
{
    public float forwardSpeed = 3f; // 右方向の速度
    public float jetForce = 8f; // 上方向への推進力
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // 常に右方向に移動し続ける
        rb.velocity = new Vector2(forwardSpeed, rb.velocity.y);

        // 左クリック押しっぱなしで上方向に力を加える
        if (Input.GetMouseButton(0))
        {
            rb.AddForce(Vector2.up * jetForce);
        }
    }

    // 障害物に当たった時の処理
    private void OCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("toge"))
        {
            Debug.Log("Game Over!");
            // ここにゲームオーバー処理を追加
            Time.timeScale = 0; // 一時停止する処理
        }
    }
}
