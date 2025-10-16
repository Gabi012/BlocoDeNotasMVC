using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BlocoNotasVideoYoutube.Models;
using BlocoNotasVideoYoutube.Data;

namespace BlocoNotasVideoYoutube.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var notas = _context.Notas.OrderByDescending(x => x.DataAtualizacao).ToList();
        return View(notas);
    }
    [HttpPost]
    public JsonResult SalvarNota(int? id, string conteudo)
    {
        Nota nota;
        if (id.HasValue)
        {
            nota = _context.Notas.Find(id.Value);
            if (nota == null)
            {
                return Json(new { sucesso = false, mensagem = "Nota não encontrada." });
            }
            nota.Conteudo = conteudo;
            nota.DataAtualizacao = DateTime.Now;
        }
        else
        {
            nota = new Nota
            {
                Conteudo = conteudo,
                DataAtualizacao = DateTime.Now
            };
            _context.Notas.Add(nota);
        }
        _context.SaveChanges();
        return Json(new
        {
            sucesso = true,
            id = nota.Id,
            resumo = (conteudo.Length > 20 ? conteudo.Substring(0, 20) + "..." : conteudo),
            mensagem = "Nota salva."
        });
    }

    [HttpGet]
    public JsonResult ObterNota(int id)
    {
        var nota = _context.Notas.FirstOrDefault(n => n.Id == id);
        return Json(new { conteudo = nota?.Conteudo });
    }

    [HttpDelete]
    public JsonResult DeletarNota(int? id)
    {
        var nota = _context.Notas.Find(id);
        if (id.HasValue)
        {
            nota = _context.Notas.Find(id.Value);
            if (nota == null)
            {
                return Json(new { sucesso = false, mensagem = "Nota não encontrada." });
            }
            _context.Notas.Remove(nota);
            _context.SaveChanges();
        }
       
        return Json(new { sucesso = true, mensagem = "Nota deletada." });
    }
}
