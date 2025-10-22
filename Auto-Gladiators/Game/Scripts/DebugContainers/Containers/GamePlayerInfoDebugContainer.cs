using System.ComponentModel;
using Auto_Gladiators.Common.Scripts.Authentications;
using Auto_Gladiators.Common.Scripts.DebugContainers;
using SRDebugger;

namespace Auto_Gladiators.Game.Scripts.DebugContainers
{
    public sealed class GamePlayerInfoDebugContainer : DebugContainerBase
    {
        private readonly IAuth _auth;

        [TabName("Options")]
        [Sort(0)]
        [Category("Player")]
        [DisplayName(nameof(PlayerID))]
        public string PlayerID => _auth.PlayerId;

        public GamePlayerInfoDebugContainer(IAuth auth)
        {
            _auth = auth;
        }
    }
}