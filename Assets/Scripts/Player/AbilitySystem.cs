using UnityEngine;

public class AbilitySystem : MonoBehaviour
{
    [Header("YinYang Ball Ability")]
    public GameObject yinYangBallPrefab;

    private GameObject currentYinYangBall;
    void Start()
    {
        currentYinYangBall = Instantiate(yinYangBallPrefab, transform.position, Quaternion.identity);
    }
}
