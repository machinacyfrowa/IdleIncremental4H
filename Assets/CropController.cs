using UnityEngine;

public class CropController : MonoBehaviour
{
    //referencja od obiektu zawieraj¹cego model roœliny
    GameObject model;
    //referencja do stanu wzrostu roœliny <0;1> 0 - roœlina jest niewidoczna, 1 - roœlina jest w pe³ni wyroœniêta
    float growthState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //znajdŸ model roœliny w hierarchii obiektu - pierwsze potomne to model roœliny
        model = transform.GetChild(0).gameObject;
        //ustaw pocz¹tkow¹ skalê modelu roœliny na zero, aby by³a niewidoczna
        model.transform.localScale = Vector3.zero;
        growthState = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if(growthState < 1f)
            growthState += Time.deltaTime / 5; //roœlina roœnie przez 5 sekund
        model.transform.localScale = Vector3.one * growthState; //skaluj model roœliny proporcjonalnie do stanu wzrostu
    }
    public bool Harvest()
    {
        if (growthState >= 1f)
        {
            growthState = 0f; //resetuj stan wzrostu po zbiorze
            return true; //zbiór udany
        }
        return false; //zbiór nieudany, roœlina jeszcze nie dojrza³a
    }
}
