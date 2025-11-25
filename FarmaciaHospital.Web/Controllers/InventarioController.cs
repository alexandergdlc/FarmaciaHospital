using AutoMapper;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Infrastructure.Repositories;
using FarmaciaHospital.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FarmaciaHospital.Web.Controllers;

public class InventarioController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public InventarioController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // GET: /Inventario/Create
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var productos = await _uow.Productos.FindAsync(p => p.Activo, ct);
        ViewBag.Productos = new SelectList(productos.OrderBy(p => p.NombreGenerico).Select(p => new { p.ProductoId, Texto = $"{p.NombreGenerico} ({p.CodigoInterno})" }), "ProductoId", "Texto");
        return View(new IngresoLoteDto());
    }

    // POST: /Inventario/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IngresoLoteDto dto, CancellationToken ct)
    {
        var productos = await _uow.Productos.FindAsync(p => p.Activo, ct);
        ViewBag.Productos = new SelectList(productos.OrderBy(p => p.NombreGenerico).Select(p => new { p.ProductoId, Texto = $"{p.NombreGenerico} ({p.CodigoInterno})" }), "ProductoId", "Texto");

        if (!ModelState.IsValid)
            return View(dto);

        var prod = await _uow.Productos.GetByIdAsync(dto.ProductoId, ct);
        if (prod == null)
        {
            ModelState.AddModelError(string.Empty, "Producto no encontrado");
            return View(dto);
        }

        var lote = new Lote
        {
            ProductoId = prod.ProductoId,
            NumeroLote = dto.NumeroLote,
            FechaVencimiento = dto.FechaVencimiento,
            StockLote = dto.CantidadIngresada
        };

        prod.Stock += dto.CantidadIngresada;

        await _uow.Lotes.AddAsync(lote, ct);
        _uow.Productos.Update(prod);
        await _uow.SaveChangesAsync(ct);

        TempData["Success"] = "Ingreso registrado";
        return RedirectToAction("Create");
    }
}
