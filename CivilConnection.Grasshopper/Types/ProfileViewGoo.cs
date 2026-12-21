using CivilConnection.Interop.Wrappers;
using Grasshopper.Kernel.Types;
using System;

namespace CivilConnection.Grasshopper.Types
{
    public class ProfileViewGoo : GH_Goo<ProfileViewWrapper>
    {
        public ProfileViewGoo()
        {
            
        }

        public ProfileViewGoo(ProfileViewWrapper profileView)
        {
            Value = profileView;
        }

        public override bool IsValid => Value != null;

        public override string TypeName => "Civil Profile View";

        public override string TypeDescription => "Civil 3D profile view associated with an alignment.";

        public override IGH_Goo Duplicate()
        {
            return new ProfileViewGoo(Value);
        }

        public override string ToString()
        {
            if (Value == null)
                return "Null Civil Profile View";

            return $"Profile View: {Value.DisplayName}";
        }
    }
}
