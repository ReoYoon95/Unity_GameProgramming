using UnityEngine;

public class adv_ColY_Reo5 : MonoBehaviour
{
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name.Contains("adv_Box"))
        {
            Destroy(gameObject);
            Destroy(col.gameObject);
        }
    }
}
