using CivilConnection.Interop.Wrappers;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Types
{
    public class ProfileGoo : GH_Goo<ProfileWrapper>
    {
        public ProfileGoo()
        {
            
        }

        public ProfileGoo(ProfileWrapper profile)
        {
            Value = profile;
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "Civil Profile";

        public override string TypeDescription => "Civil 3D alignment profile.";

        public override IGH_Goo Duplicate()
        {
            return new ProfileGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null Civil Profile";

            return $"Profile: {Value.DisplayName}";
        }
    }
}
