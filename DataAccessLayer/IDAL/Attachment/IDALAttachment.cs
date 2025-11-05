using DesignTicketing_system.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignTicketing_system.DataAccessLayer.IDAL.Attachment
{
    public interface IDALAttachment
    {
        List<AttachmentModel> GetAttachmentList(Int32 PageID, Int32 ReleventID, Int32? AttachmentID = null);
        ResponseModel AddAttachment(AttachmentModel objModel);
        ResponseModel DeleteAttachment(Int32 AttachmentID, Int32 PageID);
        AttachmentModel GetSingleAttachment(Int32? AttachmentID = null);
    }
}
