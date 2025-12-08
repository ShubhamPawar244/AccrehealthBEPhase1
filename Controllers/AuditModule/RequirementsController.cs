using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.AuditModule;
using WebAPI.Models.Common;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
namespace WebAPI.Controllers
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RequirementsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RequirementsController(AppDbContext context)
        {
            _context = context;

        }



        [HttpPut("{id}")]  // PUT: api/requirements
        public async Task<IActionResult> UpdateRequirement(int id, [FromBody] Requirement requirement)
        {
            if (id != requirement.RequirementID)
                return BadRequest("ID in URL and body do not match.");

            var existing = await _context.Requirements.FindAsync(id);
            if (existing == null || existing.IsDeleted)
                return NotFound($"Requirement with ID {id} not found.");

            //fields
            existing.RequirementName = requirement.RequirementName;
            existing.Description = requirement.Description;
            existing.IsUpdated = true;

            try
            {

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }

            return Ok("Requirement has been successfully updated.");
        }






        [HttpGet("RequirementType")] // GET: api/requirements/fetch all the data as a parent
        public async Task<IActionResult> GetRequirement()
        {
            // Fetch all non-deleted requirements
            var allRequirements = await _context.Requirements
                .Where(r => !r.IsDeleted)
                .ToListAsync();

            
            var parentRequirements = allRequirements // Consider a requirement a "parent" if no other requirement references it as ParentID
                .Where(p => !allRequirements.Any(c => c.ParentID == p.RequirementID))
                .Select(p => new
                {
                    p.RequirementID,
                    p.RequirementName,
                    p.Description,
                    p.ParentID,
                    p.Status

                })
                .ToList();

            if (!parentRequirements.Any())
                return NotFound("No parent requirements found.");

            return Ok(parentRequirements);
        }



[HttpGet("RequirementLevel")]
public async Task<IActionResult> GetRequirementLevel([FromQuery] long parentId)
{
    // Fetch the parent node
    var parent = await _context.Requirements
        .FirstOrDefaultAsync(r => !r.IsDeleted && r.RequirementID == parentId);

    if (parent == null)
        return NotFound(new { Message = "Parent not found." });

    // Fetch children of this parent
    var children = await _context.Requirements
        .Where(r => !r.IsDeleted && r.ParentID == parentId)
        .Select(c => new
        {
            c.RequirementID,
            c.RequirementName,
            c.Description,
            c.ParentID,
            c.Status
        })
        .ToListAsync();

    var response = new
    {
        ParentID = parent.RequirementID,
        ParentName = parent.RequirementName,
        parent.Description,
        Children = children
    };

    return Ok(response);
}




        





        [HttpPost]
        public async Task<IActionResult> CreateRequirement([FromBody] Requirement requirement)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (requirement.ParentID > 0)
            {
                var parentExists = await _context.Requirements
                    .AnyAsync(r => r.RequirementID == requirement.ParentID && !r.IsDeleted);

                if (!parentExists)
                    return BadRequest($"Parent RequirementID {requirement.ParentID} does not exist.");
            }


            requirement.IsCreated = true;  //FIELDS
            requirement.IsUpdated = false;
            requirement.IsDeleted = false;


            _context.Requirements.Add(requirement);
            await _context.SaveChangesAsync();


            return Ok(new
            {
                requirement.RequirementID,
                requirement.RequirementName,
                requirement.Description,
                requirement.ParentID,
                requirement.Status
            });

        }


        [HttpDelete("{id}")]
        public IActionResult DeleteRequirement(int id)
        {
            var requirement = _context.Requirements.Find(id);
            if (requirement == null)
                return NotFound($"Requirement with ID = {id} not found.");

            // Soft delete
            requirement.IsDeleted = true;
            _context.SaveChanges();


            return Ok($"Requirement with ID = {id} has been successfully deleted."); //confirmation message
        }



    }
}