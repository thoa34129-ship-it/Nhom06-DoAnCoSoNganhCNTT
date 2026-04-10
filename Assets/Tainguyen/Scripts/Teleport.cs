using UnityEngine;
using System.Collections; 

public class Teleport : MonoBehaviour
{
    [Header("Điểm đến (Kéo vị trí muốn tới vào đây)")]
    public Transform diemDen;

   
    private static bool dangDichChuyen = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("Player") && !dangDichChuyen)
        {
            if (diemDen != null)
            {
                StartCoroutine(ThucHienDichChuyen(collision.transform));
            }
            else
            {
                Debug.LogWarning("Chưa kéo Điểm Đến vào cửa kìa!");
            }
        }
    }

    private IEnumerator ThucHienDichChuyen(Transform player)
    {
       
        dangDichChuyen = true;

        player.position = diemDen.position;

        
        yield return new WaitForSeconds(0.5f);

      
        dangDichChuyen = false;
    }
}