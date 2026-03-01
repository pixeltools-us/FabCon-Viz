using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Fabrication;
using Autodesk.Revit.UI.Selection;

namespace FabConViz.Core
{
    /// <summary>
    /// Selection filter that only allows FabricationPart elements.
    /// </summary>
    public class FabPartSelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem) => elem is FabricationPart;
        public bool AllowReference(Reference reference, XYZ position) => false;
    }
}
