using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;

namespace VertexERP.Service.Experience
{
    public class ExperienceService : IExperienceService
    {
        private readonly IExperienceRepository _experienceRepository;

        public ExperienceService(IExperienceRepository experienceRepository)
        {
            _experienceRepository = experienceRepository;
        }
        public async Task<string> CreateOrEdit(ExperienceDTO dto, string loggedInUserId)
        {
            if (dto.Id > 0)
            {
                var experience = (await _experienceRepository.FindByCondition(x => x.Id == dto.Id)).FirstOrDefault();
                if (experience == null)
                {
                    return ("Experience not found.");
                }
                experience.Name = dto.Name;
                experience.UpdatedBy = loggedInUserId;
                experience.UpdatedOn = DateTimeOffset.Now;
                await _experienceRepository.Update(experience);
                await _experienceRepository.SaveChanges();
                return ($"Experience of Id={experience.Id} has been updated.");
            }
            var newExperience = new Domain.Entities.Experience()
            {
                Name = dto.Name,
                CreatedBy = loggedInUserId,
                CreatedOn = DateTimeOffset.Now
            };
            await _experienceRepository.Create(newExperience);
            await _experienceRepository.SaveChanges();
            return ($"{newExperience.Name} has been created.");
        }
        public async Task<string> Delete(int Id)
        {
            var experience = (await _experienceRepository.FindByCondition(x => x.Id == Id)).FirstOrDefault();
            if (experience == null)
            {
                return ("Experience not found.");
            }
            await _experienceRepository.Delete(experience);
            await _experienceRepository.SaveChanges();
            return ($"{experience.Name} has been deleted.");
        }

        public async Task<List<ExperienceDTO>> GetAll()
        {
            var experiences = await _experienceRepository.FindAll();
            var data = experiences?.OrderByDescending(x => x.Id).Select(x => new ExperienceDTO
            {
                Id = x.Id,
                Name = x.Name,
            }).ToList();
            return new List<ExperienceDTO>(data);
        }

        public async Task<ExperienceDTO> GetById(int Id)
        {
            var experience = (await _experienceRepository.FindByCondition(x => x.Id == Id)).FirstOrDefault() ?? throw new Exception("Experience not found.");
            return new ExperienceDTO
            {
                Id = experience.Id,
                Name = experience.Name,
            };
        }
    }
}
