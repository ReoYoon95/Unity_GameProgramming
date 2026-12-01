using UnityEngine;

public class colB_Reo3 : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name.Contains("ybox"))
        {
            Destroy(gameObject); // 블루 박스를 지움 
        }
    }
}
