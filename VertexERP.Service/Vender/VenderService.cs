using VertexERP.Domain.Entities;
using VertexERP.Domain.Repositories;
using VertexERP.Domain.Response;
using VertexERP.Service.Category;
using VertexERP.Service.PurchaseRequest;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Numerics;

namespace VertexERP.Service.Vender
{
    public class VenderService : IVenderService
    {
        private readonly IVenderRepository _venderRepository;
        private readonly IVenderCategoryRepository _venderCategoryRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IHttpContextProvider _httpContextProvider;

        public VenderService(IVenderRepository venderRepository, IHttpContextProvider httpContextProvider, IVenderCategoryRepository venderCategoryRepository, ICategoryRepository categoryRepository)
        {
            _venderRepository = venderRepository;
            _httpContextProvider = httpContextProvider;
            _venderCategoryRepository = venderCategoryRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<PagedList<VenderResponseDto>> FilterVenders(BaseFilter filter)
        {
            var venders = await _venderRepository.FindByCondition(x => x.IsDeleted == false);

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                venders = venders.Where(x => x.Name.ToLower().Contains(filter.SearchTerm.ToLower()) || x.Email.ToLower().Contains(filter.SearchTerm.ToLower()));
            }
            int recordsTotal = venders.Count();
            var paginatedVenders = venders.OrderByDescending(x => x.Id).Skip((filter.PageNumber - 1) * filter.PageSize).Take(filter.PageSize);
            var venderIds = paginatedVenders.Select(v => v.Id).ToList();
            var vendorCategory = (await _venderCategoryRepository.FindByCondition(vc => venderIds.Contains(vc.VenderId))).ToList();

            var categories = await _categoryRepository.FindAll();

            var categoryDictionary = categories.ToDictionary(c => c.Id, c => new CategoryDto
            {
                Id = c.Id,
                Name = c.CategoryName
            });

            var venderList = paginatedVenders.Select(v => new VenderResponseDto
            {
                Id = v.Id,
                Name = v.Name,
                Email = v.Email,
                ContactPerson = v.ContactPerson,
                ContactPersonNumber = v.ContactPersonNumber,
                ContactPersonEmail = v.ContactPersonEmail,
                Address = v.Address,
                Categories = vendorCategory
                                .Where(vc => vc.VenderId == v.Id)
                                .Select(vc => categoryDictionary[vc.CategoryId])
                                .ToList(),
                CountryCode = v.CountryCode,
                AlternateContactNumber = v.AlternateContactNumber,
            }).ToList();

            return new PagedList<VenderResponseDto>(venderList, recordsTotal, filter.PageNumber, filter.PageSize);
        }
        public async Task<VenderDto> AddEditVender(VenderDto dto)
        {
            if (dto.Id.HasValue && dto.Id > 0)
            {
                var vender = await _venderRepository.GetById(dto.Id.Value);
                if (vender == null || vender.IsDeleted)
                {
                    throw new ValidationException("Vender not found.");
                }
                vender.UpdatedBy = _httpContextProvider.GetCurrentUserId();
                vender.UpdatedOn = DateTime.Now;
                vender.Name = dto.Name;
                vender.Email = dto.Email;
                vender.ContactPerson = dto.ContactPerson;
                vender.ContactPersonNumber = dto.ContactPersonNumber;
                vender.ContactPersonEmail = dto.ContactPersonEmail;
                vender.Address = dto.Address;
                vender.CountryCode = dto.CountryCode;
                vender.AlternateContactNumber = dto.AlternateContactNumber;
                await _venderRepository.Update(vender);

                var previousVenderCategory = await _venderCategoryRepository.FindByCondition(x => x.VenderId == dto.Id.Value);
                foreach (var data in previousVenderCategory)
                {
                    await _venderCategoryRepository.Delete(data);
                }
                var venderCategories = new List<Domain.Entities.VenderCategory>();
                foreach (var category in dto.Categories)
                {
                    var venderCategory = new Domain.Entities.VenderCategory
                    {
                        VenderId = dto.Id.Value,
                        CategoryId = category
                    };
                    venderCategories.Add(venderCategory);
                }
                await _venderCategoryRepository.AddRange(venderCategories);
                await _venderCategoryRepository.SaveChanges();
            }
            else
            {
                var newVender = new Domain.Entities.Vender
                {
                    CreatedBy = _httpContextProvider.GetCurrentUserId(),
                    CreatedOn = DateTime.Now,
                    Name = dto.Name,
                    Email = dto.Email,
                    ContactPerson = dto.ContactPerson,
                    ContactPersonNumber = dto.ContactPersonNumber,
                    ContactPersonEmail = dto.ContactPersonEmail,
                    Address = dto.Address,
                    IsDeleted = false,
                    CountryCode = dto.CountryCode,
                    AlternateContactNumber = dto.AlternateContactNumber,
                };

                await _venderRepository.Create(newVender);
                await _venderRepository.SaveChanges();
                var venderCategories = new List<Domain.Entities.VenderCategory>();
                foreach (var category in dto.Categories)
                {
                    var venderCategory = new Domain.Entities.VenderCategory
                    {
                        VenderId = newVender.Id,
                        CategoryId = category
                    };
                    venderCategories.Add(venderCategory);
                }
                await _venderCategoryRepository.AddRange(venderCategories);
                try
                {
                await _venderCategoryRepository.SaveChanges();

                }
                catch (Exception ex) { throw ex; }
            }

            await _venderRepository.SaveChanges();
            return dto;
        }

