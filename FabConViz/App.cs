using System;
using System.Reflection;
using Autodesk.Revit.UI;
using Pixeltools.Shared.Diagnostics;
using Pixeltools.Shared.Revit;

namespace FabConViz
{
    /// <summary>
    /// FabCon Viz — Revit Add-in
    /// Registers ribbon buttons for connector label overlay.
    /// </summary>
    public class App : ExternalApplication
    {
        public override void OnStartup()
        {
            // ── ErrorLogger ────────────────────────────────────────────
            try
            {
                var version = Assembly.GetExecutingAssembly().GetName().Version;
                ErrorLogger.Initialize("FabConViz",
                    $"{version.Major}.{version.Minor}.{version.Build}");
            }
            catch { /* ErrorLogger failure must not block startup */ }

            // ── Ribbon ─────────────────────────────────────────────────
            RibbonPanel panel = Application.CreatePanel("Fabrication");

            var identifyBtn = panel.AddPushButton<Commands.IdentifyConnectorsCommand>(
                "FabCon\nViz");
            if (identifyBtn != null)
            {
                try
                {
                    identifyBtn
                        .SetImage("pack://application:,,,/FabConViz;component/Resources/icon16.png")
                        .SetLargeImage("pack://application:,,,/FabConViz;component/Resources/icon32.png");
                }
                catch { /* icon load failure must not block startup */ }
                identifyBtn
                    .SetToolTip("Show C1/C2/C3/C4 labels on selected Fabrication Parts")
                    .SetLongDescription(
                        "Displays color-coded connector index labels at each connector " +
                        "position on the selected Fabrication Parts. Labels persist until " +
                        "cleared or the command is run again.");
            }

            var clearBtn = panel.AddPushButton<Commands.ClearLabelsCommand>("Clear\nLabels");
            if (clearBtn != null)
            {
                clearBtn
                    .SetToolTip("Remove all connector labels from the view")
                    .SetLongDescription("Clears all connector identifier labels placed by this tool.");
            }

            panel.AddPushButton<Commands.AboutCommand>("About")
                ?.SetToolTip("About FabCon Viz — version, diagnostics, and support info");
        }

        public override void OnShutdown()
        {
            // No cleanup needed — TemporaryGraphicsManager handles its own lifecycle
        }
    }
}
