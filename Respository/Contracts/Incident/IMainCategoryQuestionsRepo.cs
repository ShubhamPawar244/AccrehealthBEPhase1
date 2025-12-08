using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPI.Models.Incident;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IMainCategoryQuestionsRepo
    {
        public Task<List<MainCategoryMetaData>> GetFormBuilderDatabyID(MainCategoryQuestionsParams mainCategoryQuestionsParams);
        public Task<MainCategoryQuestions> SaveFormBuilder(MainCategoryFormBuilder formBuilder);
        public Task<MainCategoryQuestions> IsFormBuilderDataExists(MainCategoryFormBuilder mainCategoryFormBuilder);
        public Task<List<MainCategoryMetaData>> GetFormBuilderData(MainCategoryQuestionsParams mainCategoryQuestionsParams);
    }
}
