using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventoryManager : MonoBehaviour
{
    public static PlayerInventoryManager Instance;

    [Header("Invenory")]
    [SerializeField] private bool isOpen;
    [SerializeField] private GameObject inventoryRef;

    public void Awake()
    {
        Instance = this;
        isOpen = false;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && !isOpen)
        {
            isOpen = true;
            inventoryRef.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if ((Input.GetKeyDown(KeyCode.E) || (Input.GetKeyDown(KeyCode.Escape)) && isOpen))
        {
            isOpen = false;
            inventoryRef.SetActive(false);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
