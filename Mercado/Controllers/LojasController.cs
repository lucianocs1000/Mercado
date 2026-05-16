using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Mercado.Models;

namespace Mercado.Controllers
{
    public class LojasController : Controller
    {
        private MercadoContext db = new MercadoContext();

        // GET: Lojas
        public ActionResult Index()
        {
            var lojas = db.Lojas.Include(l => l.Bairros).Include(l => l.Cidades).Include(l => l.Regioes);
            return View(lojas.ToList());
        }

        // GET: Lojas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Loja loja = db.Lojas.Find(id);
            if (loja == null)
            {
                return HttpNotFound();
            }
            return View(loja);
        }

        // GET: Lojas/Create
        public ActionResult Create()
        {
            ViewBag.BairroId = new SelectList(db.Bairroes, "BairroId", "Name");
            ViewBag.CidadeId = new SelectList(db.Cidades, "CidadeId", "Name");
            ViewBag.RegiaoId = new SelectList(db.Regiaos, "RegiaoId", "Name");
            return View();
        }

        // POST: Lojas/Create
        // Para proteger-se contra ataques de excesso de postagem, ative as propriedades específicas às quais deseja se associar. 
        // Para obter mais detalhes, confira https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "LojaId,Name,Address,BairroId,Phone,Logo,CidadeId,RegiaoId")] Loja loja)
        {
            if (ModelState.IsValid)
            {
                db.Lojas.Add(loja);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.BairroId = new SelectList(db.Bairroes, "BairroId", "Name", loja.BairroId);
            ViewBag.CidadeId = new SelectList(db.Cidades, "CidadeId", "Name", loja.CidadeId);
            ViewBag.RegiaoId = new SelectList(db.Regiaos, "RegiaoId", "Name", loja.RegiaoId);
            return View(loja);
        }

        // GET: Lojas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Loja loja = db.Lojas.Find(id);
            if (loja == null)
            {
                return HttpNotFound();
            }
            ViewBag.BairroId = new SelectList(db.Bairroes, "BairroId", "Name", loja.BairroId);
            ViewBag.CidadeId = new SelectList(db.Cidades, "CidadeId", "Name", loja.CidadeId);
            ViewBag.RegiaoId = new SelectList(db.Regiaos, "RegiaoId", "Name", loja.RegiaoId);
            return View(loja);
        }

        // POST: Lojas/Edit/5
        // Para proteger-se contra ataques de excesso de postagem, ative as propriedades específicas às quais deseja se associar. 
        // Para obter mais detalhes, confira https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "LojaId,Name,Address,BairroId,Phone,Logo,CidadeId,RegiaoId")] Loja loja)
        {
            if (ModelState.IsValid)
            {
                db.Entry(loja).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.BairroId = new SelectList(db.Bairroes, "BairroId", "Name", loja.BairroId);
            ViewBag.CidadeId = new SelectList(db.Cidades, "CidadeId", "Name", loja.CidadeId);
            ViewBag.RegiaoId = new SelectList(db.Regiaos, "RegiaoId", "Name", loja.RegiaoId);
            return View(loja);
        }

        // GET: Lojas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Loja loja = db.Lojas.Find(id);
            if (loja == null)
            {
                return HttpNotFound();
            }
            return View(loja);
        }

        // POST: Lojas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Loja loja = db.Lojas.Find(id);
            db.Lojas.Remove(loja);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
