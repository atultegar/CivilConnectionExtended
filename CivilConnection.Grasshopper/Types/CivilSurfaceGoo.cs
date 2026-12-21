using CivilConnection.Interop.Wrappers;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class CivilSurfaceGoo : GH_Goo<CivilSurfaceWrapper>
    {
        public CivilSurfaceGoo()
        {
            
        }

        public CivilSurfaceGoo(CivilSurfaceWrapper surface)
        {
            Value = surface;
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "CivilSurface";

        public override string TypeDescription => "Civil 3D surface";

        public override IGH_Goo Duplicate()
        {
            return new CivilSurfaceGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null CivilSurface";

            return $"CivilSurface: {Value.Name}";
        }
    }
}
