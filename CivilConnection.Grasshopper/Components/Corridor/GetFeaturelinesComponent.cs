using System;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Grasshopper.Kernel.Data;
using Grasshopper.Kernel.Types;

namespace CivilConnection.Grasshopper.Components.Corridor
{
    public class GetFeaturelinesComponent : GH_Component
    {
        private readonly CorridorService _corridorService;
        /// <summary>
        /// Initializes a new instance of the GetFeaturelinesComponent class.
        /// </summary>
        public GetFeaturelinesComponent()
          : base(
                "Get Featurelines", 
                "Featurelines",
                "Gets featurelines from a Civil 3D corridor.",
                "CivilConnection", 
                "Corridor")
        {
            _corridorService = new CorridorService();
        }

        /// <summary>
        /// Registers all the input parameters for this component.
        /// </summary>
        protected override void RegisterInputParams(GH_Component.GH_InputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Corridor",
                "C",
                "Civil 3D corridor.",
                GH_ParamAccess.item);
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddGenericParameter(
                "Featurelines",
                "F",
                "Civil 3D corridor featurelines",
                GH_ParamAccess.tree);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CorridorGoo corridorGoo = null;

            if (!DA.GetData(0, ref corridorGoo))
                return;

            if (corridorGoo == null || !corridorGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Invalid Civil 3D corridor.");
                return;
            }

            try
            {
                var corridor = corridorGoo.Value;

                var featurelines = _corridorService.GetFeaturelines(corridor);

                var tree = new GH_Structure<IGH_Goo>();

                for (int baselineIndex = 0; baselineIndex < featurelines.Count; baselineIndex++)
                {
                    var baseline = featurelines[baselineIndex];

                    for (int regionIndex = 0;  regionIndex < baseline.Count; regionIndex++)
                    {
                        var region = baseline[regionIndex];

                        var path = new GH_Path(baselineIndex, regionIndex);

                        foreach (var featureline in region)
                        {
                            tree.Append(new FeaturelineGoo(featureline), path);
                        }
                    }
                }

                DA.SetDataTree(0, tree);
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
            get { return new Guid("8858D1ED-9306-45A4-9D65-EE15429398DA"); }
        }
    }
}