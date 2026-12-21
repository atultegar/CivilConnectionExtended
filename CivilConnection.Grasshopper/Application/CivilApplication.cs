using CivilConnection.Interop.Context;
using CivilConnection.Interop.Services;
using CivilConnection.Interop.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CivilConnection.Grasshopper.Application
{
    public class CivilApplication
    {
        private readonly CivilContext _context;
        private readonly DocumentService _documentService;

        public IList<DocumentWrapper> Documents { get; private set; }

        public DocumentWrapper ActiveDocument { get; private set; }

        public string Version => _context?.Host?.VersionInfo.Version;

        public string AcadVersion => _context?.Host?.VersionInfo.AutoCADVersion;

        public string CivilVersion => _context?.Host?.VersionInfo.CivilVersion;

        public CivilApplication(string version = null)
        {
            //Utils.InitializeLog();

            try
            {
                _context = SelectContext(version);

                if (_context == null)
                    throw new Exception("No running Civil 3D instance found.");

                _documentService = new DocumentService();

                Initialize();
            }
            catch (Exception ex)
            {
                throw new Exception("Could not connect to a running Civil 3D instance.", ex);
            }
        }

        private static CivilContext SelectContext(string version)
        {
            if (!string.IsNullOrWhiteSpace(version))
                return CivilContext.Create(version);

            var contexts = CivilContext.CreateAllContext();

            if (contexts == null || contexts.Count == 0)
                return null;

            return contexts.FirstOrDefault();
        }

        private void Initialize()
        {
            LoadDocuments();
        }

        private void LoadDocuments()
        {
            Documents = _documentService.GetDocuments(_context);

            ActiveDocument = _documentService.GetActiveDocument(_context);
        }

        public DocumentWrapper GetDocumentByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return Documents.FirstOrDefault(
                x => string.Equals(
                    x.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase));
        }
    }
}
