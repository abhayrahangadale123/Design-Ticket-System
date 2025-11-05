using DesignTicketing_system.CustomHelper;
using DesignTicketing_system.DataAccessLayer.DAL.Attachemt;
using DesignTicketing_system.DataAccessLayer.IDAL.Attachment;
using DesignTicketing_system.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace DesignTicketing_system.Controllers
{
    public class AttachmentsController : Controller
    {
        // GET: Attachments
       
            IDALAttachment objDALAttachment = new DALAttachment();

           // IDALDropDownMaster objDALDropDownMaster = new DALDropDownMaster();
            public ActionResult Index()
            {
                return View();
            }

            public ActionResult _SearchAttachments(Int32 PageID = 0)
            {
                //DropDownMasterModel objDropModel = new DropDownMasterModel();
                //objDropModel.CategoryID = 6;
                //ViewBag.Attachment = objDALDropDownMaster.GetDropDownList(objDropModel).Where(x => x.IsActive == true).ToList();
                ViewBag.PageID = PageID;
                return PartialView("_SearchAttachments");
            }

            public ActionResult _SearchAttachmentDetails(Int32 PageID = 0, Int32 ReleventID = 0)
            {
                var result = objDALAttachment.GetAttachmentList(PageID, ReleventID);
                return PartialView("_SearchAttachmentDetails", result);
            }

            public JsonResult AddAttachment(AttachmentModel objModel)
            {
                if (Request.Files != null && Request.Files.Count > 0)
                {
                    var FilePaths = FileUploadHelper.UploadFile(Request.Files, "Attachment");
                    if (FilePaths != null && FilePaths.Count() > 0)
                    {
                        objModel.AttachmentPath = FilePaths.FirstOrDefault().FilePath;
                        objModel.AttachmentName = objModel.AttachmentPath.Substring(objModel.AttachmentPath.IndexOf('_') + 1);
                        objModel.GoogleID = FilePaths.FirstOrDefault().GoogleDrive_ID;
                    }
                }
                ResponseModel result = new ResponseModel();
                if (!String.IsNullOrEmpty(objModel.AttachmentPath))
                {
                    result = objDALAttachment.AddAttachment(objModel);
                }
                else
                {
                    result.Status = false;
                    result.Message = MessageHelper.ExceptionMessage;
                }

                return Json(result);
            }

            public JsonResult DeleteAttachment(Int32 PageID = 0, Int32 AttachmentID = 0)
            {
                var result = objDALAttachment.DeleteAttachment(AttachmentID, PageID);
                return Json(result);
            }

            public ActionResult DownloadAttachment(Int32 AttachmentID = 0)
            {
                try
                {
                    var CompanyID = UserManager.User.CompanyID;
                    var filePath = Path.Combine(Server.MapPath(objDALAttachment.GetSingleAttachment(AttachmentID).AttachmentPath));
                    string extension = string.IsNullOrWhiteSpace(filePath) ? "" : Path.GetExtension(filePath);
                    string file_name = filePath.Substring(filePath.IndexOf('_') + 1);

                    using (var client = new WebClient())
                    {
                        var content = client.DownloadData(filePath);
                        using (var stream = new MemoryStream(content))
                        {
                            return File(stream.ToArray(), "application/" + extension, file_name);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExceptionLogging.LogException(ex);
                    return Json(ex, JsonRequestBehavior.AllowGet);
                }
            }
        }
    }
