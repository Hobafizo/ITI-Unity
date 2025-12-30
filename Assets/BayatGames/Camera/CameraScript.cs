using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public Transform Player;

    void LateUpdate()
    {
        if (Player == null)
            return;
            
        transform.position = new Vector3(Player.position.x, Player.position.y, transform.position.z);
    }
}
