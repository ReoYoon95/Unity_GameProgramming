using UnityEngine;

public class InR_Reo1 : MonoBehaviour
{
    public GameObject nameR;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            Instantiate(nameR, nameR.transform.position, nameR.transform.rotation);
        }
    }
}

