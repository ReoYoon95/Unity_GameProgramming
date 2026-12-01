using UnityEngine;

public class ColW_Reo : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name.Contains("rbox"))
        {
            Destroy(col.gameObject); //충돌한 빨간 박스를 지움 
        }
    }
}
