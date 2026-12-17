using UnityEngine;
public class PlayerWalk : MonoBehaviour
{
    public float speed=4f;
    void Update()
    {
        float x=Input.GetAxisRaw("Horizontal"), z=Input.GetAxisRaw("Vertical");
        Vector3 d=new Vector3(x,0,z).normalized;
        transform.position += d*speed*Time.deltaTime;
        if(d.sqrMagnitude>.01f) transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),12*Time.deltaTime);
    }
}
