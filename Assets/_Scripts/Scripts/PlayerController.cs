using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("Variables de mov")]

    [SerializeField] Vector2 movement;
    [SerializeField] Vector2 mouse;
    [SerializeField] float speed = 5;
    //[SerializeField] float jumpSpeed = 8f;
    [SerializeField] float mouseSpeed = 200f;
    [SerializeField] public RaycastHit hit;

    [Header("Raycast")]
    [SerializeField] float rayDistance = 5f;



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

    private void Start()
    {
        rb.freezeRotation = true;
    }


    private void Update()
    {
     #region Agarrar  
        Movement();
        if (Physics.Raycast(cam.position, cam.forward, out hit, rayDistance))
        {
if (hit.transform.CompareTag("Grabbable") ||
    hit.transform.CompareTag("Bread") ||
    hit.transform.CompareTag("Melon") ||
    hit.transform.CompareTag("jam") ||
    hit.transform.CompareTag("Boleta")) 
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    GrabObject(hit.transform);
                }
               Debug.Log("Ahi hay un/una " + hit.transform.name);
            }
            
            if (Input.GetKeyDown(KeyCode.R) && hand.childCount > 0)
            {
                ReleaseObject();
            }
        }

        Debug.DrawRay(cam.position, cam.forward * rayDistance, Color.red);

     #endregion
    


     if (Physics.Raycast(cam.position, cam.forward, out hit, rayDistance))
     { 
        if(hit.transform.gameObject.CompareTag("Person"))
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


#region Move and Grab
    void Movement()
    {
        movement.x = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        movement.y = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        mouse.x = Input.GetAxis("Mouse X") * mouseSpeed * Time.deltaTime;
        mouse.y = Input.GetAxis("Mouse Y") * mouseSpeed * Time.deltaTime;

        transform.Translate(movement.x, 0, movement.y);

        transform.Rotate(0, mouse.x, 0);
        cam.Rotate(mouse.y, 0, 0);
    }

    public void GrabObject(Transform _transform)
    {
        _transform.SetParent(hand);
        _transform.localPosition = Vector3.zero;
        _transform.GetComponent<Rigidbody>().isKinematic = true;
    }

    public void ReleaseObject()
    {
        Transform itemToRelease = hand.GetChild(0); 
        itemToRelease.GetComponent<Rigidbody>().isKinematic = false;
        itemToRelease.SetParent(null);
    }
 #endregion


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
            yield return new WaitForSeconds(0.1f);
        }
        IsTyping = false;
       
    }
 #endregion
}
    


