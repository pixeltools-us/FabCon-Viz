using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Fabrication;
using Autodesk.Revit.UI;
using FabConViz.Core;
using Pixeltools.Shared.Diagnostics;
using Pixeltools.Shared.Revit;

namespace FabConViz.Commands
{
    /// <summary>
    /// Displays color-coded C1/C2/C3/C4 labels at connector positions
    /// on selected Fabrication Parts.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class IdentifyConnectorsCommand : ExternalCommand
    {
        public override void Execute()
        {
            var uidoc = UiApplication.ActiveUIDocument;
            if (uidoc == null) return;
            var doc = uidoc.Document;

            try
            {
                // Get selected FabricationParts, or prompt user to select
                var fabParts = GetFabricationParts(uidoc, doc);
                if (fabParts.Count == 0)
                {
                    TaskDialog.Show("FabCon Viz", "No Fabrication Parts selected.");
                    return;
                }

                // Clear previous labels
                ConnectorLabelService.Clear(uidoc.ActiveView);

                // Place labels on all connectors
                int totalConnectors = 0;
                foreach (var fabPart in fabParts)
                {
                    totalConnectors += ConnectorLabelService.LabelConnectors(
                        uidoc.ActiveView, fabPart);
                }

                // TODO: StatusBar feedback — "Labeled N connectors on M parts"
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                // User pressed Escape during selection — normal exit
            }
            catch (Exception ex)
            {
                if (ErrorLogger.IsInitialized)
                    ErrorLogger.Instance.Log(ex, "IdentifyConnectorsCommand.Execute");
                TaskDialog.Show("FabCon Viz — Error",
                    $"An unexpected error occurred:\n\n{ex.GetType().Name}: {ex.Message}");
            }
        }

        private static List<FabricationPart> GetFabricationParts(UIDocument uidoc, Document doc)
        {
            // Check pre-selection first
            var selectedIds = uidoc.Selection.GetElementIds();
            if (selectedIds.Count > 0)
            {
                return selectedIds
                    .Select(id => doc.GetElement(id))
                    .OfType<FabricationPart>()
                    .ToList();
            }

            // No pre-selection — prompt user
            var refs = uidoc.Selection.PickObjects(
                Autodesk.Revit.UI.Selection.ObjectType.Element,
                new FabPartSelectionFilter(),
                "Select Fabrication Parts (Escape to cancel)");

            return refs
                .Select(r => doc.GetElement(r.ElementId))
                .OfType<FabricationPart>()
                .ToList();
        }
    }
}
