using DPMS.DbContexts;
using DPMS.DTOs.AppointmentDto;
using DPMS.Enums;
using DPMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Security.Claims;

namespace DPMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Dentist")]
    public class AppointmentsController : ControllerBase
    {
        private readonly DPMSContext _dbContext;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(DPMSContext dbContext, ILogger<AppointmentsController> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        private IQueryable<Appointment> AccessibleAppointments()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == "Admin")
            {
                return _dbContext.Appointments;
            }

            var userId = long.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            return _dbContext.Appointments.Where(x => x.Dentist!.UserId == userId && x.Dentist.IsActive);
        }

        [HttpGet]
        public IActionResult GetByCriteria([FromQuery] SearchAppointmentDto searchAppointmentDto)
        {
            try
            {
                var startDate = searchAppointmentDto.StartDate?.UtcDateTime;
                var endDate = searchAppointmentDto.EndDate?.UtcDateTime;
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date.");
                }

                // Include appointments that overlap the requested date range.
                var data = from appointment in AccessibleAppointments()
                           from patient in _dbContext.Patients.Where(x => x.Id == appointment.PatientId)
                           from dentist in _dbContext.Dentists.Where(x => x.Id == appointment.DentistId)
                           from status in _dbContext.Lookups.Where(x => x.Id == appointment.AppointmentStatusId)
                           where (searchAppointmentDto.PatientId == null || appointment.PatientId == searchAppointmentDto.PatientId) &&
                                 (searchAppointmentDto.DentistId == null || appointment.DentistId == searchAppointmentDto.DentistId) &&
                                 (searchAppointmentDto.AppointmentStatusId == null || appointment.AppointmentStatusId == searchAppointmentDto.AppointmentStatusId) &&
                                 (startDate == null || appointment.EndDate > startDate) &&
                                 (endDate == null || appointment.StartDate < endDate)
                           orderby appointment.StartDate, appointment.Id
                           select new AppointmentDto
                           {
                               Id = appointment.Id,
                               PatientId = appointment.PatientId,
                               PatientName = patient.FirstName + " " + patient.LastName,
                               DentistId = appointment.DentistId,
                               DentistName = dentist.FirstName + " " + dentist.LastName,
                               AppointmentStatusId = appointment.AppointmentStatusId,
                               AppointmentStatusName = status.Name,
                               StartDate = DateTime.SpecifyKind(appointment.StartDate, DateTimeKind.Utc),
                               EndDate = DateTime.SpecifyKind(appointment.EndDate, DateTimeKind.Utc),
                               CreationDate = DateTime.SpecifyKind(appointment.CreationDate, DateTimeKind.Utc),
                               Notes = appointment.Notes
                           };

                return Ok(data.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving appointments: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        private AppointmentDto? GetAppointment(long id)
        {
            return AccessibleAppointments().Select(x => new AppointmentDto
            {
                Id = x.Id,
                PatientId = x.PatientId,
                PatientName = x.Patient!.FirstName + " " + x.Patient.LastName,
                DentistId = x.DentistId,
                DentistName = x.Dentist!.FirstName + " " + x.Dentist.LastName,
                AppointmentStatusId = x.AppointmentStatusId,
                AppointmentStatusName = x.AppointmentStatus!.Name,
                StartDate = DateTime.SpecifyKind(x.StartDate, DateTimeKind.Utc),
                EndDate = DateTime.SpecifyKind(x.EndDate, DateTimeKind.Utc),
                CreationDate = DateTime.SpecifyKind(x.CreationDate, DateTimeKind.Utc),
                Notes = x.Notes
            }).FirstOrDefault(x => x.Id == id);
        }

        [HttpGet("{id:long}")]
        public IActionResult GetById(long id)
        {
            try
            {
                var data = GetAppointment(id);
                if (data == null)
                {
                    return NotFound();
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error retrieving an appointment: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] SaveAppointmentDto appointmentDto)
        {
            return SaveAppointment(null, appointmentDto);
        }

        [HttpPut("{id:long}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(long id, [FromBody] SaveAppointmentDto appointmentDto)
        {
            return SaveAppointment(id, appointmentDto);
        }

        // Creation and rescheduling must use the same booking checks.
        private IActionResult SaveAppointment(long? id, SaveAppointmentDto appointmentDto)
        {
            try
            {
                var startDate = appointmentDto.StartDate!.Value.UtcDateTime;
                var endDate = appointmentDto.EndDate!.Value.UtcDateTime;
                if (startDate >= endDate)
                {
                    return BadRequest("Start date must be before end date.");
                }

                // Keep the time range protected from the overlap check through SaveChanges.
                using var transaction = _dbContext.Database.BeginTransaction(IsolationLevel.Serializable);
                var appointment = new Appointment();
                if (id != null)
                {
                    appointment = _dbContext.Appointments.FirstOrDefault(x => x.Id == id);
                    if (appointment == null)
                    {
                        return NotFound();
                    }
                }

                if (!_dbContext.Patients.Any(x => x.Id == appointmentDto.PatientId && x.IsActive))
                {
                    return BadRequest("Invalid or inactive patient.");
                }

                if (!_dbContext.Dentists.Any(x => x.Id == appointmentDto.DentistId && x.IsActive))
                {
                    return BadRequest("Invalid or inactive dentist.");
                }

                var status = _dbContext.Lookups.FirstOrDefault(x => x.Id == appointmentDto.AppointmentStatusId &&
                    x.MajorCode == (int)LookupMajorCodes.AppointmentStatus && x.MinorCode > 0);
                if (status == null)
                {
                    return BadRequest("Invalid appointment status.");
                }

                // Adjacent appointments are allowed. Cancelled slots are available again.
                if (status.MinorCode != (int)AppointmentStatusMinorCodes.Cancelled)
                {
                    var overlapping = _dbContext.Appointments.Where(x =>
                        (id == null || x.Id != id) && x.StartDate < endDate && x.EndDate > startDate &&
                        x.AppointmentStatus!.MinorCode != (int)AppointmentStatusMinorCodes.Cancelled);

                    if (overlapping.Any(x => x.DentistId == appointmentDto.DentistId))
                    {
                        return Conflict("The dentist already has an appointment during this time.");
                    }

                    if (overlapping.Any(x => x.PatientId == appointmentDto.PatientId))
                    {
                        return Conflict("The patient already has an appointment during this time.");
                    }
                }

                appointment.PatientId = appointmentDto.PatientId!.Value;
                appointment.DentistId = appointmentDto.DentistId!.Value;
                appointment.AppointmentStatusId = status.Id;
                appointment.StartDate = startDate;
                appointment.EndDate = endDate;
                appointment.Notes = appointmentDto.Notes?.Trim();
                if (id == null)
                {
                    _dbContext.Appointments.Add(appointment);
                }

                _dbContext.SaveChanges();
                var data = GetAppointment(appointment.Id);
                transaction.Commit();

                if (id == null)
                {
                    return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, data);
                }

                return Ok(data);
            }
            catch (Exception ex) when (ex.GetBaseException() is SqlException sql && sql.Number == 1205)
            {
                // SQL Server rolled back one competing booking.
                return Conflict("The schedule changed. Please check availability and retry.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error saving an appointment: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }

        [HttpDelete("{id:long}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(long id)
        {
            try
            {
                var appointment = _dbContext.Appointments.FirstOrDefault(x => x.Id == id);
                if (appointment == null)
                {
                    return NotFound();
                }

                var cancelled = _dbContext.Lookups.FirstOrDefault(x =>
                    x.MajorCode == (int)LookupMajorCodes.AppointmentStatus &&
                    x.MinorCode == (int)AppointmentStatusMinorCodes.Cancelled);
                if (cancelled == null)
                {
                    _logger.LogError("Appointment cancellation status is missing.");
                    return StatusCode(500, "An unexpected error occurred.");
                }

                appointment.AppointmentStatusId = cancelled.Id;
                _dbContext.SaveChanges();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError("Error cancelling an appointment: {ErrorType}", ex.GetType().Name);
                return StatusCode(500, "An unexpected error occurred.");
            }
        }
    }
}
