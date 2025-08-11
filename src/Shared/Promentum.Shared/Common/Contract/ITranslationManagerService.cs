using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Promentum.Shared.Common.Dtos;

namespace Promentum.Shared.Common.Contract
{
    public interface ITranslationManagerService
    {
        Task<List<TranslationDto>> GetTranslationsAsync();
        Task<bool> SaveTranslationsAsync(TranslationDto translation);
        Task<bool> SaveTranslationsAsync(List<TranslationDto> translations);
        Task<bool> UpdateTranslationAsync(TranslationDto translation);
        Task<bool> DeleteTranslationAsync(int translationId);
    }
}
