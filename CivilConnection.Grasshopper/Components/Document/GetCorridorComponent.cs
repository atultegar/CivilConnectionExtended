using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using System;
using System.Linq;

namespace CivilConnection.Grasshopper.Components.Document
{
    public class GetCorridorComponent : GH_Component
    {
        private readonly CorridorService _corridorService;
        /// <summary>
        /// Initializes a new instance of the GetCorridorComponent class.
        /// </summary>
        public GetCorridorComponent()
          : base(
                "GetCorridors", 
                "Corridors",
                "Get all corridors from a Civil 3D document.",
                "CivilConnection",
                "Document")
        {
            _corridorService = new CorridorService();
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
                "Corridor name. Leave empty to return all corridors.",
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
                "Corridors",
                "C",
                "Civil 3D alignments.",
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
                var corridors = _corridorService.GetCorridors(
                    documentGoo.Value,
                    string.IsNullOrWhiteSpace(name)
                        ? null
                        : name);

                if (corridors == null || corridors.Count == 0)
                {
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        AddRuntimeMessage(GH_RuntimeMessageLevel.Warning, $"Corridor '{name}' was not found.");
                    }

                    DA.SetDataList(0, Enumerable.Empty<CorridorGoo>());

                    return;
                }

                var output = corridors
                    .Select(x => new CorridorGoo(x))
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
        protected override System.Drawing.Bitmap Icon => Properties.Resources.Corridor;

        /// <summary>
        /// Gets the unique ID for this component. Do not change this ID after release.
        /// </summary>
        public override Guid ComponentGuid
        {
            get { return new Guid("5C846CD4-7B80-4339-B6EC-085F9574D0C9"); }
        }
    }
}