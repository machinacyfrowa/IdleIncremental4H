using UnityEngine;
using UnityEngine.EventSystems;

public class FieldController : MonoBehaviour, IPointerClickHandler
{
    //referencja do LevelManagera, ¿eby móc dodaæ pieni¹dze po klikniêciu
    LevelManager levelManager;
    //referencja do obiektu roœliny, który jest dzieckiem pola
    GameObject crop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelManager = GameObject.Find("LevelManager").GetComponent<LevelManager>();
        //zak³adamy, ¿e pierwsze dziecko pola to roœlina
        crop = transform.GetChild(1).gameObject;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Field clicked!");
        if(crop.GetComponent<CropController>().Harvest())
            levelManager.AddCash(10);
    }
    // Update is called once per frame
    void Update()
    {

    }
}
