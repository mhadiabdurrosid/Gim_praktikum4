using UnityEngine;

public class BoatController : MonoBehaviour
{
    [Header("Pengaturan Perahu")]
    public float speed = 5f;
    
    public float batasKiri = -8f; 
    public float batasKanan = 8f;

    public bool isFishing = false; 

    void Update()
    {
        // 🎮 Input halus
        float horizontalInput = Input.GetAxis("Horizontal");

        // 🔥 Slow saat mancing
        float targetSpeed = isFishing ? speed * 0.3f : speed;

        // 🎯 Gerakan lebih smooth
        Vector3 gerak = new Vector3(horizontalInput * targetSpeed * Time.deltaTime, 0, 0);
        transform.Translate(gerak);

        // 🔒 Clamp biar gak keluar layar
        float clampedX = Mathf.Clamp(transform.position.x, batasKiri, batasKanan);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}