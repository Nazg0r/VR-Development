using UnityEngine;

public class TrainControl : MonoBehaviour
{
	public float velocity = 5.0f;

    void Start()
    {
        
    }

    void Update()
    {
	    var inputDelta = Input.GetAxis("Vertical");
        var timeDelta = Time.deltaTime;
        var verticalDelta = inputDelta * velocity * timeDelta;
        
        transform.Translate(verticalDelta, 0, 0);
    }
}
