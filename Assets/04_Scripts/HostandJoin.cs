using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HostandJoin : MonoBehaviour
{
    public void HostButton()
    {
        if (NetworkManager.Singleton.StartHost())
        {
            NetworkManager.Singleton.SceneManager.LoadScene(
                   "GameScene",
                   LoadSceneMode.Single
               );
        }
    }

    public void JoinButton()
    {
        NetworkManager.Singleton.StartClient();
    }
}
