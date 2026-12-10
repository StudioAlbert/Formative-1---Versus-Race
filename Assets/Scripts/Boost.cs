using UnityEngine;

public class Boost : MonoBehaviour
{
    
    [SerializeField] private float _boostTime;
    [SerializeField] private float _boostCoolDownTime;
    [SerializeField] private float _boostForce;
    
    public bool CanBoost = false;

    public float BoostForce => _boostForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
