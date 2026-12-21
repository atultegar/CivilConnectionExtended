using CivilConnection.Interop.Wrappers;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class CorridorGoo : GH_Goo<CorridorWrapper>
    {
        public CorridorGoo()
        {
            
        }

        public CorridorGoo(CorridorWrapper corridor)
        {
            Value = corridor;
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "Corridor";

        public override string TypeDescription => "Civil 3D corridor";

        public override IGH_Goo Duplicate()
        {
            return new CorridorGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null Corridor";

            return $"Corridor: {Value.Name}";
        }
    }
}
