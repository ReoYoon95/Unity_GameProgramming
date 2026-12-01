
using UnityEngine;

public class InB_Reo : MonoBehaviour
{
    public GameObject nameB;
    float timeCnt = 0;

    void Update()
    {
        timeCnt += Time.deltaTime; //시간을 누적
        if (timeCnt > 1)
        {
            Instantiate(nameB, nameB.transform.position, nameB.transform.rotation);
            timeCnt = 0;
        }
    }
}
