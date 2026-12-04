using TheraSync.DTOs;

namespace TheraSync.Services.Interfaces
{
    public interface IClinicalNoteService
    {
        Task<ClinicalNoteResponseDto> AddNoteAsync(Guid appointmentId, CreateClinicalNoteRequest request);
        Task<ClinicalNoteResponseDto?> GetNoteByIdAsync(Guid noteId);
        Task<ClinicalNoteResponseDto?> GetNoteByAppointmentAsync(Guid appointmentId);
        Task<List<ClinicalNoteResponseDto>> GetAllNotesAsync();
        Task<ClinicalNoteResponseDto> UpdateNoteAsync(Guid noteId, UpdateClinicalNoteRequest request);
    }
}
