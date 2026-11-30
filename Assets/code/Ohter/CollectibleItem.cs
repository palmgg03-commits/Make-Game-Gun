using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private int itemValue = 1;

    [Header("Checkbox Target")]
    [Tooltip("ลำดับของ Toggle ในลิสต์ (เริ่มนับจาก 0 เช่น ช่องที่ 2 ให้ใส่ 1)")]
    [SerializeField] private int checkboxIndex = 0;

    void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (LevelObjectiveManager.Instance != null)
            {
                LevelObjectiveManager.Instance.CollectItem(checkboxIndex, itemValue);
            }

            Destroy(gameObject);
        }
    }
}