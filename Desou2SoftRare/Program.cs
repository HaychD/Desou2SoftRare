using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Titanium.Web.Proxy;
using Titanium.Web.Proxy.EventArguments;
using Titanium.Web.Proxy.Models;

namespace Desou2SoftRare
{
    internal class Program
    {

        private static ProxyServer proxyServer;
        private static string[] itemData = new string[] { };

        static void Main(string[] args) => RunBotAsync().GetAwaiter().GetResult();

        private static void CloseProxyServer()
        {
            proxyServer.BeforeResponse -= ProxyServer_BeforeResponse;
            proxyServer.Stop();
        }

        public static async Task RunBotAsync()
        {
            Console.Title = "Desou2SoftRare | HD/Des | Es | Anna | Mila";

            proxyServer = new ProxyServer(true)
            {
                ForwardToUpstreamGateway = true
            };

            Console.WriteLine("#########################\nHello! Welcome to this lovely tool for MSP2.\nIt will allow you to enter any ItemID following\nwith HTML color codes to set colors on such items.\n#########################\n\nTo get started, please enter below the ItemIDs following the color codes in\nthis order: ItemID:#ColorCode,#ColorCode|ItemID:#ColorCode,#ColorCode ...\n");
            // Have user set item data and grab it for later
            Console.Write("Item Data: ");
            string dtc = Console.ReadLine();

            if(!dtc.Contains(":"))
            {
                Console.WriteLine("Invalid item data set.\nPress any key to close ...");
                Console.Read();
                Environment.Exit(1);
            }

            itemData = dtc.Split('|');
            Console.WriteLine("\nStarting Proxy Server ...");
            proxyServer.DisableAllSystemProxies();

            proxyServer.BeforeResponse += ProxyServer_BeforeResponse;
            var explicitEndPoint = new ExplicitProxyEndPoint(IPAddress.Any, 8002, true);
            proxyServer.AddEndPoint(explicitEndPoint);
            proxyServer.Start();

            proxyServer.SetAsSystemHttpProxy(explicitEndPoint);
            proxyServer.SetAsSystemHttpsProxy(explicitEndPoint);

            Console.WriteLine("\nYou are all set! Please make sure cache is cleared & login to MSP2.\nOnce we detect your inventory, you can open your dressroom and apply the items you wanted!\nWaiting for inventory ...");

            await Task.Delay(-1);
        }

        private static async Task ProxyServer_BeforeResponse(object sender, SessionEventArgs sess)
        {
            try
            {
                if(!sess.HttpClient.Request.Url.Contains("mspapis"))
                    return;

                if(sess.HttpClient.Request.Url.Contains("profileinventory") && sess.HttpClient.Request.Url.Contains("inventory/items?"))
                {
                    var itemInven = new List<object>();

                    for(var i = 0; i < itemData.Length; i++)
                        if(!string.IsNullOrEmpty(itemData[i]))
                        {
                            var itemID = itemData[i].Split(':')[0];
                            var colorCodes = itemData[i].Split(':')[1];

                            itemInven.Add(new { id = Convert.ToBase64String(Encoding.UTF8.GetBytes(new Random().Next().ToString())).Trim(new char[] { '=' }), objectId = itemID, itemId = itemID, objectSource = "curatedcontentitemtemplates", itemSource = "curatedcontentitemtemplates",
                            metadata = new { added = "2022-08-02T02:17:38.519+00:00" }, additionalData = new { NebulaData = new { Colors = colorCodes } }, tags = new object[] { new { id = "60", source = "curatedcontentitemtemplates" }, new { id = "55", source = "curatedcontentitemtemplates" }, new { id = "138", source = "curatedcontentitemtemplates" }, new { id = "153", source = "curatedcontentitemtemplates" }, new { id = "286", source = "curatedcontentitemtemplates" } } });
                        }

                    //Console.WriteLine(JsonConvert.SerializeObject(itemInven.ToArray()));
                    sess.SetResponseBodyString(JsonConvert.SerializeObject(itemInven.ToArray()));
                    CloseProxyServer();
                    Console.WriteLine("\nDone! <3 Enjoy your items.");
                }

                await Task.CompletedTask;
            }
            catch(Exception x) { Console.WriteLine(x); }
        }
    }
}
