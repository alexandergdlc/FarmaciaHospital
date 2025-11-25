using AutoMapper;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Infrastructure.Repositories;
using FarmaciaHospital.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
using X.PagedList.Extensions;

namespace FarmaciaHospital.Web.Controllers;

public class ProductosController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public ProductosController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    // GET: /Productos
    public async Task<IActionResult> Index(string? q, int? page, int? pageSize, CancellationToken ct)
    {
        var productos = await _uow.Productos.FindAsync(p => p.Activo && (string.IsNullOrEmpty(q) || p.NombreGenerico.Contains(q!) || (p.NombreComercial != null && p.NombreComercial.Contains(q!))), ct);
        int pageNumber = page.GetValueOrDefault(1);
        int size = pageSize.GetValueOrDefault(10);
        var ordered = productos.OrderBy(p => p.NombreGenerico).ToList();
        var dtoList = ordered.Select(p => _mapper.Map<ProductoDto>(p)).ToList();
        var paged = dtoList.ToPagedList(pageNumber, size);
        ViewBag.Query = q;
        return View(paged);
    }

    // GET: /Productos/Create
    public IActionResult Create()
    {
        return View(new ProductoDto());
    }

    // POST: /Productos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(dto);

        // By default Activo=true (soft create)
        var entity = _mapper.Map<Producto>(dto);
        entity.Activo = true;
        await _uow.Productos.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Productos/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = (await _uow.Productos.FindAsync(p => p.ProductoId == id, ct)).FirstOrDefault();
        if (entity == null)
            return NotFound();
        var dto = _mapper.Map<ProductoDto>(entity);
        return View(dto);
    }

    // POST: /Productos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductoDto dto, CancellationToken ct)
    {
        if (id != dto.ProductoId)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(dto);

        var entity = (await _uow.Productos.FindAsync(p => p.ProductoId == id, ct)).FirstOrDefault();
        if (entity == null)
            return NotFound();

        // Reglas: CodigoInterno y Stock son inmutables desde UI de Edit.
        var originalCodigo = entity.CodigoInterno;
        var originalStock = entity.Stock;

        _mapper.Map(dto, entity);

        // Reaplicar inmutables en caso de que el binding intente cambiarlos
        entity.CodigoInterno = originalCodigo;
        entity.Stock = originalStock;

        _uow.Productos.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    // GET: /Productos/Delete/5
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = (await _uow.Productos.FindAsync(p => p.ProductoId == id, ct)).FirstOrDefault();
        if (entity == null)
            return NotFound();
        var dto = _mapper.Map<ProductoDto>(entity);
        return View(dto);
    }

    // POST: /Productos/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var entity = (await _uow.Productos.FindAsync(p => p.ProductoId == id, ct)).FirstOrDefault();
        if (entity == null)
            return NotFound();

        // Soft delete
        entity.Activo = false;
        _uow.Productos.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }
}
