using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System;
using WebAPI.Models.Common;
using WebAPI.Models.Incident;
using WebAPI.Respository.Contracts.Incident;
using WebAPI.Services.Contracts.Common;
using System.Linq;

namespace WebAPI.Respository.Contracts.Incident
{
    public interface IIncidentDetailQuestionsRepo
    {
        public Task<List<IncidentDetailMetaData>> GetFormBuilderDatabyID(IncidentDetailQuestionsParams incidentDetailQuestionsParams);
        public Task<IncidentDetailQuestions> SaveFormBuilder(IncidentDetailFormBuilder formBuilder);
        public Task<IncidentDetailQuestions> IsFormBuilderDataExists(IncidentDetailFormBuilder incidentDetailFormBuilder);
        public Task<List<IncidentDetailMetaData>> GetFormBuilderData(IncidentDetailQuestionsParams incidentDetailQuestionsParams);
    }
}
