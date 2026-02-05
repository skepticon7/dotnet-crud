using Revision.Data;
using Revision.DataAccess.Interfaces;
using Revision.Models;

namespace Revision.DataAccess.Implementation;

public class ProfessorRepository(AppDbContext db) : IProfessorRepository
{
    
    private readonly AppDbContext _dbContext = db;

    public List<Professor> GetAllProfessors()
    {
        return _dbContext.Professors.ToList();
    }

    public Professor GetProfessorById(long id)
    {
        return _dbContext.Professors.Find(id);
    }

    public Professor AddProfessor(Professor professor)
    {
        _dbContext.Professors.Add(professor);
        _dbContext.SaveChanges();
        return _dbContext.Professors.Find(professor.Id);
    }

    public Professor UpdateProfessor(Professor professor)
    {
        _dbContext.Professors.Update(professor);
        _dbContext.SaveChanges();
        return _dbContext.Professors.Find(professor.Id);
    }

    public void DeleteProfessor(long id)
    {
        Professor professor = _dbContext.Professors.Find(id);
        if (professor != null)
        {
            _dbContext.Professors.Remove(professor);
            _dbContext.SaveChanges();
        }
    }
}