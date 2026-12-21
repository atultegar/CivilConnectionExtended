using CivilConnection.Contracts.Models.Civil;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class FeaturelineGoo : GH_Goo<FeaturelineData>
    {
        public FeaturelineGoo()
        {
            
        }

        public FeaturelineGoo(FeaturelineData data)
        {
            Value = data;    
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "Corridor Featureline";

        public override string TypeDescription => "Civil 3D corridor Featureline";

        public override IGH_Goo Duplicate()
        {
            return new FeaturelineGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null Corridor Featureline";

            return $"Featureline: {Value.ToString()}";
        }
    }
}
