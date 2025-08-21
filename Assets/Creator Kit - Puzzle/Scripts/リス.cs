using System.Collections;

using UnityEngine;

public class PlayerRespawn3D : MonoBehaviour

{

    private Vector3 startPosition;

    private Rigidbody rb;

    [Header("リスポーン設定")]

    public float respawnDelay = 1f;     // リスポーンまでの待機時間

    public float fallThreshold = -10f;  // この高さ以下で落下リスポーン

    void Start()

    {

        startPosition = transform.position;  // 初期位置をリスポーン位置に

        rb = GetComponent<Rigidbody>();

    }

    void Update()

    {

        // 落下チェック

        if (transform.position.y < fallThreshold)

        {

            StartCoroutine(RespawnAfterDelay());

        }

    }

    void OnTriggerEnter(Collider other)

    {

        // 床（DeathZone）に触れたらリスポーン

        if (other.CompareTag("DeathZone"))

        {

            StartCoroutine(RespawnAfterDelay());

        }

    }

    IEnumerator RespawnAfterDelay()

    {

        rb.isKinematic = true;         // 一時停止

        rb.velocity = Vector3.zero;    // 動きを止める

        yield return new WaitForSeconds(respawnDelay); // 待機

        transform.position = startPosition;

        rb.isKinematic = false;        // 物理再開

        // ★ PlayerController の効果リセットを追加

        PlayerController pc = GetComponent<PlayerController>();

        if (pc != null)

        {

            pc.ResetEffects();

        }

    }

}
