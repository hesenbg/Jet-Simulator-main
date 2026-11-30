using TMPro;
using UnityEngine;

public class LobbySlot : MonoBehaviour
{
    [SerializeField] GameObject Empty;

    [SerializeField] GameObject Data;

    [SerializeField] TextMeshProUGUI dataPlayerName;

    [SerializeField] TextMeshProUGUI dataReadyness;


    public void EnableData(string playerName, string Readyness)
    {
        Empty.SetActive(false);

        Data.SetActive(true);

        dataPlayerName.text = playerName;

        dataReadyness.text = Readyness;
    }

    public void EnableEmpty()
    {
        Empty.SetActive(true);


        Data.SetActive(false);
    }
}
