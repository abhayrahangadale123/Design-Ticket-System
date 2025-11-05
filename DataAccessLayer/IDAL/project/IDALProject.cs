using DesignTicketing_system.Models;
using DesignTicketing_system.Models.Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignTicketing_system.DataAccessLayer.IDAL.project
{
    public interface IDALProject
    {
        List<ProjectModel> GetsharedFlowList(int? start, int? length, string searchText, string sortColumn, string sortDirection);
        ResponseModel Addsharedlow(ProjectModel objModel);
        ResponseModel Deleteshared(int id, bool Active);
        ResponseModel ActiveWork(int id, bool Active);
        ResponseModel Activeshareflow(int id, bool Active);
    }
}
