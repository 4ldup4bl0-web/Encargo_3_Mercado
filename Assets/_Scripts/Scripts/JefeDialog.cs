using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using TMPro;
using System.Collections;

public class JefeDialog : MonoBehaviour
{
  [Header("Raycast")]
    [SerializeField] float rayDistance = 5f;
    [SerializeField] public RaycastHit hit;



    [Header("Componentes")]
    [SerializeField] public Transform cam;
    [SerializeField] public Transform hand;
    [SerializeField] public Rigidbody rb;

    [Header("Dialogos")]
    public DialogSO dialogSO;

     TMP_Text displayDialog;
     public int indexDialog;
     public bool isTalking;
     public bool IsTyping;



    private void Awake()
    {
        cam = GetComponentInChildren<Camera>().transform;
        rb = GetComponent<Rigidbody>();

        displayDialog = GameObject.Find("Dialog System").transform.GetChild(0).GetComponentInChildren<TMP_Text>();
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
        if(hit.transform.gameObject.CompareTag("Boss"))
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
            if (indexDialog < dialogSO.playerInfo.Length -1)
            {
                if (IsTyping)
                {
                    StopCoroutine(TypeText());
                    displayDialog.text = dialogSO.playerInfo[indexDialog].dialogText;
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
                    displayDialog.text = dialogSO.playerInfo[indexDialog].dialogText;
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
        displayDialog.text = dialogSO.playerInfo[indexDialog].dialogText;

        foreach (char letter in dialogSO.playerInfo[indexDialog].dialogText)
        {
            displayDialog.text += letter;
            yield return new WaitForSeconds(0.05f);
        }
        IsTyping = false;
       
    }
 #endregion
}


