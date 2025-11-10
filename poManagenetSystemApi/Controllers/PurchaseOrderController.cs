using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using poManagenetSystemApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace poManagenetSystemApi.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    [Authorize]

    public class PurchaseOrderController : ControllerBase
    {
        private readonly POContext _context;

        public PurchaseOrderController(POContext context)
        {
            _context = context;
        }

        // Task 1: Create PO (POST)
        [HttpPost]
        public IActionResult AddMultiplePOs([FromBody] List<PurchaseOrder> pos)
        {
            if (pos == null || pos.Count == 0)
                return BadRequest("No data provided.");

            _context.PurchaseOrders.AddRange(pos);
            _context.SaveChanges();

            return Ok(new { Message = $"{pos.Count} POs inserted successfully." });
        }

        // Task 2: Retrieve all POs (GET)
        [HttpGet]
        [Route("GetAllPOs")]
        public IActionResult GetAllPOs(
             string? status = null,
             string? search = null,
            int pageNumber = 1,
             int pageSize = 5)
        {
            var query = _context.PurchaseOrders.AsQueryable();

            // Filter by status (Pending, Approved, etc.)
            if (!string.IsNullOrEmpty(status))
                query = query.Where(p => p.Status == status);

            // Search by supplierName or itemName
            if (!string.IsNullOrEmpty(search))
                query = query.Where(p =>
                    p.Supplier_Name.Contains(search) ||
                    p.Item_Name.Contains(search));

            // Pagination
            var totalRecords = query.Count();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var result = query
                .OrderByDescending(p => p.PO_ID)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(new
            {
                TotalRecords = totalRecords,
                TotalPages = totalPages,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                Data = result
            });
        }


        // Task 3: Update PO Status (PUT)
        [HttpPut("{id}")]
        public IActionResult UpdateStatus(int id, [FromBody] string status)
        {
            var po = _context.PurchaseOrders.Find(id);
            if (po == null)
                return NotFound("PO not found.");

            po.Status = status;
            _context.SaveChanges();

            return Ok("PO status updated successfully.");
        }

        // Task 4: Delete PO (DELETE)
        [HttpDelete("{id}")]
        public IActionResult DeletePO(int id)
        {
            var po = _context.PurchaseOrders.Find(id);
            if (po == null)
                return NotFound("PO not found.");

            _context.PurchaseOrders.Remove(po);
            _context.SaveChanges();

            return Ok("PO deleted successfully.");
        }
    }
}

