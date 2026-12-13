using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class XR_pose_tremors : MonoBehaviour
{
    [SerializeField] float tremor_amplitude = 1;
    [SerializeField] float tremor_frequency = 1;
    //[SerializeField] float tremor_randomness;
    [SerializeField] float2 noise_period;
    Vector3 tremor;
    private Transform tremor_transform;
    private Transform parent_transform;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tremor_transform = GetComponent<Transform>();
        parent_transform = transform.parent;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;

        float x_tremor = noise.psrnoise(new float2(timer * tremor_frequency, 0), noise_period) * tremor_amplitude;
        float y_tremor = noise.psrnoise(new float2(timer * tremor_frequency, 100), noise_period) * tremor_amplitude;
        float z_tremor = noise.psrnoise(new float2(timer * tremor_frequency, 200), noise_period) * tremor_amplitude;

        tremor = new Vector3(x_tremor, y_tremor, z_tremor);
        //Debug.Log("before " + tremor_transform.localPosition);
        //Debug.Log("new position " + (parent_transform.position + tremor));
        tremor_transform.position = parent_transform.position + tremor;
       // Debug.Log("after " + tremor_transform.localPosition);
    }
}
