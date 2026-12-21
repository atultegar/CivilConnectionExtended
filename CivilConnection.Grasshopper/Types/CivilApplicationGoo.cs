using CivilConnection.Grasshopper.Application;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class CivilApplicationGoo : GH_Goo<CivilApplication>
    {
        public CivilApplicationGoo()
        {
            
        }

        public CivilApplicationGoo(CivilApplication value)
        {
            Value = value;
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "Civil Application";

        public override string TypeDescription => "CivilConnection Civil 3D application.";

        public override IGH_Goo Duplicate()
        {
            return new CivilApplicationGoo(Value);
        }

        public override string ToString()
        {
            return Value == null
                ? "Null Civil Application"
                : $"CivilApplication {Value.Version} (ActiveDocument = {Value.ActiveDocument.Name})";
        }
    }
}
