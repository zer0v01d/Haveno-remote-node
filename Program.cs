using Manta.Remote.Helpers;
using Manta.Remote.Services;

DaemonService daemonService = new();
TorService torService = new();
/*
//downloads daemon.jar and make it executable
await daemonService.GetHavenoAsync();

await torService.EnsureTorInstalledAsync();

torService.SetupHiddenService();

await torService.StartHiddenServiceAsync();

var password = PasswordHelper.GetPassword();
var host = torService.GetOnionAddress();

QrCodeHelper.PrintExternalIpAddressAndPassword(host, password);

//runs downloaded daemon.jar
var daemonTask = Task.Run(() => daemonService.StartDaemonAsync(password));
*/
var proxyTask = Task.Run(daemonService.StartReverseProxyAsync);
await proxyTask;
//Task.WaitAny([proxyTask, daemonTask]);