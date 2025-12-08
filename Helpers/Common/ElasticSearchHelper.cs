using Elastic.Clients.Elasticsearch;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebAPI.Helpers.Common
{
    public class ElasticsearchHelper
    {
        private readonly ElasticsearchClient _elasticClient;

        public ElasticsearchHelper(ElasticsearchClient elasticClient)
        {
            _elasticClient = elasticClient;
        }

        public async Task<List<T>> SearchAsync<T>(string searchKey, params string[] fields) where T : class
        {
            var response = await _elasticClient.SearchAsync<T>(s => s
                .Query(q => q
                    .MultiMatch(m => m
                        .Query(searchKey)
                        .Fields(fields))));

            return response.Documents.ToList();
        }
    }

}
