using Microsoft.AspNetCore.Mvc;
using Notes.Application.Notes.Queries.GetNoteList;

namespace NotesWebApi.Controllers
{
    public class NoteController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult<NoteListVm>> GetAll()
        {
            var query = new GetNoteListQuery(UserID);

            var result = await Mediator.Send(query);

            return Ok(result);
        }
    }
}
