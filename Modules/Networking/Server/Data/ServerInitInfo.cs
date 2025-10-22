using System;

namespace Modules.Networking
{
    public struct ServerInitInfo
    {
        public string Address { get; }
        public string Port { get; }
        public EConnectionMode ServerMode { get; }
        public int MaxConnections { get; }

        public ServerInitInfo(string address = "localhost", string port = "7777", EConnectionMode serverMode = EConnectionMode.Server, int maxConnections = 2)
        {
            if (serverMode == EConnectionMode.Client)
                throw new ArgumentException("Incorrect mode for server", nameof(serverMode));
            Address = address;
            Port = port;
            ServerMode = serverMode;
            MaxConnections = maxConnections;
        }
    }
}