using CivilConnection.Interop.Wrappers;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class CivilDocumentGoo : GH_Goo<DocumentWrapper>
    {
        public CivilDocumentGoo()
        {
            
        }
        public CivilDocumentGoo(DocumentWrapper document)
        {
            Value = document;
        }
        public override bool IsValid => Value != null;

        public override string TypeName => "Civil Document";

        public override string TypeDescription => "Civil 3D document.";

        public override IGH_Goo Duplicate()
        {
            return new CivilDocumentGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null Civil Document";

            return $"Civil Document: {Value.Name}";
        }
    }
}
