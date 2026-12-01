using UnityEngine;

public class adv_ColF_Reo4 : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name.Contains("Floor"))
        {
            Destroy(gameObject); // 레드 박스를 지움 
        }
    }
}
