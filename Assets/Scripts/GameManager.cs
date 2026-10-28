using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text collectiblesNumberText;

    private int collectiblesNumber;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void AddCollectible()
    {
        collectiblesNumber++;
        collectiblesNumberText.text = collectiblesNumber.ToString();
    }
}
