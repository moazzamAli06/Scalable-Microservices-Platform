using AutoMapper;
using Microsoft.Extensions.Logging;
using Promentum.Shared.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Common.Contracts;
using UserManagement.Application.Common.Dtos.Response;
using UserManagement.Application.Common.Dtos;
using UserManagement.Domain.Entities;
using UserManagement.Persistence;
using Microsoft.EntityFrameworkCore;
using UserManagement.Application.Common.Dtos.Request;

namespace UserManagement.Infrastructure.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly UserManagementDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<CompanyService> _logger;

        public CompanyService(UserManagementDbContext context, IMapper mapper, ILogger<CompanyService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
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
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {id} not found");
                    throw new ApiException(ResponseMessages.ErrorCompanyNotFound, 404);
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
                _logger.LogError($"Error occurred while getting company with ID {id}: {ex.Message}");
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
        public async Task<ApiResponse<CompanyResponse>> CreateCompanyAsync(CompanyRequest model)
        {
            try
            {
                _logger.LogInformation("Creating a new company");

                // Start a new transaction
                using var transaction = await _context.Database.BeginTransactionAsync();

                var company = _mapper.Map<Company>(model);
                await _context.Companies.AddAsync(company);
                await _context.SaveChangesAsync();

                var companyIndustries = new List<CompanyIndustry>();
                var companyServices = new List<Domain.Entities.CompanyService>();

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

                        foreach (var innerItem in item.CompanyServices)
                        {
                            // Avoid duplicate tracking
                            if (!_context.CompanyServices.Any(cs => cs.CompanyId == company.Id
                                                                    && cs.IndustryId == item.IndustryId
                                                                    && cs.ServiceId == innerItem.ServiceId))
                            {
                                var companyService = new Domain.Entities.CompanyService
                                {
                                    CompanyId = company.Id,
                                    ServiceId = innerItem.ServiceId
                                };
                                companyServices.Add(companyService);
                            }
                        }
                    }
                }

                // Bulk add industries and services
                if (companyIndustries.Any())
                    await _context.CompanyIndustries.AddRangeAsync(companyIndustries);

                if (companyServices.Any())
                    await _context.CompanyServices.AddRangeAsync(companyServices);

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


        public async Task<ApiResponse<CompanyResponse>> UpdateCompanyAsync(CompanyRequest model)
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
                company.Address = model.Address;
                company.City = model.City;
                company.Country = model.Country;
                company.ImageUrl = model.ImageUrl;
                company.Position = model.Position;
                company.Zipcode = model.Zipcode;
                company.WebsiteUrl = model.WebsiteUrl;
                company.ModifiedBy = model.UserId;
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

                foreach (var item in model.CompanyIndustries)
                {
                    await _context.CompanyIndustries.AddAsync(new CompanyIndustry
                    {
                        CompanyId = item.CompanyId,
                        IndustryId = item.IndustryId
                    });
                    foreach (var innerItem in item.CompanyServices)
                    {
                        await _context.CompanyServices.AddAsync(new Domain.Entities.CompanyService
                        {
                            CompanyId = innerItem.CompanyId,
                            IndustryId = item.IndustryId,
                            ServiceId = innerItem.ServiceId
                        });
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
    }
}
