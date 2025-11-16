using UnityEngine;
using Unity.Netcode;

public class PlayerReference : NetworkBehaviour
{
    public Transform root;
    public Transform Head;
    public Transform RightHand;
    public Transform LefttHand;

    public MeshRenderer HeadMesh;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            HeadMesh.enabled = false;
        }
    }



    private void Update()
    {
        if (IsOwner)
        {
            root.position = VRReference.instance.root.position;
            root.rotation = VRReference.instance.root.rotation;

            Head.position = VRReference.instance.Head.position;
            Head.rotation = VRReference.instance.Head.rotation;

            RightHand.position = VRReference.instance.RightHand.position;
            RightHand.rotation = VRReference.instance.RightHand.rotation;

            LefttHand.position = VRReference.instance.LefttHand.position;
            LefttHand.rotation = VRReference.instance.LefttHand.rotation;
        }
       

    }

}
