using UnityEngine;

public class KickBall : MonoBehaviour
{
    public Transform leftPost, rightPost;
    public GameObject Ball;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 leftPostVector = leftPost.position - Ball.transform.position;
        Vector3 rightPostVector = rightPost.position - Ball.transform.position;

        float leftAngle = Mathf.Atan(leftPostVector.x / leftPostVector.z) / Mathf.PI * 180;
        float rigtAngle = Mathf.Atan(rightPostVector.x / rightPostVector.z) / Mathf.PI * 180;


        Debug.Log(leftAngle + " " + rigtAngle);

    }
}
