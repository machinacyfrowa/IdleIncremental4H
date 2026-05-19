using UnityEngine;
using UnityEngine.EventSystems;

public class FieldController : MonoBehaviour, IPointerClickHandler
{
    //referencja do LevelManagera, ¿eby móc dodaæ pieni¹dze po klikniêciu
    LevelManager levelManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Field clicked!");
        levelManager.AddCash(10);
    }
    // Update is called once per frame
    void Update()
    {

    }
}
