using UnityEngine;

public class ColR_Reo5 : MonoBehaviour
{
    //빨강에 장착해서 파랑과 부딛히면 빨강사라짐
    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name.Contains("bbox"))
        {
            Destroy(gameObject); //빨간 박스를 지움 
        }
    }
}
