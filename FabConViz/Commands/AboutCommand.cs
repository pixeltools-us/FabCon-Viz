using System.Reflection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Pixeltools.Shared.Revit;

namespace FabConViz.Commands
{
    /// <summary>
    /// Shows the About dialog with version and support info.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class AboutCommand : ExternalCommand
    {
        public override void Execute()
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            TaskDialog.Show("About FabCon Viz",
                $"FabCon Viz v{version.Major}.{version.Minor}.{version.Build}\n\n" +
                "Fabrication Connector Visualizer\n" +
                "Free tool by Pixeltools\n" +
                "https://pixeltools.us\n\n" +
                "Show C1/C2/C3/C4 connector labels on Fabrication Parts.\n\n" +
                "Privacy Policy: https://pixeltools.us/privacy");
        }
    }
}
