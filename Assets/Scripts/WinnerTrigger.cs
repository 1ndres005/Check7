using Photon.Pun;
using Photon.Realtime;
using ExitGames.Client.Photon;
using UnityEngine;

public class WinnerTrigger : MonoBehaviourPunCallbacks, IOnEventCallback
{
    private const byte WIN_EVENT = 1;

    private bool alreadyTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (alreadyTriggered) return;

        PhotonView pv = other.GetComponentInParent<PhotonView>();
        if (pv == null || !pv.IsMine) return;

        alreadyTriggered = true;

        // Enviar mi ActorNumber a TODOS
        PhotonNetwork.RaiseEvent(
            WIN_EVENT,
            PhotonNetwork.LocalPlayer.ActorNumber,
            new RaiseEventOptions { Receivers = ReceiverGroup.All },
            SendOptions.SendReliable
        );
    }

    public void OnEvent(EventData photonEvent)
    {
        if (photonEvent.Code != WIN_EVENT) return;

        int winnerActor = (int)photonEvent.CustomData;

        // ¿Yo soy el ganador?
        bool iWon = PhotonNetwork.LocalPlayer.ActorNumber == winnerActor;

        // Buscar el UIManager local y mostrar UI
        WinUIManager ui = FindObjectOfType<WinUIManager>();
        if (ui != null)
        {
            if (iWon) ui.ShowWin();
            else ui.ShowLose();
        }
    }

    void OnEnable() => PhotonNetwork.AddCallbackTarget(this);
    void OnDisable() => PhotonNetwork.RemoveCallbackTarget(this);
}
