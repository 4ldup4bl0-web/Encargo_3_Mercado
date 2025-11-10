using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using TMPro;
using System.Collections;

public class ItemDialog : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] float rayDistance = 5f;
    [SerializeField] public RaycastHit hit;



    [Header("Componentes")]
    [SerializeField] public Transform cam;
    [SerializeField] public Transform hand;
    [SerializeField] public Rigidbody rb;

    [Header("Dialogos")]
    public ItemSO itemSO;

     TMP_Text displayDialog;
     public int indexDialog;
     public bool isTalking;
     public bool IsTyping;



    private void Awake()
    {
        cam = GetComponentInChildren<Camera>().transform;
        rb = GetComponent<Rigidbody>();

        displayDialog = GameObject.Find("Item System").transform.GetChild(0).GetComponentInChildren<TMP_Text>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
         if (Physics.Raycast(cam.position, cam.forward, out hit, rayDistance))
     { 
        if(hit.transform.gameObject.CompareTag("Grabbable"))
        {
          if (Input.GetKeyDown(KeyCode.E))
         {
            Talk();
         }    

          if (Input.GetKeyDown(KeyCode.Q))
         {
            StartCoroutine(TypeText());
         }
        }
     }
    }

#region Hablar
 void Talk()
    {
        if (isTalking)
        {
            if (indexDialog < itemSO.itemInfo.Length -1)
            {
                if (IsTyping)
                {
                    StopCoroutine(TypeText());
                    displayDialog.text = itemSO.itemInfo[indexDialog].name;
                    //displayDialog.text = itemSO.itemInfo[indexDialog].price;
                    IsTyping = false;
                }
                else
                {
                   indexDialog++;
                    StartCoroutine(TypeText());
                }

            }
            else            
            {
                if (IsTyping)
                {
                    StopCoroutine(TypeText());
                    displayDialog.text = itemSO.itemInfo[indexDialog].name;
                    //displayDialog.text = itemSO.itemInfo[indexDialog].price;
                    IsTyping = false;
                }
                else
                {
                    displayDialog.text = string.Empty;
                    indexDialog = 0;
                    isTalking = false;
                    
                }
            }            
        }
        else
        {
            StartCoroutine(TypeText());
            displayDialog.text = string.Empty;
            isTalking = true;
        }
    }

    IEnumerator TypeText()
    {
        IsTyping = true;
        displayDialog.text = itemSO.itemInfo[indexDialog].price;

        foreach (char letter in itemSO.itemInfo[indexDialog].price)
        {
            displayDialog.text += letter;
            yield return new WaitForSeconds(0.005f);
        }
        IsTyping = false;

         displayDialog.text = itemSO.itemInfo[indexDialog].name;

        foreach (char letter in itemSO.itemInfo[indexDialog].name)
        {
            displayDialog.text += letter;
            yield return new WaitForSeconds(0.005f);
        }
        IsTyping = false;
       
    }
 #endregion
}
