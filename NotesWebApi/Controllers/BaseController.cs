using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;
using System.Security.Claims;

namespace NotesWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    internal abstract class BaseController : ControllerBase
    {
        // Новый синтаксис с "field" заменяет старый способ с приватным полем _field.
        // Тут приватное поле создаётся автоматически. круто 💯💯💯
        protected IMediator Mediator => 
            field ??= HttpContext.RequestServices.GetService<IMediator>();

        protected Guid UserID => User.Identity.IsAuthenticated
            ? Guid.Parse(User.FindFirst(type: ClaimTypes.NameIdentifier).Value)
            : Guid.Empty;

    }
}
