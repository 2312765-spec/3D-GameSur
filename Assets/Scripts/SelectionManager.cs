using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelectionManager : MonoBehaviour
{
    public GameObject interaction_Info_UI;
    TextMeshProUGUI interaction_text;
    public bool onTarget;
    public static SelectionManager Instance { get; set; }
    private void Start()
    {
        onTarget = false;

        if (interaction_Info_UI != null)
        {
            interaction_text = interaction_Info_UI.GetComponent<TextMeshProUGUI>();
            if (interaction_text != null)
            {
                Debug.Log("Successfully found TextMeshProUGUI component!");
            }
        }
    }
    private void Awake()
    {
        if(Instance !=null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    void Update()
    {
        if (interaction_text == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Bắn tia raycast với khoảng cách 3f
        if (Physics.Raycast(ray, out hit, 3f))
        {
            InteractableObject interactable = hit.transform.GetComponent<InteractableObject>();

            // Nếu tia trúng một vật phẩm có thể tương tác
            if (interactable != null)
            {
                onTarget = true;
                interaction_text.text = interactable.GetItemName();
                interaction_Info_UI.SetActive(true);

                
                if (Input.GetKeyDown(KeyCode.Mouse0) && Instance.onTarget)
                {
                    interactable.Interact();
                    interaction_Info_UI.SetActive(false); 
                }
            }
            else
            {
                onTarget = false;
                interaction_Info_UI.SetActive(false);
            }
        }
        else
        {
            onTarget = false;
            interaction_Info_UI.SetActive(false);
        }
    }
}