using Revision.DataAccess.Interfaces;
using Revision.Models;

namespace Revision.Subject;

public class ProfessorService
{
    private readonly IProfessorRepository _professorRepository;

    public ProfessorService(IProfessorRepository professorRepository)
    {
        _professorRepository = professorRepository;
    }
    
    public List<Professor> getAllProfessors()
    {
        return _professorRepository.GetAllProfessors();
    }

    public Professor createProfessor(Professor professor)
    {
        return _professorRepository.AddProfessor(professor);
    }

    public void DeleteProfessor(long id)
    {
        _professorRepository.DeleteProfessor(id);
    }
    
    public Professor GetProfessorById(long id)
    {
        return _professorRepository.GetProfessorById(id);
    }

    public Professor UpdateProfessor(Professor professor)
    {
        return _professorRepository.UpdateProfessor(professor);
    }
    
}