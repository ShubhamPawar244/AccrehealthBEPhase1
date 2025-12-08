using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface ISubCategoryQuestionsRepo
    {
        public Task<List<SubCategoryMetaData>> GetFormBuilderDatabyID(SubCategoryQuestionsParams subCategoryQuestionsParams);
        public Task<SubCategoryQuestions> SaveFormBuilder(SubCategoryFormBuilder formBuilder);
        public Task<SubCategoryQuestions> IsFormBuilderDataExists(SubCategoryFormBuilder subCategoryFormBuilder);
        public Task<List<SubCategoryMetaData>> GetFormBuilderData(SubCategoryQuestionsParams subCategoryQuestionsParams);
    }
}
