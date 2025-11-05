using DesignTicketing_system.DataAccessLayer.DAL.Notes;
using DesignTicketing_system.DataAccessLayer.IDAL.notes;
using DesignTicketing_system.Models.NOTE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DesignTicketing_system.Controllers
{
    public class NotesController : Controller
    {
        IDALNotes objDALNotes = new DALNotes();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult _SearchNotes(Int32 PageID = 0)
        {
            ViewBag.PageID = PageID;
            return PartialView("_SearchNotes");
        }

        public ActionResult _SearchNotesDetails(Int32 PageID = 0, Int32 ReleventID = 0)
        {
            var result = objDALNotes.GetNotesList(PageID, ReleventID);
            return PartialView("_SearchNotesDetails", result);
        }

        public JsonResult AddNote(NotesModel objModel)
        {

            var result = objDALNotes.AddNotes(objModel);
            return Json(result);
        }

        public JsonResult UpdateNote(NotesModel objModel)
        {

            var result = objDALNotes.UpdateNotes(objModel);
            return Json(result);
        }

        public JsonResult DeleteNote(Int32 NoteID, Int32 PageID)
        {

            var result = objDALNotes.DeleteNote(NoteID, PageID);
            return Json(result);
        }
    }
}