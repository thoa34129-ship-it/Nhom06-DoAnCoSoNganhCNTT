using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    [Header("Loại Đồ Vật")]
    [Tooltip("Đánh dấu tích vào đây NẾU vật này là CHÌA KHÓA")]
    public bool laChiaKhoa = false;
    [Tooltip("Đánh dấu tích vào đây NẾU vật này là LOCKPICK")]
    public bool laLockpick = false;

    [Header("Kéo cái hình chữ F (Child) vào đây")]
    public GameObject hinhChuF;

    [Header("Kéo Prefab Hiệu ứng nổ vào đây")]
    public GameObject hieuUngPrefab;

    [Header("Âm thanh")]
    public AudioClip amThanhNhat;
    [Range(0, 1)] public float amLuong = 1f;

    private bool playerOTrongVung = false;

    void Start()
    {
        if (hinhChuF != null) hinhChuF.SetActive(false);
    }

    void Update()
    {
        if (playerOTrongVung && Input.GetKeyDown(KeyCode.F))
        {
            ThucHienNhatDo();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOTrongVung = true;
            if (hinhChuF != null) hinhChuF.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerOTrongVung = false;
            if (hinhChuF != null) hinhChuF.SetActive(false);
        }
    }

    void ThucHienNhatDo()
    {
      
        Vector3 viTriNo = transform.position;
        SpriteRenderer hinhAnh = GetComponent<SpriteRenderer>();
        if (hinhAnh == null) hinhAnh = GetComponentInChildren<SpriteRenderer>();

        if (hinhAnh != null)
        {
            viTriNo = hinhAnh.bounds.center;
        }
        else
        {
            Collider2D vaCham = GetComponent<Collider2D>();
            if (vaCham != null) viTriNo = vaCham.bounds.center;
        }

       
        if (amThanhNhat != null)
        {
            Vector3 viTriTaiNghe = Camera.main.transform.position;
            AudioSource.PlayClipAtPoint(amThanhNhat, viTriTaiNghe, amLuong);
        }

        if (hieuUngPrefab != null)
        {
            GameObject khoiNo = Instantiate(hieuUngPrefab, viTriNo, Quaternion.identity);
            Destroy(khoiNo, 1.5f);
        }

        if (GameManager.instance != null)
        {
            if (laChiaKhoa == true)
            {
            
                Debug.Log("Đã lụm được Chìa Khóa!");
                GameManager.soLuongChiaKhoa++;

                if (GameManager.instance.hinhChiaKhoaUI != null)
                {
                    GameManager.instance.hinhChiaKhoaUI.SetActive(true);
                }

                GameManager.instance.HienThongBaoNhatKhoa();
            }
           
            else if (laLockpick == true)
            
                Debug.Log("Đã lụm được Lockpick!");
                GameManager.soLuongLockpick++;

                if (GameManager.instance.hinhLockpickUI != null)
                {
                    GameManager.instance.hinhLockpickUI.SetActive(true);
                }

                GameManager.instance.HienThongBaoNhatLockpick();
            }
            else
            {
                
                Debug.Log("Đã chôm: " + gameObject.name);
                GameManager.instance.CongDiem(); 
            }
        }
        else
        {
            Debug.LogError("Lỗi: Không tìm thấy GameManager!");
        }

       
        Destroy(gameObject);
    }
}