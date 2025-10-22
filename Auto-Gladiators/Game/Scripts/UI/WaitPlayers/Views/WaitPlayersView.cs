using Modules.UI;
using TMPro;
using UnityEngine;

namespace Auto_Gladiators.Game.Scripts.UI.WaitPlayers
{
    public class WaitPlayersView : UIView
    {
        [SerializeField] private TextMeshProUGUI _readyConnectedText;

        public void SetReadyConnected(string value) => _readyConnectedText.text = value;
    }
}