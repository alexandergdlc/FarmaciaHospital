using AutoMapper;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Infrastructure.Repositories;
using FarmaciaHospital.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
using X.PagedList.Extensions;

namespace FarmaciaHospital.Web.Controllers;

public class MedicosController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public MedicosController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string? q, int? page, int? pageSize, CancellationToken ct)
    {
        var data = await _uow.Medicos.FindAsync(m => m.Activo && (string.IsNullOrEmpty(q) || m.Nombres.Contains(q!) || m.Apellidos.Contains(q!) || m.Colegiatura.Contains(q!)), ct);
        int pageNumber = page.GetValueOrDefault(1);
        int size = pageSize.GetValueOrDefault(10);
        var list = data.OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres).ToList();
        var dto = list.Select(x => _mapper.Map<MedicoDto>(x)).ToList();
        var paged = dto.ToPagedList(pageNumber, size);
        ViewBag.Query = q;
        return View(paged);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, CancellationToken ct)
    {
        q ??= string.Empty;
        var data = await _uow.Medicos.FindAsync(m => m.Activo && (m.Colegiatura.Contains(q) || m.Nombres.Contains(q) || m.Apellidos.Contains(q)), ct);
        var result = data
            .OrderBy(m => m.Apellidos).ThenBy(m => m.Nombres)
            .Take(20)
            .Select(m => new
            {
                id = m.MedicoId,
                nombre = $"{m.Apellidos}, {m.Nombres}",
                colegiatura = m.Colegiatura,
                especialidad = m.Especialidad
            })
            .ToList();
        return Json(result);
    }

    public IActionResult Create()
    {
        return View(new MedicoDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MedicoDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(dto);
        var entity = _mapper.Map<Medico>(dto);
        entity.Activo = true;
        await _uow.Medicos.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = (await _uow.Medicos.FindAsync(m => m.MedicoId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        var dto = _mapper.Map<MedicoDto>(entity);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MedicoDto dto, CancellationToken ct)
    {
        if (id != dto.MedicoId) return BadRequest();
        if (!ModelState.IsValid) return View(dto);
        var entity = (await _uow.Medicos.FindAsync(m => m.MedicoId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        var originalColegiatura = entity.Colegiatura;
        _mapper.Map(dto, entity);
        entity.Colegiatura = originalColegiatura; // inmutable
        _uow.Medicos.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = (await _uow.Medicos.FindAsync(m => m.MedicoId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        var dto = _mapper.Map<MedicoDto>(entity);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var entity = (await _uow.Medicos.FindAsync(m => m.MedicoId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        entity.Activo = false; // soft delete
        _uow.Medicos.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }
}
