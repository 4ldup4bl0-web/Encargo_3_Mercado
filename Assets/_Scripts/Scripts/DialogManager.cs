using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Rendering;
using System.Collections;

public class DialogManager : MonoBehaviour
{
    public DialogSO dialogSO;

     Image displayPortrait;
     TMP_Text displayName;
     TMP_Text displayDialog;
     public int indexDialog;
     public bool isTalking;
     public bool IsTyping;

    private void Awake()
    {
        displayPortrait = GameObject.Find("Dialog System").transform.GetChild(0).GetComponent<Image>();
        displayName = GameObject.Find("Dialog System").transform.GetChild(1).GetComponentInChildren<TMP_Text>();
        displayDialog = GameObject.Find("Dialog System").transform.GetChild(2).GetComponentInChildren<TMP_Text>();
    }

    private void Update()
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

    void Talk()
    {
        if (isTalking)
        {
            if (indexDialog < dialogSO.playerInfo.Length -1)
            {
                if (IsTyping)
                {
                    StartCoroutine(TypeText());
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
                    StartCoroutine(TypeText());
                    displayDialog.text = dialogSO.playerInfo[indexDialog].dialogText;
                    IsTyping = false;
                }
                else
                {
                    displayPortrait.sprite = null;
                    displayName.text = string.Empty;
                    displayDialog.text = string.Empty;
                    indexDialog = 0;
                    isTalking = false;
                }
            }            
        }
        else
        {
            StartCoroutine(TypeText());
            isTalking = true;
        }
    }

    IEnumerator TypeText()
    {
        IsTyping = true;
        displayName.text = dialogSO.playerInfo[indexDialog].name;
        displayDialog.text = dialogSO.playerInfo[indexDialog].dialogText;
        displayPortrait.sprite = dialogSO.playerInfo[indexDialog].portrait;

        foreach (char letter in dialogSO.playerInfo[indexDialog].dialogText)
        {
            displayDialog.text += letter;
            yield return new WaitForSeconds(0.1f);
        }
        IsTyping = false;
       
    }
}
