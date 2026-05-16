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
    public class RegiaosController : Controller
    {
        private MercadoContext db = new MercadoContext();

        // GET: Regiaos
        public ActionResult Index()
        {
            return View(db.Regiaos.ToList());
        }

        // GET: Regiaos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Regiao regiao = db.Regiaos.Find(id);
            if (regiao == null)
            {
                return HttpNotFound();
            }
            return View(regiao);
        }

        // GET: Regiaos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Regiaos/Create
        // Para proteger-se contra ataques de excesso de postagem, ative as propriedades específicas às quais deseja se associar. 
        // Para obter mais detalhes, confira https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "RegiaoId,Name")] Regiao regiao)
        {
            if (ModelState.IsValid)
            {
                db.Regiaos.Add(regiao);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(regiao);
        }

        // GET: Regiaos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Regiao regiao = db.Regiaos.Find(id);
            if (regiao == null)
            {
                return HttpNotFound();
            }
            return View(regiao);
        }

        // POST: Regiaos/Edit/5
        // Para proteger-se contra ataques de excesso de postagem, ative as propriedades específicas às quais deseja se associar. 
        // Para obter mais detalhes, confira https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "RegiaoId,Name")] Regiao regiao)
        {
            if (ModelState.IsValid)
            {
                db.Entry(regiao).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(regiao);
        }

        // GET: Regiaos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Regiao regiao = db.Regiaos.Find(id);
            if (regiao == null)
            {
                return HttpNotFound();
            }
            return View(regiao);
        }

        // POST: Regiaos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Regiao regiao = db.Regiaos.Find(id);
            db.Regiaos.Remove(regiao);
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
