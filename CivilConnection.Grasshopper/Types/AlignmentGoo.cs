using CivilConnection.Interop.Wrappers;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class AlignmentGoo : GH_Goo<AlignmentWrapper>
    {
        public AlignmentGoo()
        {
            
        }

        public AlignmentGoo(AlignmentWrapper alignment)
        {
            Value = alignment;
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "Alignment";

        public override string TypeDescription => "Civil 3D alignment";

        public override IGH_Goo Duplicate()
        {
            return new AlignmentGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null Alignment";

            return $"Alignment: {Value.Name}";
        }
    }
}
