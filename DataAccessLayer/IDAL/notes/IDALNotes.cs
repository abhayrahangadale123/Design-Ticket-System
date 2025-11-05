using DesignTicketing_system.Models;
using DesignTicketing_system.Models.NOTE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignTicketing_system.DataAccessLayer.IDAL.notes
{
    public interface IDALNotes
    {
        List<NotesModel> GetNotesList(Int32 PageID, Int32 ReleventID);
        ResponseModel AddNotes(NotesModel objModel);
        ResponseModel UpdateNotes(NotesModel objModel);
        ResponseModel DeleteNote(Int32 NoteID, Int32 PageID);
    }
}
