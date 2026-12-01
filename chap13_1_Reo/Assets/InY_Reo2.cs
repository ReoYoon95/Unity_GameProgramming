using UnityEngine;

public class InY_Reo2 : MonoBehaviour
{
    public GameObject nameY;
    float timeCnt = 0;

    void Update()
    {
        timeCnt += Time.deltaTime; //시간을 누적
        if (timeCnt > 3)
        {
            Instantiate(nameY, nameY.transform.position, nameY.transform.rotation);
            timeCnt = 0;
        }
    }
}
