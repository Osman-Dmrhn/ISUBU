using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.12f;
    private Vector3 orgLocalPos;
    void Start()
    {
        orgLocalPos = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (shakeDuration > 0) {

            float offsetX = Random.Range(1f, -1f) * shakeMagnitude;
            float offsetY = Random.Range(1f, -1f) * shakeMagnitude;

            transform.localPosition = orgLocalPos + new Vector3(offsetX, offsetY);

            shakeDuration -= Time.deltaTime;
        }
        else
        {
            shakeDuration = 0f;
            transform.localPosition = orgLocalPos;
        }
    }

    public void TriggerShake(float duration,float magnitude)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
}
