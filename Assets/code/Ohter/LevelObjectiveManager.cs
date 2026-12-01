//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;
//using UnityEngine.UI;

//public class LevelObjectiveManager : MonoBehaviour
//{
//    public static LevelObjectiveManager Instance;

//    [Header("Objective Settings")]
//    [SerializeField] private int requiredItems = 5;
//    private int collectedItems = 0;

//    [Header("Stage Clear / Exit")]
//    [SerializeField] private GameObject exitZoneOrClearUI;
//    [SerializeField] private bool autoClearWhenComplete = false;

//    [Header("UI Reference")]
//    [SerializeField] private TMP_Text objectiveText;
//    [SerializeField] private List<Toggle> itemCheckboxes = new List<Toggle>();

//    private HashSet<int> checkedIndices = new HashSet<int>();

//    void Awake()
//    {
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    void Start()
//    {
//        if (exitZoneOrClearUI != null)
//        {
//            exitZoneOrClearUI.SetActive(false);
//        }

//        checkedIndices.Clear();

//        foreach (Toggle checkbox in itemCheckboxes)
//        {
//            if (checkbox != null)
//            {
//                checkbox.isOn = false;
//            }
//        }

//        UpdateObjectiveUI();
//    }

//    public void CollectItem(int targetCheckboxIndex, int amount = 1)
//    {
//        collectedItems += amount;
//        collectedItems = Mathf.Clamp(collectedItems, 0, requiredItems);

//        if (targetCheckboxIndex >= 0 && targetCheckboxIndex < itemCheckboxes.Count)
//        {
//            checkedIndices.Add(targetCheckboxIndex);
//            if (itemCheckboxes[targetCheckboxIndex] != null)
//            {
//                itemCheckboxes[targetCheckboxIndex].isOn = true;
//            }
//        }
//        else if (targetCheckboxIndex >= 0)
//        {
//            Debug.LogWarning($"Checkbox Index {targetCheckboxIndex} เกินจำนวน Item Checkboxes ที่มีในลิสต์!");
//        }

//        UpdateObjectiveUI();

//        if (collectedItems >= requiredItems)
//        {
//            OnObjectiveCompleted();
//        }
//    }

//    private void UpdateObjectiveUI()
//    {
//        if (objectiveText != null)
//        {
//            objectiveText.text = $"Items: {collectedItems} / {requiredItems}";
//        }

//        for (int i = 0; i < itemCheckboxes.Count; i++)
//        {
//            if (itemCheckboxes[i] != null)
//            {
//                itemCheckboxes[i].isOn = checkedIndices.Contains(i);
//            }
//        }
//    }

//    private void OnObjectiveCompleted()
//    {
//        Debug.Log("เก็บของครบตามเป้าหมายแล้ว!");

//        if (exitZoneOrClearUI != null)
//        {
//            exitZoneOrClearUI.SetActive(true);
//        }

//        if (autoClearWhenComplete)
//        {
//            CompleteStage();
//        }
//    }

//    public void CompleteStage()
//    {
//        Debug.Log("Stage Clear! ผ่านด่านแล้ว");
//    }
//}

using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelObjectiveManager : MonoBehaviour
{
    public static LevelObjectiveManager Instance;

    [Header("Objective Settings")]
    [SerializeField] private int requiredItems = 5;
    private int collectedItems = 0;

    public bool HasCollectedAllItems => collectedItems >= requiredItems;

    [Header("Stage Clear / Exit")]
    [SerializeField] private GameObject exitDoorObject;
    [SerializeField] private GameObject stageClearUI;
    [SerializeField] private bool autoClearWhenComplete = false;

    [Header("UI Reference")]
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private List<Toggle> itemCheckboxes = new List<Toggle>();

    private HashSet<int> checkedIndices = new HashSet<int>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (stageClearUI != null)
        {
            stageClearUI.SetActive(false);
        }

        checkedIndices.Clear();

        foreach (Toggle checkbox in itemCheckboxes)
        {
            if (checkbox != null)
            {
                checkbox.isOn = false;
            }
        }

        UpdateObjectiveUI();
    }

    public void CollectItem(int targetCheckboxIndex, int amount = 1)
    {
        if (HasCollectedAllItems) return;

        collectedItems += amount;
        collectedItems = Mathf.Clamp(collectedItems, 0, requiredItems);

        if (targetCheckboxIndex >= 0 && targetCheckboxIndex < itemCheckboxes.Count)
        {
            checkedIndices.Add(targetCheckboxIndex);
            if (itemCheckboxes[targetCheckboxIndex] != null)
            {
                itemCheckboxes[targetCheckboxIndex].isOn = true;
            }
        }
        else if (targetCheckboxIndex >= 0)
        {
            Debug.LogWarning($"Checkbox Index {targetCheckboxIndex} เกินจำนวน Item Checkboxes ที่มีในลิสต์!");
        }

        UpdateObjectiveUI();

        if (HasCollectedAllItems)
        {
            OnObjectiveCompleted();
        }
    }

    private void UpdateObjectiveUI()
    {
        if (objectiveText != null)
        {
            objectiveText.text = $"Items: {collectedItems} / {requiredItems}";
        }

        for (int i = 0; i < itemCheckboxes.Count; i++)
        {
            if (itemCheckboxes[i] != null)
            {
                itemCheckboxes[i].isOn = checkedIndices.Contains(i);
            }
        }
    }

    private void OnObjectiveCompleted()
    {
        Debug.Log("เก็บของครบแล้ว! ไปที่ประตูแล้วกด E เพื่อเปิดได้เลย");

        if (autoClearWhenComplete)
        {
            CompleteStage();
        }
    }

    public void CompleteStage()
    {
        Time.timeScale = 0f;
        Debug.Log("Stage Clear! เปิดประตูและผ่านด่านแล้ว");

        if (stageClearUI != null)
        {
            stageClearUI.SetActive(true);
        }
    }
}