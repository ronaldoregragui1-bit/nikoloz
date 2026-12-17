using UnityEngine;
public class FollowPlayer : MonoBehaviour
{
    public Transform target;
    void LateUpdate()
    {
        if(!target) return;
        Vector3 wanted=target.position+new Vector3(0,3.2f,-6.5f);
        transform.position=Vector3.Lerp(transform.position,wanted,7*Time.deltaTime);
        transform.LookAt(target.position+Vector3.up*1.2f);
    }
}
