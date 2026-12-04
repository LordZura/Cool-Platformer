using UnityEngine;

public class TextFollowerC : MonoBehaviour
{
    public Transform Target;
    public float OffsetX;
    public float OffsetY;
    public float SmoothnessX = 10f;
    public float SmoothnessY = 5f;

    public float MinY, MaxY = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float TargetPosX = Target.position.x + OffsetX;
        float TargetPosY = Target.position.y + OffsetY;

        float CurrentX = Mathf.Lerp(transform.position.x, TargetPosX, SmoothnessX * Time.deltaTime);
        float CurrentY = Mathf.Lerp(transform.position.y, TargetPosY, SmoothnessY * Time.deltaTime);


        CurrentY = Mathf.Clamp(CurrentY, MinY, MaxY);

        transform.position = new Vector2(CurrentX, CurrentY);
    }


    
}
