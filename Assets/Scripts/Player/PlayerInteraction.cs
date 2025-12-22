using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 1f;
    public LayerMask interactLayer;

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)) CheckInteract();
    }

    void CheckInteract()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, PlayerManager.instance.moveDirection, interactDistance, interactLayer);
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

    // 시각화용 (에디터에서 범위 확인)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactDistance);

        if (PlayerManager.instance != null && PlayerManager.instance.moveDirection != Vector2.zero)
        {
            // Raycast가 나갈 끝 지점 계산
            Vector3 startPoint = transform.position;
            // Raycast 방향 벡터를 interactDistance만큼 늘립니다.
            Vector3 endPoint = startPoint + (Vector3)PlayerManager.instance.moveDirection.normalized * interactDistance; 

            // 2. Raycast 선 시각화
            Gizmos.color = Color.red; // 색상을 빨간색으로 설정
            Gizmos.DrawLine(startPoint, endPoint); // 시작점에서 끝점까지 선을 그립니다.
        }
        else
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.right * interactDistance * 0.1f);
        }
    }
}
