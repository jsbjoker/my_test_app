using System;

namespace Modules.Networking
{
    [Flags]
    public enum EConnectionMode
    {
        Client = 1 << 0,
        Server = 1 << 1,
        Host = Client | Server
    }
}