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

        public async Task<PagedResponse<CompanyDto>> GetCompaniesAsync(int pageNumber, int pageSize)
        {
            try
            {
                _logger.LogInformation("Getting companies from database");
                var companies = await _context.Companies.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var totalRecords = await _context.Companies.CountAsync();
                var companyDtos = _mapper.Map<IEnumerable<CompanyDto>>(companies);
                return new PagedResponse<CompanyDto>(companyDtos, pageNumber, pageSize, totalRecords);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting companies: {ex.Message}");
                throw new ApiException("Error retrieving companies", 500);
            }
        }

        public async Task<ApiResponse<CompanyDto>> GetCompanyByIdAsync(Guid id)
        {
            try
            {
                _logger.LogInformation($"Getting company with ID {id}");
                var company = await _context.Companies.FindAsync(id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {id} not found");
                    throw new ApiException("Company not found", 404);
                }

                var companyDto = _mapper.Map<CompanyDto>(company);
                return new ApiResponse<CompanyDto>(true, "Company retrieved successfully", companyDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while getting company with ID {id}: {ex.Message}");
                throw new ApiException("Error retrieving company", 500);
            }
        }

        public async Task<ApiResponse<CompanyDto>> CreateCompanyAsync(CompanyDto companyDto)
        {
            try
            {
                _logger.LogInformation("Creating a new company");
                var company = _mapper.Map<Company>(companyDto);
                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                foreach (var item in companyDto.CompanyIndustries)
                {
                    await _context.CompanyIndustries.AddAsync(new CompanyIndustry
                    {
                        CompanyId = item.CompanyId,
                        IndustryId = item.IndustryId
                    });
                    foreach (var innerItem in item.CompanySerivces)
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

                var createdCompanyDto = _mapper.Map<CompanyDto>(company);
                return new ApiResponse<CompanyDto>(true, "Company created successfully", createdCompanyDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while creating company: {ex.Message}");
                throw new ApiException("Error creating company", 500);
            }
        }

        public async Task<ApiResponse<CompanyDto>> UpdateCompanyAsync(CompanyDto companyDto)
        {
            try
            {
                _logger.LogInformation($"Updating company with ID {companyDto.Id}");

                var company = await _context.Companies.FindAsync(companyDto.Id);
                if (company == null)
                {
                    _logger.LogWarning($"Company with ID {companyDto.Id} not found");
                    throw new ApiException("Company not found", 404);
                }

                _mapper.Map(companyDto, company);
                await _context.SaveChangesAsync();

                foreach(var item in await _context.CompanyIndustries.Where(x => x.CompanyId == companyDto.Id).ToListAsync())
                {
                     _context.CompanyIndustries.Remove(item);
                }

                foreach (var item in await _context.CompanyServices.Where(x => x.CompanyId == companyDto.Id).ToListAsync())
                {
                    _context.CompanyServices.Remove(item);
                }

                await _context.SaveChangesAsync();

                foreach (var item in companyDto.CompanyIndustries)
                {
                    await _context.CompanyIndustries.AddAsync(new CompanyIndustry
                    {
                        CompanyId = item.CompanyId,
                        IndustryId = item.IndustryId
                    });
                    foreach (var innerItem in item.CompanySerivces)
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


                var updatedCompanyDto = _mapper.Map<CompanyDto>(company);
                return new ApiResponse<CompanyDto>(true, "Company updated successfully", updatedCompanyDto);
            }
            catch (ApiException ex)
            {
                throw ex; // Already handled
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error occurred while updating company with ID {companyDto.Id}: {ex.Message}");
                throw new ApiException("Error updating company", 500);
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
