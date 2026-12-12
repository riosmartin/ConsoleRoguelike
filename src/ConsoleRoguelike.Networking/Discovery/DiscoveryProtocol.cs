using ConsoleRoguelike.Networking.Messages;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace ConsoleRoguelike.Networking.Discovery;

/// <summary>
/// What discovery datagrams carry (the same JSON envelopes as connections, with the discovery messages only) and where searches are sent.
/// </summary>
public static class DiscoveryProtocol
{
    public static MessageSerializer CreateSerializer()
    {
        return new JsonMessageSerializer(new MessageTypes().Register<DiscoverGames>().Register<GameAnnouncement>());
    }

    /// <summary>
    /// Reads a datagram, or null if it isn't a discovery message: anything may arrive on a UDP port.
    /// </summary>
    public static object Read(MessageSerializer serializer, byte[] data, int maxSize)
    {
        if (data.Length > maxSize)
            return null;

        try
        {
            object message = serializer.Deserialize(data);
            return message is DiscoverGames or GameAnnouncement ? message : null;
        }
        catch (ProtocolException)
        {
            return null;
        }
    }

    /// <summary>
    /// Where a search goes on the port: the general broadcast address (which Windows only sends through one network), the broadcast address
    /// of every network this computer is on, and this computer itself, for hosts on it.
    /// </summary>
    public static List<IPEndPoint> GetSearchTargets(int port)
    {
        HashSet<IPAddress> addresses = new HashSet<IPAddress> { IPAddress.Broadcast, IPAddress.Loopback };
        try
        {
            foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up))
            {
                foreach (UnicastIPAddressInformation unicast in networkInterface.GetIPProperties().UnicastAddresses)
                {
                    if (unicast.Address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(unicast.Address) || unicast.IPv4Mask is null)
                        continue;

                    byte[] address = unicast.Address.GetAddressBytes();
                    byte[] mask = unicast.IPv4Mask.GetAddressBytes();
                    addresses.Add(new IPAddress(address.Select((x, i) => (byte)(x | ~mask[i])).ToArray()));
                }
            }
        }
        catch (NetworkInformationException)
        {
            //Without the list of networks the general broadcast address is still tried.
        }
        return addresses.Select(x => new IPEndPoint(x, port)).ToList();
    }
}
