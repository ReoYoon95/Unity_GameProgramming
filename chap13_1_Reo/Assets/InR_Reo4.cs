using UnityEngine;

public class InR_Reo4 : MonoBehaviour
{
    public GameObject nameR;
    float timeCnt = 0;

    void Update()
    {
        timeCnt += Time.deltaTime; //시간을 누적
        if (timeCnt > 5)
        {
            Instantiate(nameR, nameR.transform.position, nameR.transform.rotation);
            timeCnt = 0;
        }
    }
}
