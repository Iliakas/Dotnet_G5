using Microsoft.AspNetCore.Mvc;
using Web.Data;
using Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace Web.Controllers;

    [Authorize]
    public class ChatController : Controller
    {

    readonly private MyDbContext _MyDbContext;
    public ChatController(MyDbContext db)
    {
        _MyDbContext = db;
    }


    public IActionResult Index()
    {
        var liste = _MyDbContext.Conversations.ToList();
        
        
        var Model = new ChatViewModel();

        foreach (var item in liste)
        {
            var v = new ConversationViewModel { Id = item.Id, Titre = item.Text };
            Model.Conversations.Add(v);
        }





    return View(Model);
    }

       // [HttpPost]
       // [ValidateAntiForgeryToken]
       // public async Task<IActionResult> Send(
       //[FromBody] ChatRequest? request,
       //CancellationToken cancellationToken)
       // {
       //     if (string.IsNullOrWhiteSpace(request?.Message) ||
       //         request.Message.Length > 4000)
       //     {
       //         return BadRequest(new { error = "Le message doit contenir entre 1 et 4 000 caractères." });
       //     }

       //     try
       //     {
       //         var reply = await ollama.ReplyAsync(request.Message, cancellationToken);
       //         return Json(new { reply });
       //     }
       //     catch (HttpRequestException)
       //     {
       //         return StatusCode(503, new { error = "Ollama est indisponible. Vérifiez le conteneur et le modèle." });
       //     }
       // }
    }


public sealed record ChatRequest(string Message);