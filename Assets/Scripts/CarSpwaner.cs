using UnityEngine;
using UnityEngine.InputSystem;

public class CarSpwaner : MonoBehaviour
{

    public void OnJoined(PlayerInput input)
    {
        Debug.Log("OnJoined");
    }

    public void OnLeft(PlayerInput input)
    {
        Debug.Log("OnLeft");
    }
}
