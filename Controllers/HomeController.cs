using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using CRUDCORE2.Models;
using CRUDCORE2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.Connections;

namespace CRUDCORE2.Controllers
{
    public class HomeController : Controller
    {
        private readonly Dbcrudcore2Context _dbcontext;

        public HomeController(Dbcrudcore2Context context)
        {
            _dbcontext = context;
        }

        public IActionResult Index()

        {
            List<Empleado> lista = _dbcontext.Empleados.Include(c => c.oCargo).ToList();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Empleado_Detalle(int idEmpleado)

        {
            EmpleadoVM oEmpleadoVM = new EmpleadoVM()
            { oEmpleado = new Empleado(),
            olistaCargo = _dbcontext.Cargos.Select(Cargo => new SelectListItem()
            {Text = Cargo.Descripcion,
             Value = Cargo.IdCargo.ToString()


            }).ToList()
                        };

            if (idEmpleado != 0)
            {
                oEmpleadoVM.oEmpleado = _dbcontext.Empleados.Find(idEmpleado);

            }



            return View(oEmpleadoVM);
        }


        [HttpPost]
        public IActionResult Empleado_Detalle(EmpleadoVM oEmpleadoVM)

        {
            if (oEmpleadoVM.oEmpleado.IdEmpleado == 0)
            {
                _dbcontext.Empleados.Add(oEmpleadoVM.oEmpleado);
            }
            else
            {_dbcontext.Empleados.Update(oEmpleadoVM.oEmpleado);


            }



            _dbcontext.SaveChanges();

            return  RedirectToAction("Index", "Home");
        }

        [HttpGet]
            public IActionResult Eliminar(int idEmpleado)

            {
                Empleado oEmpleado = _dbcontext.Empleados.Include(c => c.oCargo).Where(e => e.IdEmpleado == idEmpleado).FirstOrDefault();
               

                return View(oEmpleado);
            }


        [HttpPost]
        public IActionResult Eliminar(Empleado oEmpleado)

        {
            _dbcontext.Empleados.Remove(oEmpleado);
            _dbcontext.SaveChanges();


            return RedirectToAction("Index", "Home");
        }



    }
}
