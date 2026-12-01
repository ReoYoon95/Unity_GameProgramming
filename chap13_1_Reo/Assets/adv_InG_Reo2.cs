using UnityEngine;

public class adv_InG_Reo2 : MonoBehaviour
{
    public GameObject nameG;
    float timeG = 0;
    int cnt = 0;

    void Update()
    {
        timeG += Time.deltaTime; //시간을 누적
        if (timeG > 2 && cnt < 5)
        {
            Instantiate(nameG, nameG.transform.position, nameG.transform.rotation);
            cnt++;
            timeG = 0;
        }
    }
}
