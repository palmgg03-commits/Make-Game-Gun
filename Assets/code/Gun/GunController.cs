//using UnityEngine;
//using System.Collections;

//public class GunController : MonoBehaviour
//{
//    [Header("Gun Settings")]
//    [SerializeField] private GameObject bulletPrefab;      // ลาก Prefab ของกระสุนมาใส่ที่นี่
//    [SerializeField] private Transform firePoint;        // ตำแหน่งปากกระบอกปืน (จุดที่กระสุนจะพุ่งออกมา)
//    [SerializeField] private float fireRate = 0.2f;        // อัตราความเร็วในการยิง (วินาทีต่อ 1 นัด)
//    [SerializeField] private int maxMagCapacity = 30;      // ความจุกระสุนสูงสุดต่อแมกกาซีน
//    [SerializeField] private int currentAmmo = 30;         // กระสุนปัจจุบัน
//    [SerializeField] private int totalReserveAmmo = 90;    // กระสุนสำรองทั้งหมด
//    [SerializeField] private float reloadTime = 1.5f;      // เวลารีโหลด

//    private float nextFireTime = 0f;
//    private bool isReloading = false;

//    void Start()
//    {
//        currentAmmo = maxMagCapacity;

//        // ถ้ายังไม่ได้สร้าง Fire Point แยก ให้ใช้ตำแหน่งของปืนเองชั่วคราว
//        if (firePoint == null)
//        {
//            firePoint = transform;
//        }
//    }

//    void Update()
//    {
//        if (isReloading) return;

//        // กด R หรือกระสุนหมดเพื่อรีโหลด
//        if ((Input.GetKeyDown(KeyCode.R) && currentAmmo < maxMagCapacity && totalReserveAmmo > 0) ||
//            (currentAmmo <= 0 && totalReserveAmmo > 0))
//        {
//            StartCoroutine(Reload());
//            return;
//        }

//        // คลิกซ้ายยิงปืน (Fire1)
//        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
//        {
//            if (currentAmmo > 0)
//            {
//                nextFireTime = Time.time + fireRate;
//                Shoot();
//            }
//        }
//    }

//    private void Shoot()
//    {
//        currentAmmo--;
//        Debug.Log("Shooting! Ammo left: " + currentAmmo + "/" + totalReserveAmmo);

//        // สร้างกระสุน (Instantiate) ออกมาจากตำแหน่งปากกระบอกปืนและหันหน้าไปทิศทางเดียวกับปืน
//        if (bulletPrefab != null && firePoint != null)
//        {
//            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
//        }
//        else
//        {
//            Debug.LogWarning("Bullet Prefab or FirePoint is not assigned in GunController!");
//        }
//    }

//    private IEnumerator Reload()
//    {
//        isReloading = true;
//        Debug.Log("Reloading...");

//        yield return new WaitForSeconds(reloadTime);

//        int ammoNeeded = maxMagCapacity - currentAmmo;
//        if (totalReserveAmmo >= ammoNeeded)
//        {
//            totalReserveAmmo -= ammoNeeded;
//            currentAmmo = maxMagCapacity;
//        }
//        else
//        {
//            currentAmmo += totalReserveAmmo;
//            totalReserveAmmo = 0;
//        }

//        isReloading = false;
//        Debug.Log("Reload complete! Current Ammo: " + currentAmmo);
//    }

//    public void AddAmmo(int amount)
//    {
//        totalReserveAmmo += amount;
//        Debug.Log("Added ammo! Total Reserve: " + totalReserveAmmo);
//    }
//}





