using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetSurfaceTrianglesComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;
        private readonly LandXmlService _landXmlService;

        /// <summary>
        /// Initializes a new instance of the GetSurfaceTrianglesComponent class.
        /// </summary>
        public GetSurfaceTrianglesComponent()
          : base(
                "Get Surface Triangles",
                "Surface Triangles",
                "Gets the triangular faces of a Civil 3D surface.",
                "CivilConnection", 
                "Surface")
        {
            _civilSurfaceService = new CivilSurfaceService();
            _landXmlService = new LandXmlService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Surface",
                "S",
                "Civil 3D surface.",
                GH_ParamAccess.item);

            pManager.AddTextParameter(
                "LandXML Path",
                "XML",
                "Optional LandXML file containing the surface. Leave empty to export the surface automatically.",
                GH_ParamAccess.item);

            pManager[1].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddBrepParameter(
                "Triangles",
                "T",
                "Triangular surfaces of the Civil 3D surface.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilSurfaceGoo surfaceGoo = null;
            string landXmlPath = null;

            if (!DA.GetData(0, ref surfaceGoo))
                return;

            DA.GetData(1, ref landXmlPath);

            if (surfaceGoo == null || !surfaceGoo.IsValid)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    "Invalid Civil 3D surface.");

                return;
            }

            var surface = surfaceGoo.Value;

            try
            {
                if (landXmlPath  == null)
                {
                    landXmlPath = _civilSurfaceService.ExportSurfaceToXml(surfaceGoo.Value);
                }

                var triangles = _landXmlService.ReadSurfaceXmlTriangles(landXmlPath, surface.Name);

                var surfaces = triangles
                    .Select(SurfaceConverter.ToBrep)
                    .Where(x => x != null)
                    .ToList();

                DA.SetDataList(0, surfaces);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(
                    GH_RuntimeMessageLevel.Error,
                    $"Failed to get surface triangles: {ex.Message}");
            }
        }

        /// <summary>
        /// Provides an Icon for the component.
        /// </summary>
        protected override System.Drawing.Bitmap Icon => Properties.Resources.Surface;

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("874A13E7-8B43-4180-ACB6-07C161C77F5F"); }
        }
    }
}