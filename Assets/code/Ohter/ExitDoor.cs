using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider))]
public class ExitDoor : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private Animator doorAnimator; // Trigger ชื่อ "Open"
    [SerializeField] private GameObject doorVisualToDisable;

    [Header("Prompt UI (Optional)")]
    [SerializeField] private GameObject promptUI;
    [SerializeField] private TMP_Text promptText;

    private bool playerInRange = false;
    private bool isOpened = false;
    private bool hasKey = false;

    void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    void Start()
    {
        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }
    }

    void Update()
    {
        if (!playerInRange || isOpened) return;

        UpdatePromptText();

        if (Input.GetKeyDown(interactKey))
        {
            TryOpenDoor();
        }
    }

    public void CollectKey()
    {
        hasKey = true;
        Debug.Log("เก็บกุญแจ (Key) แล้ว!");
        if (playerInRange)
        {
            UpdatePromptText();
        }
    }

    private void TryOpenDoor()
    {
        if (!hasKey)
        {
            Debug.Log("ยังไม่มีกุญแจ เปิดประตูไม่ได้!");
            return;
        }

        isOpened = true;
        Debug.Log("กด E เปิดประตูสำเร็จ!");

        if (promptUI != null)
        {
            promptUI.SetActive(false);
        }

        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger("Open");
        }

        if (doorVisualToDisable != null)
        {
            doorVisualToDisable.SetActive(false);
        }

        //if (LevelObjectiveManager.Instance != null)
        //{
        //    LevelObjectiveManager.Instance.CompleteStage();
        //}
    }

    private void UpdatePromptText()
    {
        if (promptText == null) return;

        promptText.text = hasKey
            ? "Press [E] to Open Door"
            : "You Need A Key!";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (promptUI != null && !isOpened)
            {
                promptUI.SetActive(true);
            }
            UpdatePromptText();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (promptUI != null)
            {
                promptUI.SetActive(false);
            }
        }
    }
}