        public async Task DeleteVender(int id)
        {
            var vender = await _venderRepository.GetById(id);
            if (vender == null)
            {
                throw new ValidationException("Vender not found.");
            }
            vender.IsDeleted = true;
            await _venderRepository.Update(vender);
            await _venderRepository.SaveChanges();

        }

        public async Task<VenderResponseDto> Find(int id)
        {
            var vender = await _venderRepository.GetById(id);
            if (vender == null || vender.IsDeleted)
            {
                throw new ValidationException("Vender not found.");
            }
            var vendorCategory = (await _venderCategoryRepository.FindByCondition(vc => vc.VenderId == vender.Id)).ToList();

            var categories = await _categoryRepository.FindAll();

            var categoryDictionary = categories.ToDictionary(c => c.Id, c => new CategoryDto
            {
                Id = c.Id,
                Name = c.CategoryName
            });

            var venderDto = new VenderResponseDto
            {
                Id = vender.Id,
                Name = vender.Name,
                Email = vender.Email,
                ContactPerson = vender.ContactPerson,
                ContactPersonNumber = vender.ContactPersonNumber,
                ContactPersonEmail = vender.ContactPersonEmail,
                Address = vender.Address,
                Categories = vendorCategory
                                .Select(vc => categoryDictionary[vc.CategoryId])
                                .ToList(),
                CountryCode = vender.CountryCode,
                AlternateContactNumber = vender.AlternateContactNumber,
            };

            return venderDto;
        }

        public async Task<bool> IsNameUnique(string Name, int? Id = null)
        {
            var filter = await _venderRepository.FindByCondition(x => x.Name.Trim().ToLower() == Name.Trim().ToLower() && (Id == null || x.Id != Id));
            return !filter.Any();
        }

        public async Task<bool> IsCodeUnique(string Code, int? Id = null)
        {
            var filter = await _venderRepository.FindByCondition(x => (Id == null || x.Id != Id));
            return !filter.Any();
        }
        public async Task<bool> IsEmailUnique(string Email, int? Id=null)
        {
            var filter = await _venderRepository.FindByCondition(x => x.Email.Trim().ToLower() == Email.Trim().ToLower() && (Id == null || x.Id != Id));
            return !filter.Any();
        }
    }
}
