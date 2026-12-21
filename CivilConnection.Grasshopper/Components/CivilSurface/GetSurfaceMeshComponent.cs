using System;
using System.Collections.Generic;
using CivilConnection.Grasshopper.Converters;
using CivilConnection.Grasshopper.Types;
using CivilConnection.Interop.Services;
using Grasshopper.Kernel;
using Rhino.Geometry;

namespace CivilConnection.Grasshopper.Components.CivilSurface
{
    public class GetSurfaceMeshComponent : GH_Component
    {
        private readonly CivilSurfaceService _civilSurfaceService;
        private readonly LandXmlService _landXmlService;

        /// <summary>
        /// Initializes a new instance of the GetSurfaceMeshComponent class.
        /// </summary>
        public GetSurfaceMeshComponent()
          : base(
                "Get Surface Mesh", 
                "Surface Mesh", 
                "Gets a Civil 3D surface as a Rhino mesh.", 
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
                "XML Path", 
                "X", 
                "Optional path to a Surface XML file. If empty, the surface is exported automatically.", 
                GH_ParamAccess.item); 
            
            pManager[1].Optional = true;
        }

        /// <summary>
        /// Registers all the output parameters for this component.
        /// </summary>
        protected override void RegisterOutputParams(GH_Component.GH_OutputParamManager pManager)
        {
            pManager.AddMeshParameter(
                "Mesh", 
                "M", 
                "Rhino mesh generated from the Civil 3D surface.", 
                GH_ParamAccess.item);
        }

        /// <summary>
        /// This is the method that actually does the work.
        /// </summary>
        /// <param name="DA">The DA object is used to retrieve from inputs and store in outputs.</param>
        protected override void SolveInstance(IGH_DataAccess DA)
        {
            CivilSurfaceGoo civilSurfaceGoo = null;
            string xmlPath = null;

            if (!DA.GetData(0, ref civilSurfaceGoo))
                return;

            if (civilSurfaceGoo == null || !civilSurfaceGoo.IsValid)
            {
                AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Surface is invalid.");
                return;
            }

            DA.GetData(1, ref  xmlPath);

            try
            {
                if (string.IsNullOrWhiteSpace(xmlPath))
                {
                    xmlPath = _civilSurfaceService.ExportSurfaceToXml(civilSurfaceGoo.Value);
                }

                var meshData = _landXmlService.ReadSurfaceXmlMesh(xmlPath, civilSurfaceGoo.Value.Name);

                if (meshData == null)
                {
                    AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Could not read surface mesh data.");

                    return;
                }

                var mesh = SurfaceConverter.ToRhinoMesh(meshData);

                if (mesh == null)
                {
                    AddRuntimeMessage(GH_RuntimeMessageLevel.Error, "Could not convert surface mesh data to a Rhino mesh.");

                    return;
                }

                DA.SetData(0, mesh);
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
            get { return new Guid("6372BC27-EBC9-454C-8D3F-B09E2380AEBE"); }
        }
    }
}