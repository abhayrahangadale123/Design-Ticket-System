using DesignTicketing_system.Models.usermanagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignTicketing_system.DataAccessLayer.IDAL.user
{
    public interface IDALUserManagement
    {
        LoginDetailModel ValidateUser(string emailid);
        LoginDetailModel getemail(string name);
    }
}
