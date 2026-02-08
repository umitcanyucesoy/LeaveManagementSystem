using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LeaveManagementSystem.Web.Data;
using LeaveManagementSystem.Web.Models.LeaveTypes;
using LeaveManagementSystem.Web.Services;

namespace LeaveManagementSystem.Web.Controllers
{
    public class LeaveTypesController(ILeaveTypesService leaveTypesService) : Controller
    {
        private const string NameExistsValidationMessage = "Leave type with this name already exists.";
        
        public async Task<IActionResult> Index()
        {
            var viewData = await leaveTypesService.GetAll();
            return View(viewData);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var leaveType = await leaveTypesService.Get<LeaveTypeReadOnlyVM>(id.Value);
            
            if (leaveType == null)
                return NotFound();
            
            return View(leaveType);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LeaveTypeCreateVM leaveTypeCreate)
        {
            if (await leaveTypesService.CheckIfLeaveTypeNameExists(leaveTypeCreate.Name))
                ModelState.AddModelError(nameof(leaveTypeCreate.Name), NameExistsValidationMessage);
            
            if (ModelState.IsValid)
            {
                await leaveTypesService.Create(leaveTypeCreate);
                return RedirectToAction(nameof(Index));
            }
            
            return View(leaveTypeCreate);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveType = await leaveTypesService.Get<LeaveTypeEditVM>(id.Value);
            if (leaveType == null)
            {
                return NotFound();
            }
            
            return View(leaveType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, LeaveTypeEditVM leaveTypeEdit)
        {
            if (id != leaveTypeEdit.Id)
            {
                return NotFound();
            }
            
            if (await leaveTypesService.CheckIfLeaveTypeNameExists(leaveTypeEdit))
                ModelState.AddModelError(nameof(leaveTypeEdit.Name), NameExistsValidationMessage);


            if (ModelState.IsValid)
            {
                try
                { 
                    await leaveTypesService.Edit(leaveTypeEdit);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!leaveTypesService.LeaveTypeExists(leaveTypeEdit.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(leaveTypeEdit);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var leaveType = await leaveTypesService.Get<LeaveTypeReadOnlyVM>(id.Value);
            if (leaveType == null)
            {
                return NotFound();
            }
            
            return View(leaveType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await leaveTypesService.Remove(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
