using UnityEngine;

public class adv_InB_Reo3 : MonoBehaviour
{
    public GameObject nameB;
    bool isRun = true;
    float timeCnt = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isRun = !isRun;
        }
        if (isRun == true)
        {
            timeCnt += Time.deltaTime; //시간을 누적
        }

        if (timeCnt > 1)
        {
            Instantiate(nameB, nameB.transform.position, nameB.transform.rotation);
            timeCnt = 0;
        }
    }
}