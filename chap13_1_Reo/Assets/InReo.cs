using UnityEngine;

public class InReo : MonoBehaviour
{
    public GameObject nameC;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            Instantiate(nameC, nameC.transform.position, nameC.transform.rotation);
        }
    }
}
