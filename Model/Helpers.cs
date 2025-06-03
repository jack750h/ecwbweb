using System;
using System.Net;

namespace Model
{
    public static class IpAddressHelper
    {
        public static string NormalizeToIPv4(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress))
                return ipAddress;

            if (IPAddress.TryParse(ipAddress, out IPAddress ip))
            {
                if (ip.Equals(IPAddress.IPv6Loopback))
                {
                    return IPAddress.Loopback.ToString();
                }

                if (ip.IsIPv4MappedToIPv6)
                {
                    return ip.MapToIPv4().ToString();
                }
            }

            return ipAddress;
        }
    }
}
