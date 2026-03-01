using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Fabrication;

namespace FabConViz.Core
{
    /// <summary>
    /// Manages connector label overlays using TemporaryGraphicsManager.
    /// </summary>
    public static class ConnectorLabelService
    {
        /// <summary>
        /// Places color-coded labels at each connector position on the given FabricationPart.
        /// Returns the number of connectors labeled.
        /// </summary>
        public static int LabelConnectors(View view, FabricationPart fabPart)
        {
            var connMgr = fabPart.ConnectorManager;
            if (connMgr == null) return 0;

            var connectors = new List<Connector>();
            foreach (Connector c in connMgr.Connectors)
                connectors.Add(c);

            if (connectors.Count == 0) return 0;

            // Sort by Connector.Id to get deterministic C1/C2/C3/C4 ordering
            connectors = connectors.OrderBy(c => c.Id).ToList();

            // TODO: Place TemporaryGraphicsManager overlays at each connector origin
            // For prototype: use TaskDialog to dump connector info
            // For MVP: use TemporaryGraphicsManager.AddControl() with pre-rendered PNG icons

            return connectors.Count;
        }

        /// <summary>
        /// Clears all connector labels from the given view.
        /// </summary>
        public static void Clear(View view)
        {
            // TODO: TemporaryGraphicsManager.Clear() or individual RemoveControl()
            // Pending: verify Clear() scope — does it clear ALL temp graphics or only ours?
        }
    }
}
