using UnityEngine;

public class AutoMoveZone : MonoBehaviour

{

    public float effectDuration = 3f;      // 効果時間

    public string playerTag = "Player";    // プレイヤータグ

    private void OnTriggerEnter(Collider other)

    {

        if (other.CompareTag(playerTag))

        {

            PlayerController pc = other.GetComponent<PlayerController>();

            if (pc != null)

            {

                pc.EnableAutoMoveAndJump(effectDuration);

            }

        }

    }

}
