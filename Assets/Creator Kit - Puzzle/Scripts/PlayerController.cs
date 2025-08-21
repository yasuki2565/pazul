using UnityEngine;

using System.Collections;

public class PlayerController : MonoBehaviour

{

    [Header("移動設定")]

    public float moveSpeed = 5f;         // X軸自動移動速度

    private bool isAutoMoving = false;

    [Header("ジャンプ設定")]

    public float jumpForce = 5f;         // スペースジャンプ力

    private bool canJump = false;

    private Rigidbody rb;

    void Start()

    {

        rb = GetComponent<Rigidbody>();

    }

    void Update()

    {

        // 効果時間中のみSでストップ

        if (isAutoMoving && Input.GetKey(KeyCode.S))

        {

            rb.velocity = Vector3.zero;

            return;

        }

        // X軸方向に自動移動

        if (isAutoMoving)

        {

            Vector3 velocity = new Vector3(moveSpeed, rb.velocity.y, rb.velocity.z);

            rb.velocity = velocity;

        }

        // スペースジャンプ

        if (canJump && Input.GetKeyDown(KeyCode.Space))

        {

            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);

        }

    }

    // 外部から自動移動とジャンプ有効化

    public void EnableAutoMoveAndJump(float duration)

    {

        StartCoroutine(EffectDuration(duration));

    }

    private IEnumerator EffectDuration(float duration)

    {

        isAutoMoving = true;

        canJump = true;

        yield return new WaitForSeconds(duration);

        isAutoMoving = false;

        canJump = false;

    }

    // リスポーン時に呼ぶメソッド

    public void ResetEffects()

    {

        StopAllCoroutines();      // 効果中のCoroutineを止める

        isAutoMoving = false;

        canJump = false;

    }

}
