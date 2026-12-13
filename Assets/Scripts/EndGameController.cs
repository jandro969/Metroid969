using UnityEngine;
using TMPro;

public class EndGameController : MonoBehaviour
{
    public TextMeshProUGUI mensajeFinalTxt;

    void Start()
    {
        mensajeFinalTxt.text = GameDataControl.Instance.GetEndMessage();
    }
}
