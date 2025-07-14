using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Promentum.Shared.Common.Contract;
using Promentum.Shared.Settings;
using Promentum.Shared.Common.Constant;
using UserManagement.Application.Common.Models.Request.Company;
using UserManagement.Application.Common;
using UserManagement.Application.Common.Models.Response.Company;

namespace UserManagement.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly UserManagementDbContext _context;
        private readonly IStorageManagerService _storageManagerService;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(UserManagementDbContext context,
            IStorageManagerService storageManagerService,
            IMapper mapper, ILogger<CompanyService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
            _storageManagerService = storageManagerService;
        }

        public async Task<PagedResponse<CompanyResponse>> GetCompaniesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting companies from database");
                var companies = await _context.Companies.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Companies.CountAsync();
                var companyDtos = _mapper.Map<IEnumerable<CompanyResponse>>(companies);
                return new PagedResponse<CompanyResponse>(companyDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting companies: {ex.Message}");
                throw new ApiException("Error retrieving companies", 500);
            }
        }

        public async Task<ApiResponse<CompanyResponse>> GetCompanyByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting company with ID {id}");
                var company = await _context.Companies.Include(x => x.CompanyIndustries).ThenInclude(x => x.CompanyServices).Include(x => x.AssociatedUsers).FirstOrDefaultAsync(x => x.Id == id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {id} not found");
                    throw new ApiException(ResponseMessages.ErrorCompanyNotFound, 404);
                }

                var response = _mapper.Map<CompanyResponse>(company);
                response.IsCompanyAlreadyExist = true;
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with ID {id}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<ApiResponse<CompanyResponse>> GetCompanyByCvrNumberAsync(string cvrNumber)
        {
            try
            {
                _logger.LogInformation($"Getting company using cvr number {cvrNumber}");
                var company = await _context.Companies.Include(x => x.CompanyIndustries).ThenInclude(x => x.CompanyServices).Include(x => x.AssociatedUsers).FirstOrDefaultAsync(x => x.CvrNumber == cvrNumber);
                if (company == null)
                {
                    _logger.LogWarning($"Company with cvr_number {cvrNumber} not found");
                    return null;
                }

                var response = _mapper.Map<CompanyResponse>(company);

                if(response is not null)
                    response.IsCompanyAlreadyExist = true;
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with cvr_number {cvrNumber}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<ApiResponse<List<CompanyResponse>>> GetUserCompaniesAsync(Guid userId)
        {
            try
            {
                _logger.LogInformation($"Getting company with userId {userId}");
                var results = await _context.Companies.Include(x => x.CompanyIndustries).ThenInclude(x => x.CompanyServices).Include(x => x.AssociatedUsers).Where(x => x.OwnerId == userId || x.AssociatedUsers.Any(x => x.UserId == userId)).ToListAsync();
                if (results == null)
                {
                    _logger.LogWarning($"Company with userID {userId} not found");
                    throw new ApiException(ResponseMessages.ErrorCompanyNotFound, 404);
                }

                var response = _mapper.Map<List<CompanyResponse>>(results);
                return new ApiResponse<List<CompanyResponse>>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with userId {userId}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<ApiResponse<CompanyResponse>> GetCompanyByNameAsync(string companyName)
        {
            try
            {
                _logger.LogInformation($"Getting company with companyName {companyName}");
                var company = await _context.Companies.SingleOrDefaultAsync(x => x.Name == companyName);
                if (company == null)
                {
                    _logger.LogWarning(companyName);
                    throw new ApiException("Company not found", 404);
                }

                var response = _mapper.Map<CompanyResponse>(company);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyGetSuccessfully, response);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with companyName {companyName}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<bool> IsCompanyExist(string companyName)
        {
            try
            {
                _logger.LogInformation($"Getting company with name {companyName}");
                var result = await _context.Companies.AnyAsync(x => x.Name == companyName);
                return result;
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with name {companyName}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorGetCompany, 500);
            }
        }
        public async Task<ApiResponse<CompanyResponse>> CreateCompanyAsync(CreateCompanyRequest model)
        {
            try
            {
                _logger.LogInformation("Creating a new company");

                // Start a new transaction
                using var transaction = await _context.Database.BeginTransactionAsync();

                var company = new Company
                {
                    OwnerId = null,
                    CvrNumber = model.CvrNumber,
                    Name = model.Name,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    ImageUrl = model.ImageUrl,
                    Position = model.Position,
                    Description = model.Description,
                    Address = model.Address,
                    Zipcode = model.Zipcode,
                    City = model.City,
                    Country = model.Country,
                    WebsiteUrl = model.WebsiteUrl,
                    CompanyType = (UserManagement.Domain.Entities.CompanyType)model.CompanyType
                };
                await _context.Companies.AddAsync(company);
                await _context.SaveChangesAsync();

                if (model.Image != null && model.Image.Length > 0)
                {
                    var response = await this.UpdateProfileImage(company.Id, model.Image);
                    company.ImageUrl = response.Data;

                    await _context.SaveChangesAsync();
                }

                var companyIndustries = new List<CompanyIndustry>();
                var companyServices = new List<Domain.Entities.CompanyService>();

                if (model.CompanyIndustries != null && model.CompanyIndustries.Any())
                {
                    foreach (var item in model.CompanyIndustries)
                    {
                        // Avoid duplicate tracking
                        if (!_context.CompanyIndustries.Any(ci => ci.CompanyId == company.Id && ci.IndustryId == item.IndustryId))
                        {
                            var companyIndustry = new CompanyIndustry
                            {
                                CompanyId = company.Id,
                                IndustryId = item.IndustryId
                            };
                            companyIndustries.Add(companyIndustry);

                            //foreach (var innerItem in item.CompanyServices)
                            //{
                            //    // Avoid duplicate tracking
                            //    if (!_context.CompanyServices.Any(cs => cs.CompanyId == company.Id
                            //                                            && cs.IndustryId == item.IndustryId
                            //                                            && cs.ServiceId == innerItem.ServiceId))
                            //    {
                            //        var companyService = new Domain.Entities.CompanyService
                            //        {
                            //            IndustryId = item.IndustryId,
                            //            CompanyId = company.Id,
                            //            ServiceId = innerItem.ServiceId
                            //        };
                            //        companyServices.Add(companyService);
                            //    }
                            //}
                        }
                    }
                }
                   

                // Bulk add industries and services
                if (companyIndustries.Any())
                    await _context.CompanyIndustries.AddRangeAsync(companyIndustries);

                //if (companyServices.Any())
                //    await _context.CompanyServices.AddRangeAsync(companyServices);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // Commit the transaction

                var createdCompanyDto = _mapper.Map<CompanyResponse>(company);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyCreatedSuccessfully, createdCompanyDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating company: {ex.Message}");
                throw new ApiException("Error creating company", 500);
            }
        }


        public async Task<ApiResponse<CompanyResponse>> UpdateCompanyAsync(UpdateCompanyRequest model)
        {
            try
            {
                _logger.LogInformation($"Updating company with ID {model.Id}");

                var company = await _context.Companies.FindAsync(model.Id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {model.Id} not found");
                    throw new ApiException(ResponseMessages.ErrorCompanyNotFound, 404);
                }

                company.Name = model.Name;
                company.Email = model.Email;
                company.PhoneNumber = model.PhoneNumber;
                company.Address = model.Address;
                company.City = model.City;
                company.Country = model.Country;
                company.ImageUrl = model.ImageUrl;
                company.Position = model.Position;
                company.Description = model.Description;
                company.Zipcode = model.Zipcode;
                company.WebsiteUrl = model.WebsiteUrl;
                company.CompanyType = model.CompanyType == Application.Common.Models.Company.CompanyType.Business ? Domain.Entities.CompanyType.Business : Domain.Entities.CompanyType.Holding;
                company.ModifiedBy = model.OwnerId;
                company.ModifiedOn = DateTime.UtcNow;
                company.IsActive = model.IsActive;

                await _context.SaveChangesAsync();

                foreach (var item in await _context.CompanyIndustries.Where(x => x.CompanyId == model.Id).ToListAsync())
                {
                    _context.CompanyIndustries.Remove(item);
                }

                foreach (var item in await _context.CompanyServices.Where(x => x.CompanyId == model.Id).ToListAsync())
                {
                    _context.CompanyServices.Remove(item);
                }

                await _context.SaveChangesAsync();
                if (model.CompanyIndustries != null)
                {
                    foreach (var item in model.CompanyIndustries)
                    {
                        await _context.CompanyIndustries.AddAsync(new CompanyIndustry
                        {
                            CompanyId = item.CompanyId,
                            IndustryId = item.IndustryId
                        });
                        //foreach (var innerItem in item.CompanyServices)
                        //{
                        //    await _context.CompanyServices.AddAsync(new Domain.Entities.CompanyService
                        //    {
                        //        CompanyId = innerItem.CompanyId,
                        //        IndustryId = item.IndustryId,
                        //        ServiceId = innerItem.ServiceId
                        //    });
                        //}
                    }
                }
                await _context.SaveChangesAsync();


                var result = _mapper.Map<CompanyResponse>(company);
                return new ApiResponse<CompanyResponse>(true, ResponseMessages.CompanyUpdatedSuccessfully, result);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating company with ID {model.Id}: {ex.Message}");
                throw new ApiException(ResponseMessages.ErrorUpdatingCompany, 500);
            }
        }

        public async Task<ApiResponse<bool>> DeleteCompanyAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Deleting company with ID {id}");
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {id} not found");
                    throw new ApiException("Company not found", 404);
                }

                _context.Companies.Remove(company);
                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company deleted successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while deleting company with ID {id}: {ex.Message}");
                throw new ApiException("Error deleting company", 500);
            }
        }
        public async Task<ApiResponse<string>> UpdateProfileImage(Guid companyId, IFormFile? image)
        {
            _logger.LogInformation($"Going to upload image for companyId = {companyId}");

            try
            {
                // Check if the company exists
                var entity = await _context.Companies.FirstOrDefaultAsync(x => x.Id == companyId);
                if (entity == null)
                {
                    _logger.LogWarning($"Company with ID {companyId} not found");
                    return new ApiResponse<string>(false, "Company not found", null);
                }

                // Check if the image is provided
                if (image == null)
                    return new ApiResponse<string>(false, "Image file not provided", null);

                string fullPath = FilePathSettings.GetCompanyProfileImagePath(entity.OwnerId.ToString(), companyId.ToString(), image.FileName);

                // Upload image and get URL
                string url = string.IsNullOrEmpty(entity.ImageUrl) ? await _storageManagerService.UploadImageAndGetUrl(image, fullPath) : await _storageManagerService.UpdateImageAndGetUrl(entity.ImageUrl, image, fullPath);

                if (string.IsNullOrEmpty(url))
                {
                    _logger.LogError("Failed to upload image, received empty URL");
                    return new ApiResponse<string>(false, "Failed to upload image", null);
                }

                // Update user's image URL and save changes
                entity.ImageUrl = url;
                await _context.SaveChangesAsync();

                return new ApiResponse<string>(true, "Profile image updated successfully", url);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the profile image");
                throw new ApiException("An error occurred while updating the profile image", 500);
            }
        }
        public async Task<ApiResponse<bool>> UpdateCompanyOwner(Guid companyId, Guid userId)
        {
            _logger.LogInformation($"Going to update company owner {userId} with companyId {companyId}");
            try
            {
                var company = await _context.Companies.FindAsync(companyId);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {companyId} not found");
                    throw new ApiException("Company not found", 404);
                }
                company.OwnerId = userId;

                await _context.SaveChangesAsync();

                return new ApiResponse<bool>(true, "Company owner updated successfully", true);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating owner of company with ID {companyId}: {ex.Message}");
                throw new ApiException("Error deleting company", 500);
            }
        }
        public async Task<ApiResponse<bool>> RemoveImage(Guid companayId)
        {
            _logger.LogInformation($"Going to delelte image for company");
            var entity = await _context.Companies.FirstAsync(x => x.Id == companayId);

            if (entity != null)
            {
                entity.ImageUrl = await _storageManagerService.DeleteImage(entity.ImageUrl) == true ? string.Empty : entity.ImageUrl;

                return await _context.SaveChangesAsync() > 0 ? new ApiResponse<bool>(true, "Company profile image deleted.", true) : new ApiResponse<bool>(false, "Failed to delete image", false);
            }
            return new ApiResponse<bool>(false, "Failed to delete image", false);
        }
    }
}
