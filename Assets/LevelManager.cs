using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    //referencja do obiektu zawieraj¹cego TextMeshPro z iloœci¹ pieniêdzy
    public GameObject cashDisplay;
    //na dzieñ dobry nie mamy ¿adnych pieniêdzy
    int cash = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        cashDisplay.GetComponent<TextMeshProUGUI>().text = "Cash: " + cash;
    }
    public void AddCash(int amount)
    {
        cash += amount;
    }
}
