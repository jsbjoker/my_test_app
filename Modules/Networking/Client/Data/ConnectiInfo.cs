namespace Modules.Networking
{
    public struct ClientConnectionInfo
    {
        public string Address { get; }
        public string Port { get; }
        public EConnectionMode Mode { get; }

        public ClientConnectionInfo(string address = "localhost", string port = "7777")
        {
            Address = address;
            Port = port;
            Mode = EConnectionMode.Client;
        }
    }
}