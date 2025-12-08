using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;

namespace WebAPI.Helpers.Common.Contracts
{
    public interface IStoredProcedureHelper
    {
        public Task<DataSet> ExecuteStoredProcedureAsync(string storedProcedureName, Dictionary<string, object> parameters);
    }
}
