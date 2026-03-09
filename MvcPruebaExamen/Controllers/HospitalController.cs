using Microsoft.AspNetCore.Mvc;
using MvcPruebaExamen.Models;
using MvcPruebaExamen.Repositories;

namespace MvcPruebaExamen.Controllers
{
    public class HospitalController : Controller
    {
        private RepositoryHospital repo;
        public HospitalController(RepositoryHospital repo) 
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> DetallesDepartamento(int idDepartamento, int? posicion)
        {
            if (posicion == null)
            {
                posicion = 1;
            }
            EmpleadosDepartamento empleadosDepartamento = 
                await this.repo.GetEmpleadosDepartamentoOutAsync(posicion.Value, idDepartamento);
            ViewData["NUMREGISTROS"] = empleadosDepartamento.NumeroRegistros;
            ViewData["POSICION"] = posicion;
            ViewData["IDDEPARTAMENTO"] = idDepartamento;
            return View(empleadosDepartamento);
        }

        public async Task<IActionResult> _DepartamentoDetailsPartial(int idDepartamento)
        {
            Departamento dept = await this.repo.FindDepartamentoAsync(idDepartamento);
            return PartialView("_DepartamentoDetailsPartial", dept);
        }
    }
}
