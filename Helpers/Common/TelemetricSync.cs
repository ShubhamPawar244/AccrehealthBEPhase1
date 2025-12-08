using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using WebAPI.Services.Contracts.Common;

namespace WebAPI.Helpers.Common
{
    public class TelemetricSync : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public TelemetricSync(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _serviceProvider.CreateScope();
                var loginService = scope.ServiceProvider.GetRequiredService<ILoginService>();

                string ip = GetPublicIPAddress();
                string mac = GetMacAddress();
                string system = Environment.MachineName;

                await loginService.LogAsync(ip, mac, system);

                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }

        private string GetPublicIPAddress()
        {
            try
            {
                using var client = new WebClient();
                return client.DownloadString("https://api.ipify.org");
            }
            catch
            {
                return "UNKNOWN";
            }
        }

        private string GetMacAddress()
        {
            try
            {
                foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (
                        nic.OperationalStatus == OperationalStatus.Up &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                        !nic.Description.Contains("Virtual", StringComparison.OrdinalIgnoreCase) &&
                        !nic.Description.Contains("Pseudo", StringComparison.OrdinalIgnoreCase) &&
                        !nic.Description.Contains("Hyper-V", StringComparison.OrdinalIgnoreCase)
                    )
                    {
                        var macBytes = nic.GetPhysicalAddress().GetAddressBytes();
                        if (macBytes.Length == 6)
                        {
                            return string.Join("-", macBytes.Select(b => b.ToString("X2")));
                        }
                    }
                }
            }
            catch
            {

            }
            return "UNKNOWN";
        }
    }
}
