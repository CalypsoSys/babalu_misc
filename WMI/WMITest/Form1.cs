using Microsoft.Web.Administration;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WMITest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var summary = new StringBuilder();
            try
            {
                var scope = new ManagementScope(@"\\.\root\cimv2");
                using (var searcher = new ManagementObjectSearcher(scope,
                    new ObjectQuery("SELECT NumberOfLogicalProcessors FROM Win32_ComputerSystem")))
                using (var systems = searcher.Get())
                {
                    foreach (var system in systems)
                    {
                        using (system)
                            summary.AppendLine("Logical processors = " + system["NumberOfLogicalProcessors"]);
                    }
                }
            }
            catch (Exception error)
            {
                summary.AppendLine("Local WMI unavailable (" + error.GetType().Name + ")");
            }

            // These classes use the optional IIS 6 WMI compatibility provider.
            var iis = new ManagementScope(@"\\.\root\MicrosoftIISv2");
            string[] classes = {
                "IIsWebServer", "IIsWebInfoSetting", "IIsWebDirectorySetting",
                "IIsWebServiceSetting", "IIsWebServerSetting", "IIsWebVirtualDirSetting",
                "IIsApplicationPoolSetting"
            };
            foreach (var className in classes)
            {
                try
                {
                    using (var searcher = new ManagementObjectSearcher(iis,
                        new ObjectQuery("SELECT Name FROM " + className)))
                    using (var items = searcher.Get())
                    {
                        summary.AppendLine(className + " count = " + items.Count);
                    }
                }
                catch (ManagementException error)
                {
                    summary.AppendLine(className + " unavailable (" + error.ErrorCode + ")");
                    if (error.ErrorCode == ManagementStatus.InvalidNamespace) break;
                }
                catch (Exception error)
                {
                    summary.AppendLine("IIS WMI unavailable (" + error.GetType().Name + ")");
                    break;
                }
            }

            // Report totals without dumping IIS configuration or connection strings.
            try
            {
                using (var server = new ServerManager())
                {
                    int bindings = 0, applications = 0, directories = 0;
                    foreach (Site site in server.Sites)
                    {
                        bindings += site.Bindings.Count;
                        applications += site.Applications.Count;
                        foreach (Microsoft.Web.Administration.Application application in site.Applications)
                            directories += application.VirtualDirectories.Count;
                    }
                    summary.AppendLine("Sites = " + server.Sites.Count);
                    summary.AppendLine("Application pools = " + server.ApplicationPools.Count);
                    summary.AppendLine("Bindings = " + bindings);
                    summary.AppendLine("Applications = " + applications);
                    summary.AppendLine("Virtual directories = " + directories);
                }
            }
            catch (Exception error)
            {
                summary.AppendLine("Local IIS unavailable (" + error.GetType().Name + ")");
            }

            MessageBox.Show(this, summary.ToString(), "Local WMI and IIS");
        }
    }
}
