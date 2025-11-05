using DesignTicketing_system.Models;
using DesignTicketing_system.Models.categorymodel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DesignTicketing_system.DataAccessLayer.IDAL.category
{
    public interface IDALCategory
    {
        List<categorymodel> GetsharedFlowList(int? start, int? length, string searchText, string sortColumn, string sortDirection);
        ResponseModel Addsharedlow(categorymodel objModel);
        ResponseModel Deleteshared(int id, bool Active);
        ResponseModel ActiveWork(int id, bool Active);
        ResponseModel Activeshareflow(int id, bool Active);
    }
}