using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;

namespace StoreBuildingMaterials
{
    public static class AppSession
    {
        public static Users CurrentUser { get; set; }
    }
}
