// See https://aka.ms/new-console-template for more information
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

Main();

static void Main()
{
    // 入力するサブネットマスク
    string subnetMask = "255.255.255.0";

    // 自PCのIPv4アドレスを取得
    IPAddress localAddress = GetLocalIPv4Address();

    if (localAddress == null)
    {
        Console.WriteLine("IPv4アドレスを取得できませんでした。");
        return;
    }

    IPAddress maskAddress = IPAddress.Parse(subnetMask);

    // ネットワークアドレスを算出
    byte[] ipBytes = localAddress.GetAddressBytes();
    byte[] maskBytes = maskAddress.GetAddressBytes();

    byte[] networkBytes = new byte[4];

    for (int i = 0; i < 4; i++)
    {
        networkBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
    }

    // ブロードキャストアドレスを算出
    byte[] broadcastBytes = new byte[4];

    for (int i = 0; i < 4; i++)
    {
        broadcastBytes[i] = (byte)(networkBytes[i] | ~maskBytes[i]);
    }

    uint network = ToUInt32(networkBytes);
    uint broadcast = ToUInt32(broadcastBytes);

    Console.WriteLine($"Local IP : {localAddress}");
    Console.WriteLine($"Subnet   : {subnetMask}");
    Console.WriteLine($"Network  : {new IPAddress(networkBytes)}");
    Console.WriteLine($"Broadcast: {new IPAddress(broadcastBytes)}");

    Console.WriteLine("\n--- IP Address List ---");

    // ホストIPアドレスを列挙
    for (uint address = network + 1; address < broadcast; address++)
    {
        byte[] addressBytes = BitConverter.GetBytes(address);

        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(addressBytes);
        }

        IPAddress hostAddress = new IPAddress(addressBytes);
        Console.WriteLine(hostAddress);
    }
}

/// <summary>
/// 自PCのIPv4アドレスを取得する
/// </summary>
static IPAddress GetLocalIPv4Address()
{
    foreach (NetworkInterface networkInterface
             in NetworkInterface.GetAllNetworkInterfaces())
    {
        if (networkInterface.OperationalStatus != OperationalStatus.Up)
        {
            continue;
        }

        if (networkInterface.NetworkInterfaceType ==
            NetworkInterfaceType.Loopback)
        {
            continue;
        }

        foreach (UnicastIPAddressInformation address
                 in networkInterface.GetIPProperties().UnicastAddresses)
        {
            if (address.Address.AddressFamily == AddressFamily.InterNetwork)
            {
                return address.Address;
            }
        }
    }

    return null;
}

/// <summary>
/// IPv4アドレスをUInt32に変換する
/// </summary>
static uint ToUInt32(byte[] bytes)
{
    return ((uint)bytes[0] << 24)
         | ((uint)bytes[1] << 16)
         | ((uint)bytes[2] << 8)
         | bytes[3];
}