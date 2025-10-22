namespace Auto_Gladiators.Common.Scripts.GameStateMachine
{
    public class CmdArgsProvider : IArgsProvider
    {
        public string[] GetArgs()
        {
            return System.Environment.GetCommandLineArgs();
        }
    }
}