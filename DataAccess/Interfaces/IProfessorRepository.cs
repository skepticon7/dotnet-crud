using Revision.Models;

namespace Revision.DataAccess.Interfaces;

public interface IProfessorRepository
{
    List<Professor> GetAllProfessors();
    Professor GetProfessorById(long id);
    Professor AddProfessor(Professor professor);
    Professor UpdateProfessor(Professor professor);
    void DeleteProfessor(long id);
}