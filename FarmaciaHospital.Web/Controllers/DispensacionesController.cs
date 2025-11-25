using AutoMapper;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Infrastructure.Repositories;
using FarmaciaHospital.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using X.PagedList;
using X.PagedList.Extensions; // Agregada directiva using para PagedList

namespace FarmaciaHospital.Web.Controllers;

public class DispensacionesController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public DispensacionesController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    private async Task CargarCombos()
    {
        // Cargar Pacientes (como ya lo tenías)
        var pacientes = await _uow.Pacientes.ListAsync(p => p.Activo == true);
        ViewBag.Pacientes = new SelectList(
            pacientes.OrderBy(p => p.Apellidos).ThenBy(p => p.Nombres)
                     .Select(p => new { p.PacienteId, Nombre = $"{p.Apellidos}, {p.Nombres} - {p.NroHistoriaClinica}" }),
            "PacienteId", "Nombre");

        // Cargar Médicos (como ya lo tenías)
        var medicos = await _uow.Medicos.ListAsync(m => m.Activo == true);
        ViewBag.Medicos = new SelectList(
            medicos.OrderBy(m => m.Apellidos).ThenBy(m => m.Nombres)
                   .Select(m => new { m.MedicoId, Nombre = $"{m.Apellidos}, {m.Nombres} ({m.Colegiatura})" }),
            "MedicoId", "Nombre");

        // --- INICIO DE LA CORRECCIÓN ---
        // Cargar Productos (esto faltaba)
        var productos = await _uow.Productos.ListAsync(p => p.Activo == true);

        // Creamos una lista formateada para el dropdown
        var listaProductosFormateada = productos
            .OrderBy(p => p.NombreGenerico)
            .Select(p => new {
                p.ProductoId,
                // Formateamos el texto para que sea fácil de identificar
                Nombre = $"{p.NombreGenerico} ({p.Concentracion}) - {p.FormaFarmaceutica}"
            });

        ViewBag.Productos = new SelectList(listaProductosFormateada, "ProductoId", "Nombre");

        // Mapa de precios para autocompletar en el cliente
        ViewBag.ProductosPrecios = productos.ToDictionary(p => p.ProductoId, p => p.PrecioUnitario);
        // --- FIN DE LA CORRECCIÓN ---
    }

    // GET: /Dispensaciones/Create
    public async Task<IActionResult> Create()
    {
        await CargarCombos();
        return View(new DispensacionDto());
    }

    // POST: /Dispensaciones/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DispensacionDto dto)
    {
        await CargarCombos();

        if (!ModelState.IsValid)
            return View(dto);

        if (dto.Detalles == null || dto.Detalles.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Debe agregar al menos un detalle");
            return View(dto);
        }

        var detalles = new List<DispensacionDetalle>();

        foreach (var det in dto.Detalles)
        {
            var prod = await _uow.Productos.GetByIdAsync(det.ProductoId);
            if (prod == null || !prod.Activo)
            {
                ModelState.AddModelError(string.Empty, $"Producto inválido: {det.ProductoId}");
                return View(dto);
            }

            if (prod.Stock < det.CantidadEntregada)
            {
                ModelState.AddModelError(string.Empty, $"Stock insuficiente para {prod.NombreGenerico}. Disponible: {prod.Stock}");
                return View(dto);
            }

            // Restar stock simple (Lab 6)
            prod.Stock -= det.CantidadEntregada;
            _uow.Productos.Update(prod);

            // Agregar a lista de detalles
            detalles.Add(new DispensacionDetalle
            {
                ProductoId = det.ProductoId,
                CantidadEntregada = det.CantidadEntregada,
                PrecioUnitario = det.PrecioUnitario,
                Indicaciones = det.Indicaciones,
                ViaAdministracion = det.ViaAdministracion
            });
        }

        var disp = new Dispensaciones
        {
            PacienteId = dto.PacienteId,
            MedicoId = dto.MedicoId,
            FechaDispensacion = DateTime.UtcNow,
            Observaciones = dto.Observaciones,
            DispensacionDetalles = detalles
        };

        await _uow.Dispensaciones.AddAsync(disp);
        await _uow.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // Ejemplo de uso corregido en tu acción Index (o donde uses ToPagedListAsync)
    public async Task<IActionResult> Index(int? page)
{
    var dispensaciones = (await _uow.Dispensaciones.GetAllAsync())
        .Select(d => _mapper.Map<DispensacionDto>(d));

    int pageNumber = page ?? 1;
    int pageSize = 10;

    // Convertir a IQueryable antes de paginar
    var pagedList = dispensaciones.AsQueryable().ToPagedList(pageNumber, pageSize);

    return View(pagedList);
}
}
