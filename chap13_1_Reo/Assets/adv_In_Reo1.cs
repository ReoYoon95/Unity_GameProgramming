using UnityEngine;

public class adv_In_Reo1 : MonoBehaviour
{
    public GameObject nameC;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            float x = Random.Range(-10f, 10f);
            Vector3 pos = new Vector3(x, 25, 0);
            Instantiate(nameC, pos, nameC.transform.rotation);
        }
    }
}
