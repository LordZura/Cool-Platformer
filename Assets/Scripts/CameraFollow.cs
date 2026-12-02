using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public float followSpeed;
    public float OffsetX, OffsetY = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 TargetPos = new Vector3(player.position.x + OffsetX, OffsetY, -10f);

        transform.position = Vector3.Lerp(transform.position, TargetPos, followSpeed * Time.deltaTime);
    }
}
