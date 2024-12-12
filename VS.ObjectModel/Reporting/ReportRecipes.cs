using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Odl.Tools.VisualStudio.ObjectLibrary.Reporting
{
    public class GuidConflictRecipe : ReportRecipe
    {
        public const string Key = "GC";

        public GuidConflictRecipe()
        {
            HasUniqueRows = false;
        }
    }


    public class GuidNullRecipe : ReportRecipe
    {
        public const string Key = "GN";

        public GuidNullRecipe()
        {
            HasUniqueRows = false;
            HasGroupedData = false;
        }
    }


    public class NameConflictRecipe : ReportRecipe
    {
        public const string Key = "NC";

        public NameConflictRecipe()
        {
            HasUniqueRows = true;
        }
    }


    public class NamePartsConflictRecipe : ReportRecipe
    {
        public const string Key = "NPC";

        public NamePartsConflictRecipe()
        {
            HasUniqueRows = true;
        }
    }


    public class OrphanedProjectRecipe : ReportRecipe
    {
        public const string Key = "ORPH";

        public OrphanedProjectRecipe()
        {
            HasUniqueRows = false;
            HasGroupedData = false;
        }
    }


    public class HistoryRecipe : ReportRecipe
    {
        public const string Key = "DS";

        public HistoryRecipe()
        {
            HasUniqueRows = false;
            HasGroupedData = true;
        }
    }



    public class ExternalReferenceRecipe : ReportRecipe
    {
        public const string Key = "XREF";

        public ExternalReferenceRecipe()
        {
            HasUniqueRows = false;
            ExpandAll = false;
            //HasGroupedData = true;
        }
    }
}
