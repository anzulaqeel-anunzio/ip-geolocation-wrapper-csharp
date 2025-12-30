# IP Geolocation Wrapper (C#)

A .NET Class Library for fetching geolocation data from [ip-api.com](https://ip-api.com).

## Features

-   **Get Geolocation**: Retrieve country, city, ISP, lat/lon, and timezone for an IP address.
-   **No API Key Needed**: Uses the free tier of ip-api.com (limited to 45 requests/minute).
-   **Strongly Typed**: Returns a C# object with all available fields.
-   **Async/Await**: Built with `HttpClient` for non-blocking I/O.

## Installation

Add the project reference or compile as a DLL.

## Usage

```csharp
using System;
using System.Threading.Tasks;
using Anunzio.IpGeolocation;

class Program
{
    static async Task Main(string[] args)
    {
        var client = new GeoClient();
        
        try
        {
            // Get info for Google's public DNS
            var info = await client.GetIpInfoAsync("8.8.8.8");
            
            Console.WriteLine($"IP: {info.Query}");
            Console.WriteLine($"City: {info.City}, {info.Country}");
            Console.WriteLine($"ISP: {info.Isp}");
            Console.WriteLine($"Timezone: {info.Timezone}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
```

## Contact

Developed for Anunzio International by Anzul Aqeel.
Contact +971545822608 or +971585515742.

## License

MIT


---
### 🔗 Part of the "Ultimate Utility Toolkit"
This tool is part of the **[Anunzio International Utility Toolkit](https://github.com/anzulaqeel-anunzio/ultimate-utility-toolkit)**.
Check out the full collection of **180+ developer tools, scripts, and templates** in the master repository.

Developed for Anunzio International by Anzul Aqeel.
