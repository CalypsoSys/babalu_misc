using System.Management;

var scope1 = new ManagementScope(@"\\.\root\cimv2");

using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(scope1,
    new ObjectQuery("SELECT Manufacturer, Model, TotalPhysicalMemory FROM Win32_ComputerSystem")))
{
    foreach (var item in searcher.Get())
    {
        foreach (var prop in item.Properties)
        {
            Console.WriteLine("{0} - {1}", prop.Name, prop.Value);
        }
    }
}
