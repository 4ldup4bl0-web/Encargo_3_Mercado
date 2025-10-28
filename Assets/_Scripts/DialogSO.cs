using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "DialogSO", menuName = "Scriptable Objects/DialogSO")]
public class DialogSO : ScriptableObject
{
    public PLAYERINFO[] playerInfo;

    [System.Serializable]
    public struct PLAYERINFO 
    {
        public Sprite portrait;
        public string name;
        public string dialogText;
    }
}
