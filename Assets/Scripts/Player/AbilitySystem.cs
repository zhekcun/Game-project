using Unity.VisualScripting;
using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [Header("YinYang Ball Ability 1")]
    public GameObject yinYangBallPrefab;
    public bool yinYangBallActivate=true;

    [Header("YinYang Ball Ability 1A")]
    public GameObject yinYangBallPrefab_1A;
    public bool yinYangBallActivate_1A = true;

    private GameObject currentYinYangBall;
    void Start()
    {
        //if (yinYangBallPrefab_1A != null) 
        //{
        //    yingyanScript_1A = yinYangBallPrefab_1A.GetComponent<Yingyan_1A>();
        //    yinYangBallPrefab_1A.SetActive(false);
        //}

        if (yinYangBallActivate)
            currentYinYangBall = Instantiate(yinYangBallPrefab, transform.position, Quaternion.identity);
        else if (yinYangBallActivate_1A)
        {
            //currentYinYangBall = Instantiate(yinYangBallPrefab_1A);
            currentYinYangBall = Instantiate(yinYangBallPrefab_1A, transform.position, Quaternion.identity);
            //Yingyan_1A yingyanScript_1A = currentYinYangBall.GetComponent<Yingyan_1A>();
            //yingyanScript_1A.Initialize();

            //GameObject yingyan_1A = new GameObject($"YinYang_1A");
            //Yingyan_1A yingyanScript_1A = yingyan_1A.AddComponent<Yingyan_1A>();
            //yingyanScript_1A = yingyanScriptPrefab_1A;
            //yinYangBallPrefab_1A.SetActive(true);
        }
            
    }
}
