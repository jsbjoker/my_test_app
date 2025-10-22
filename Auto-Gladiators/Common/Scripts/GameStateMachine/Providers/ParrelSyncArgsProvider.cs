using ParrelSync;

namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class ParrelSyncArgsProvider : IArgsProvider
    {
        public string[] GetArgs()
        {
            return ClonesManager.IsClone() ? ClonesManager.GetArgument().Split(":") : new[] { Arguments.Client };
        }
    }
}