using UnityEngine;
using UnityEngine.InputSystem;

public class Launcher : MonoBehaviour
{
    
    [SerializeField] private GameObject _toLaunch;
    [SerializeField] private Transform _launchPoint;
    [SerializeField] private float _launchForce;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Launch()
    {
        GameObject launched = Instantiate(_toLaunch, _launchPoint.position, _launchPoint.rotation);
        if (launched.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(_launchPoint.transform.forward * _launchForce, ForceMode.Impulse);
        }
    }

    public void OnLaunched(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
        {
            Launch();
        }
    }
}
