using AutoMapper;
using FarmaciaHospital.Infrastructure.Models;
using FarmaciaHospital.Infrastructure.Repositories;
using FarmaciaHospital.Web.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
using X.PagedList.Extensions;

namespace FarmaciaHospital.Web.Controllers;

public class PacientesController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PacientesController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string? q, int? page, int? pageSize, CancellationToken ct)
    {
        var data = await _uow.Pacientes.FindAsync(p => p.Activo && (string.IsNullOrEmpty(q) || p.Nombres.Contains(q!) || p.Apellidos.Contains(q!) || p.NroHistoriaClinica.Contains(q!)), ct);
        int pageNumber = page.GetValueOrDefault(1);
        int size = pageSize.GetValueOrDefault(10);
        var list = data.OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres).ToList();
        var dto = list.Select(x => _mapper.Map<PacienteDto>(x)).ToList();
        var paged = dto.ToPagedList(pageNumber, size);
        ViewBag.Query = q;
        return View(paged);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? q, CancellationToken ct)
    {
        q ??= string.Empty;
        var data = await _uow.Pacientes.FindAsync(p => p.Activo && (p.NroHistoriaClinica.Contains(q) || p.Nombres.Contains(q) || p.Apellidos.Contains(q)), ct);
        var result = data
            .OrderBy(p => p.Apellidos).ThenBy(p => p.Nombres)
            .Take(20)
            .Select(p => new
            {
                id = p.PacienteId,
                nombre = $"{p.Apellidos}, {p.Nombres}",
                nroHistoriaClinica = p.NroHistoriaClinica,
                tipoSeguro = p.TipoSeguro
            })
            .ToList();
        return Json(result);
    }

    public IActionResult Create()
    {
        return View(new PacienteDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PacienteDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(dto);
        var entity = _mapper.Map<Paciente>(dto);
        entity.Activo = true;
        await _uow.Pacientes.AddAsync(entity, ct);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var entity = (await _uow.Pacientes.FindAsync(p => p.PacienteId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        var dto = _mapper.Map<PacienteDto>(entity);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PacienteDto dto, CancellationToken ct)
    {
        if (id != dto.PacienteId) return BadRequest();
        if (!ModelState.IsValid) return View(dto);

        var entity = (await _uow.Pacientes.FindAsync(p => p.PacienteId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();

        var originalHistoria = entity.NroHistoriaClinica;
        _mapper.Map(dto, entity);
        entity.NroHistoriaClinica = originalHistoria; // inmutable

        _uow.Pacientes.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = (await _uow.Pacientes.FindAsync(p => p.PacienteId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        var dto = _mapper.Map<PacienteDto>(entity);
        return View(dto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var entity = (await _uow.Pacientes.FindAsync(p => p.PacienteId == id, ct)).FirstOrDefault();
        if (entity == null) return NotFound();
        entity.Activo = false; // soft delete
        _uow.Pacientes.Update(entity);
        await _uow.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }
}
