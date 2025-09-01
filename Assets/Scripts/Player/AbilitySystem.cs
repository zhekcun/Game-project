using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [Header("YinYang Ball Ability")]
    public GameObject yinYangBallPrefab;
    public bool yinYangBallActivate=true;

    private GameObject currentYinYangBall;
    void Start()
    {
        if (yinYangBallActivate)
            currentYinYangBall = Instantiate(yinYangBallPrefab, transform.position, Quaternion.identity);
    }
}
