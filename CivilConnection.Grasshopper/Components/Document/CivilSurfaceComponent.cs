using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.Document
{
    public class CivilSurfaceComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;
        /// <summary>
        /// Initializes a new instance of the CivilSurfaceComponent class.
        /// </summary>
        public CivilSurfaceComponent()
          : base(
                "Get Surfaces", 
                "Surfaces",
                "Get surface(s) from a Civil 3D document.",
                "CivilConnection",
                "Document")
        {
            _civilSurfaceService = new CivilSurfaceService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Document",
                "Doc",
                "Civil 3D document.",
                GH_ParamAccess.item);

            pManager.AddTextParameter(
                "Name",
                "N",
                "Surface name. Leave empty to return all surfaces.",
                GH_ParamAccess.item,
                "");

            pManager[1].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Surfaces",
                "S",
                "Civil 3D surfaces.",
                GH_ParamAccess.list);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilDocumentGoo documentGoo = null;
            string name = string.Empty;

            if (!DA.GetData(0, ref documentGoo))
                return;

            DA.GetData(1, ref name);

            if (documentGoo == null || !documentGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D document.");
                return;
            }

            try
            {
                var surfaces = _civilSurfaceService.GetSurfaces(
                    documentGoo.Value,
                    string.IsNullOrWhiteSpace(name)
                        ? null
                        : name);

                if (surfaces == null || surfaces.Count == 0)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        AddRuntimeMessage(GH_RuntimeMessageLevel.Warning, $"Surface '{name}' was not found.");
                    }

                    DA.SetDataList(0, Enumerable.Empty<CivilSurfaceGoo>());

                    return;
                }

                var output = surfaces
                    .Select(x => new CivilSurfaceGoo(x))
                    .ToList();

                DA.SetDataList(0, output);
            }
            catch (Exception ex)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, ex.Message);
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
            get { return new Guid("DA715708-1043-4904-9DC1-1C4D71955AE4"); }
        }
    }
}