using System.Collections;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class GunController : MonoBehaviour
{
    [Header("Gun Settings")]
    [SerializeField] private AudioClip gunSound;
    [SerializeField] private AudioClip reloadSound;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float maxBulletRange = 5f;    // ยิงไกลสุด 5f
    [SerializeField] private int maxMagCapacity = 30;
    [SerializeField] private int currentAmmo = 30;
    [SerializeField] private int totalReserveAmmo = 90;
    [SerializeField] private float reloadTime = 1.5f;

    [Header("Laser Sight Settings")]
    [SerializeField] private bool enableLaser = true;
    [SerializeField] private float laserMaxDistance = 5f;    // ให้ตรงกับระยะยิง 5f ได้เลย (ปรับได้)
    [SerializeField] private float laserWidth = 0.02f;       // ความหนาเลเซอร์ (เล็กลงกว่าเดิม)
    [SerializeField] private LayerMask laserHitLayers = ~0;
    [SerializeField] private bool hideLaserWhileReloading = false;

    [Header("UI Reference")]
    [SerializeField] private TextMeshProUGUI ammoText;

    private AudioSource audioSource;
    private LineRenderer lineRenderer;
    private float nextFireTime = 0f;
    private bool isReloading = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
        }

        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
        ApplyLaserWidth();
    }

    void OnValidate()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }
        if (lineRenderer != null)
        {
            ApplyLaserWidth();
        }
    }

    private void ApplyLaserWidth()
    {
        lineRenderer.startWidth = laserWidth;
        lineRenderer.endWidth = laserWidth;
    }

    void Start()
    {
        currentAmmo = maxMagCapacity;
        if (firePoint == null) firePoint = transform;

        UpdateAmmoUI();
    }

    void Update()
    {
        if (isReloading) return;

        if ((Input.GetKeyDown(KeyCode.R) && currentAmmo < maxMagCapacity && totalReserveAmmo > 0) ||
            (currentAmmo <= 0 && totalReserveAmmo > 0))
        {
            StartCoroutine(Reload());
            return;
        }

        if (Input.GetButtonDown("Fire1") && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0)
            {
                nextFireTime = Time.time + fireRate;
                Shoot();
            }
        }
    }

    void LateUpdate()
    {
        UpdateLaserSight();
    }

    private void UpdateLaserSight()
    {
        if (lineRenderer == null) return;

        bool shouldShow = enableLaser && firePoint != null && !(hideLaserWhileReloading && isReloading);
        lineRenderer.enabled = shouldShow;

        if (!shouldShow) return;

        ApplyLaserWidth();

        Vector3 startPos = firePoint.position;
        Vector3 direction = firePoint.forward;
        Vector3 endPos = startPos + direction * laserMaxDistance;

        if (Physics.Raycast(startPos, direction, out RaycastHit hit, laserMaxDistance, laserHitLayers, QueryTriggerInteraction.Ignore))
        {
            endPos = hit.point;
        }

        lineRenderer.SetPosition(0, startPos);
        lineRenderer.SetPosition(1, endPos);
    }

    private void Shoot()
    {
        currentAmmo--;
        UpdateAmmoUI();

        if (audioSource != null && gunSound != null)
        {
            audioSource.PlayOneShot(gunSound);
        }

        if (bulletPrefab != null && firePoint != null)
        {
            GameObject bulletObj = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            // ส่งค่าระยะยิงสูงสุด (5f) ไปให้สคริปต์กระสุนถ้ามี
            Bullet bullet = bulletObj.GetComponent<Bullet>();
            if (bullet != null)
            {
                bullet.SetMaxRange(maxBulletRange);
            }
        }
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        if (ammoText != null) ammoText.text = "RELOADING...";

        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = maxMagCapacity - currentAmmo;
        if (totalReserveAmmo >= ammoNeeded)
        {
            totalReserveAmmo -= ammoNeeded;
            currentAmmo = maxMagCapacity;
        }
        else
        {
            currentAmmo += totalReserveAmmo;
            totalReserveAmmo = 0;
        }

        isReloading = false;
        UpdateAmmoUI();
    }

    public void AddAmmo(int amount)
    {
        totalReserveAmmo += amount;
        UpdateAmmoUI();
        Debug.Log("Added ammo! Total Reserve: " + totalReserveAmmo);
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            ammoText.text = $"{currentAmmo} / {totalReserveAmmo}";
        }
    }
}