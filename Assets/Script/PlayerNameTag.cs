using TMPro;
using UnityEngine;

public class PlayerNameTag : MonoBehaviour
{
    public TMP_Text nameText;

    public void SetName(string playerName)
    {
        nameText.text = playerName;
    }
}