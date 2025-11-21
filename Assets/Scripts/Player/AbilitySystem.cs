using Assets.Scripts.Cards;
using Unity.VisualScripting;
using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [Header("YinYang Ball Ability")]
    public GameObject[] yinYangBallPrefabs;

    public bool[] yinYangBallActivate = new bool[5]; 
    public GameObject yinYangBallPrefab;
    //public bool yinYangBallActivate=true;
   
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
    public GameObject[] reimuSigillPrefabs;

    public bool[] reimuSigillActivate = new bool[5];
    public GameObject reimuSigillPrefab;
    //public bool reimuSigillActivate = true;

    public GameObject reimuSigillPrefab_A1;
    public bool reimuSigillActivate_A1 = true;

    public GameObject reimuSigillPrefab_A2;
    public bool reimuSigillActivate_A2 = true;

    public GameObject reimuSigillPrefab_B1;
    public bool reimuSigillActivate_B1 = true;

    public GameObject reimuSigillPrefab_B2;
    public bool reimuSigillActivate_B2 = true;

    [Header("Barrier Ability")]
    public GameObject[] barrierlPrefabs;

    public bool[] barrierActivate = new bool[5];
    public GameObject barrierlPrefab;
    //public bool barrierActivate = true;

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

    public void ApplyAbilityToPlayer(UpgradeCard card)
    {
        switch (card.abilityType)
        {
            case AbilityType.YinYangBall:
                Destroy(currentYinYangBall);
                currentYinYangBall = Instantiate(yinYangBallPrefabs[card.level-1], transform.position, Quaternion.identity, transform);
                break;
            case AbilityType.ReimuSigil:
                Destroy(currentReimuSigill);
                currentReimuSigill = Instantiate(reimuSigillPrefabs[card.level-1], transform.position, Quaternion.identity, transform);
                break;
            case AbilityType.Barrier:
                Destroy(currentBarrier);
                currentBarrier = Instantiate(barrierlPrefabs[card.level - 1], transform.position, Quaternion.identity, transform);
                break;
                // добавь остальные способности
        }
    }
    void Start()
    {
        {
            if (yinYangBallActivate[0])
                currentYinYangBall = Instantiate(yinYangBallPrefab, transform.position, Quaternion.identity, transform);
            else if (yinYangBallActivate[1])
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_1A, transform.position, Quaternion.identity, transform);
            }
            else if (yinYangBallActivate[2])
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_2A, transform.position, Quaternion.identity, transform);
            }
            else if (yinYangBallActivate[3])
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_1B, transform.position, Quaternion.identity, transform);
            }
            else if (yinYangBallActivate[4])
            {
                currentYinYangBall = Instantiate(yinYangBallPrefab_2B, transform.position, Quaternion.identity, transform);
            }
        }

        {
            if (reimuSigillActivate[0])
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate[1])
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_A1, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate[2])
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_A2, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate[3])
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_B1, transform.position, Quaternion.identity, transform);
            }
            else if (reimuSigillActivate[4])
            {
                currentReimuSigill = Instantiate(reimuSigillPrefab_B2, transform.position, Quaternion.identity, transform);
            }
        }

        {
            if (barrierActivate[0])
            {
                currentBarrier = Instantiate(barrierlPrefab, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate[1])
            {
                currentBarrier = Instantiate(barrierlPrefab_A1, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate[2])
            {
                currentBarrier = Instantiate(barrierlPrefab_A2, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate[3])
            {
                currentBarrier = Instantiate(barrierlPrefab_B1, transform.position, Quaternion.identity, transform);
            }
            else if (barrierActivate[4])
            {
                currentBarrier = Instantiate(barrierlPrefab_B2, transform.position, Quaternion.identity, transform);
            }
        }
    }
}
