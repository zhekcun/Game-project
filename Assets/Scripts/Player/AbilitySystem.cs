using Unity.VisualScripting;
using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [Header("YinYang Ball Ability")]
    public GameObject yinYangBallPrefab;
    public bool yinYangBallActivate=true;
   
    public GameObject yinYangBallPrefab_1A;
    public bool yinYangBallActivate_1A = true;
    
    public GameObject yinYangBallPrefab_2A;
    public bool yinYangBallActivate_2A = true;
   
    public GameObject yinYangBallPrefab_1B;
    public bool yinYangBallActivate_1B = true;
   
    public GameObject yinYangBallPrefab_2B;
    public bool yinYangBallActivate_2B = true;
    //ReimuSigil

    [Header("ReimuSigil Ability")]
    public GameObject reimuSigillPrefab;
    public bool reimuSigillActivate = true;

    public GameObject reimuSigillPrefab_A1;
    public bool reimuSigillActivate_A1 = true;

    public GameObject reimuSigillPrefab_A2;
    public bool reimuSigillActivate_A2 = true;

    public GameObject reimuSigillPrefab_B1;
    public bool reimuSigillActivate_B1 = true;

    public GameObject reimuSigillPrefab_B2;
    public bool reimuSigillActivate_B2 = true;

    [Header("Barrier Ability")]
    public GameObject barrierlPrefab;
    public bool barrierActivate = true;

    public GameObject barrierlPrefab_A1;
    public bool barrierActivate_A1 = true;

    public GameObject barrierlPrefab_A2;
    public bool barrierActivate_A2 = true;

    public GameObject barrierlPrefab_B1;
    public bool barrierActivate_B1 = true;

    public GameObject barrierlPrefab_B2;
    public bool barrierActivate_B2 = true;

    private GameObject currentYinYangBall;
    private GameObject currentReimuSigill;
    private GameObject currentBarrier;
    void Start()
    {
        {
            if (yinYangBallActivate)
                currentYinYangBall = Instantiate(yinYangBallPrefab, transform.position, Quaternion.identity, transform);
            else if (yinYangBallActivate_1A)
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_1A, transform.position, Quaternion.identity, transform);
            }
            else if (yinYangBallActivate_2A)
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_2A, transform.position, Quaternion.identity, transform);
            }
            else if (yinYangBallActivate_1B)
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_1B, transform.position, Quaternion.identity, transform);
            }
            else if (yinYangBallActivate_2B)
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_2B, transform.position, Quaternion.identity, transform);
            }
        }

        {
            if (reimuSigillActivate)
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate_A1)
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_A1, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate_A2)
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_A2, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate_B1)
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_B1, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate_B2)
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_B2, transform.position, Quaternion.identity, transform);
            }
        }

        {
            if (barrierActivate)
            {
                currentBarrier = Instantiate(barrierlPrefab, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate_A1)
            {
                currentBarrier = Instantiate(barrierlPrefab_A1, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate_A2)
            {
                currentBarrier = Instantiate(barrierlPrefab_A2, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate_B1)
            {
                currentBarrier = Instantiate(barrierlPrefab_B1, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate_B2)
            {
                currentBarrier = Instantiate(barrierlPrefab_B2, transform.position, Quaternion.identity, transform);
            }
        }
    }
}
