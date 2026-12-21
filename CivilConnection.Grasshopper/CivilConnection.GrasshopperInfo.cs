using Grasshopper;
using Grasshopper.Kernel;
using System;
using System.Drawing;

namespace CivilConnection.Grasshopper
{
    public class CivilConnection_GrasshopperInfo : GH_AssemblyInfo
    {
        public override string Name => "CivilConnection.Grasshopper";

        //Return a 24x24 pixel bitmap to represent this GHA library.
        public override Bitmap Icon => null;

        //Return a short string describing the purpose of this GHA library.
        public override string Description => "";

        public override Guid Id => new Guid("5824800a-cddd-4b5a-9c2b-bc7a921ba21f");

        //Return a string identifying you or your company.
        public override string AuthorName => "";

        //Return a string representing your preferred contact details.
        public override string AuthorContact => "";

        //Return a string representing the version.  This returns the same version as the assembly.
        public override string AssemblyVersion => GetType().Assembly.GetName().Version.ToString();
    }
}