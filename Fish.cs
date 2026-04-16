using UnityEngine;

public class Fish : MonoBehaviour
{
    [Header("Pergerakan (Patroli)")]
    public float speed = 2f; 
    public float patrolRange = 4f; // Jangkauan bolak-balik (sesuaikan area kamera)

    [Header("Interaksi Kail")]
    public float detectionRadius = 1.5f; 
    public LayerMask hookLayer; 

    private Vector3 startPosition;
    private int direction = 1; // 1 = Kanan, -1 = Kiri
    private bool isFollowingHook = false;
    private Transform currentHook;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Kunci posisi awal sebagai titik tengah patroli
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Reset rotasi Y dan Z ke 0 biar gak konflik sama script
        transform.rotation = Quaternion.identity;

        UpdateSpriteFacing();
    }

    void Update()
    {
        CheckForHook();

        if (isFollowingHook && currentHook != null)
        {
            MoveTowardsHook();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        // Gerakan horizontal yang stabil
        transform.position += new Vector3(direction * speed * Time.deltaTime, 0, 0);

        // Cek Batas Kanan
        if (direction == 1 && transform.position.x >= startPosition.x + patrolRange)
        {
            direction = -1;
            UpdateSpriteFacing();
        }
        // Cek Batas Kiri
        else if (direction == -1 && transform.position.x <= startPosition.x - patrolRange)
        {
            direction = 1;
            UpdateSpriteFacing();
        }
    }

    void CheckForHook()
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRadius, hookLayer);
        if (hit != null)
        {
            if (!isFollowingHook)
            {
                isFollowingHook = true;
                currentHook = hit.transform;
            }
        }
        else
        {
            isFollowingHook = false;
            currentHook = null;
        }
    }

    void MoveTowardsHook()
    {
        Vector2 targetPosition = currentHook.position;
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * 1.5f * Time.deltaTime);

        // Update arah hadap saat ngejar kail
        int newDir = (targetPosition.x > transform.position.x) ? 1 : -1;
        if (newDir != direction)
        {
            direction = newDir;
            UpdateSpriteFacing();
        }
    }

    void UpdateSpriteFacing()
    {
        if (spriteRenderer != null)
        {
            // Balik sprite (Jika aslinya hadap kiri, direction 1 (kanan) akan FlipX = true)
            spriteRenderer.flipX = (direction == 1);
        }
    }

    // --- BAGIAN YANG DIUPDATE ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hook"))
        {
            // Cari FishingManager di scene
            FishingManager manager = FindObjectOfType<FishingManager>();
            
            if (manager != null && manager.currentState != FishingManager.FishingState.Reeling)
            {
                Debug.Log("Ikan menyambar kail!");
                this.enabled = false; // Matikan script patroli ikan biar gak gerak sendiri
                manager.IkanMakanUmpan(this.gameObject); // Lapor ke manager
            }
        }
    }
    // -----------------------------

    // Gambar garis merah di Scene biar lu tau batas ikan bolak-balik
    void OnDrawGizmos()
    {
        if (!Application.isPlaying) startPosition = transform.position;
        
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(startPosition.x - patrolRange, startPosition.y, 0), 
                        new Vector3(startPosition.x + patrolRange, startPosition.y, 0));
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}