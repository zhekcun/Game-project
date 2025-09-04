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

    [Header("YinYang Ball Ability 2A")]
    public GameObject yinYangBallPrefab_2A;
    public bool yinYangBallActivate_2A = true;

    [Header("YinYang Ball Ability 1B")]
    public GameObject yinYangBallPrefab_1B;
    public bool yinYangBallActivate_1B = true;

    private GameObject currentYinYangBall;
    void Start()
    {
        if (yinYangBallActivate)
            currentYinYangBall = Instantiate(yinYangBallPrefab, transform.position, Quaternion.identity);
        else if (yinYangBallActivate_1A)
        {            
            currentYinYangBall = Instantiate(yinYangBallPrefab_1A, transform.position, Quaternion.identity);          
        }else if (yinYangBallActivate_2A)
        {
            currentYinYangBall = Instantiate(yinYangBallPrefab_2A, transform.position, Quaternion.identity);
        }
        else if (yinYangBallActivate_1B)
        {
            currentYinYangBall = Instantiate(yinYangBallPrefab_1B, transform.position, Quaternion.identity);
        }

    }
}
