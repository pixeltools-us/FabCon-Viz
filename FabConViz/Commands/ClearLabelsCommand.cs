using Autodesk.Revit.Attributes;
using Pixeltools.Shared.Revit;

namespace FabConViz.Commands
{
    /// <summary>
    /// Clears all connector identifier labels from the active view.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    public class ClearLabelsCommand : ExternalCommand
    {
        public override void Execute()
        {
            var uidoc = UiApplication.ActiveUIDocument;
            if (uidoc == null) return;

            Core.ConnectorLabelService.Clear(uidoc.ActiveView);
        }
    }
}
