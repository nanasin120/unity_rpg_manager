using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 1f;
    public LayerMask interactLayer;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.up, interactDistance, interactLayer);
            if(hit.collider != null)
            {

                IInteractable interactable = hit.collider.GetComponent<IInteractable>();
                if(interactable != null)
                {
                    Debug.Log(hit.collider.name + "를 선택했습니다.");
                    interactable.Interact();
                }
            }
        }
    }

    // 시각화용 (에디터에서 범위 확인)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactDistance);
    }
}
