using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class SharedUI : NetworkBehaviour
{
    [Header("Assign in Inspector")]
    public RawImage targetImage;
    public Texture[] textures;

   
    private NetworkVariable<int> textureIndex = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private void Start()
    {
        textureIndex.OnValueChanged += OnTextureChanged;
        OnTextureChanged(0, textureIndex.Value);
    }

    public void OnClickButton()
    {
        if (!NetworkManager.Singleton.IsConnectedClient) return;

       
        RequestTextureChangeServerRpc();
    }

    public void OnClickReset()
    {
        if (!NetworkManager.Singleton.IsConnectedClient) return;
        RequestTextureChangeRpc(0);
    }

    // NEW Netcode style RPC (Everyone allowed to call)
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestTextureChangeRpc(int newIndex)
    {
        textureIndex.Value = newIndex;
    }

    private void OnTextureChanged(int previous, int updated)
    {
        targetImage.texture = textures[updated];
    }


    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void RequestTextureChangeServerRpc()
    {
        int randomIndex = Random.Range(0, textures.Length);
        textureIndex.Value = randomIndex;
    }

}


