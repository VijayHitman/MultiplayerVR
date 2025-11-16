using Unity.VisualScripting;
using UnityEngine;

public class VRReference : MonoBehaviour
{
    public static VRReference instance;

    public Transform root;
    public Transform Head;
    public Transform RightHand;
    public Transform LefttHand;

    private void Awake()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
       
    }
}
